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
using Amazon.Resiliencehubv2.Model;
using Amazon.Resiliencehubv2.Model.Internal.MarshallTransformations;
using Amazon.Resiliencehubv2.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Resiliencehubv2
{
    /// <summary>
    /// <para>Implementation for accessing Resiliencehubv2</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// The next generation of AWS Resilience Hub is the single location in AWS where you
    /// assess and improve the resilience of your critical applications. It helps Site Reliability
    /// Engineers (SREs) and development teams proactively reason about resilience at scale
    /// — identifying failure modes, discovering hidden dependencies, and report on progress
    /// across the enterprise.
    /// </summary>
    public partial class AmazonResiliencehubv2Client : AmazonServiceClient, IAmazonResiliencehubv2
    {
        private static IServiceMetadata serviceMetadata = new AmazonResiliencehubv2Metadata();
        private IResiliencehubv2PaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IResiliencehubv2PaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new Resiliencehubv2PaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with the credentials loaded from the application's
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
        public AmazonResiliencehubv2Client() : base(new AmazonResiliencehubv2Config()) { }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with the credentials loaded from the application's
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
        public AmazonResiliencehubv2Client(RegionEndpoint region) : base(new AmazonResiliencehubv2Config { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with the credentials loaded from the application's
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
        /// <param name="config">The AmazonResiliencehubv2Client Configuration Object</param>
        public AmazonResiliencehubv2Client(AmazonResiliencehubv2Config config) : base(config) { }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonResiliencehubv2Client(AWSCredentials credentials)
            : this(credentials, new AmazonResiliencehubv2Config())
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonResiliencehubv2Client(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonResiliencehubv2Config { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Credentials and an
        /// AmazonResiliencehubv2Client Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonResiliencehubv2Client Configuration Object</param>
        public AmazonResiliencehubv2Client(AWSCredentials credentials, AmazonResiliencehubv2Config clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonResiliencehubv2Client(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonResiliencehubv2Config())
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonResiliencehubv2Client(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonResiliencehubv2Config { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Access Key ID, AWS Secret Key and an
        /// AmazonResiliencehubv2Client Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonResiliencehubv2Client Configuration Object</param>
        public AmazonResiliencehubv2Client(string awsAccessKeyId, string awsSecretAccessKey, AmazonResiliencehubv2Config clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonResiliencehubv2Client(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonResiliencehubv2Config())
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonResiliencehubv2Client(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonResiliencehubv2Config { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonResiliencehubv2Client with AWS Access Key ID, AWS Secret Key and an
        /// AmazonResiliencehubv2Client Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonResiliencehubv2Client Configuration Object</param>
        public AmazonResiliencehubv2Client(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonResiliencehubv2Config clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonResiliencehubv2EndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonResiliencehubv2AuthSchemeHandler());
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
        /// Creates a resilience assertion for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssertion service method.</param>
        /// <returns>The response from the CreateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateAssertion">REST API Reference for CreateAssertion Operation</seealso>
        public virtual CreateAssertionResponse CreateAssertion(CreateAssertionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAssertionResponseUnmarshaller.Instance;

            return Invoke<CreateAssertionResponse>(request, options);
        }
#else
        internal virtual CreateAssertionResponse CreateAssertion(CreateAssertionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAssertionResponseUnmarshaller.Instance;

            return Invoke<CreateAssertionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a resilience assertion for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssertion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateAssertion">REST API Reference for CreateAssertion Operation</seealso>
        public virtual Task<CreateAssertionResponse> CreateAssertionAsync(CreateAssertionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAssertionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAssertionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an input source for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInputSource service method.</param>
        /// <returns>The response from the CreateInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateInputSource">REST API Reference for CreateInputSource Operation</seealso>
        public virtual CreateInputSourceResponse CreateInputSource(CreateInputSourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInputSourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInputSourceResponseUnmarshaller.Instance;

            return Invoke<CreateInputSourceResponse>(request, options);
        }
#else
        internal virtual CreateInputSourceResponse CreateInputSource(CreateInputSourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInputSourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInputSourceResponseUnmarshaller.Instance;

            return Invoke<CreateInputSourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an input source for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInputSource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateInputSource">REST API Reference for CreateInputSource Operation</seealso>
        public virtual Task<CreateInputSourceResponse> CreateInputSourceAsync(CreateInputSourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInputSourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInputSourceResponseUnmarshaller.Instance;

            return InvokeAsync<CreateInputSourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a resilience policy that defines availability and disaster recovery requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePolicy service method.</param>
        /// <returns>The response from the CreatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreatePolicy">REST API Reference for CreatePolicy Operation</seealso>
        public virtual CreatePolicyResponse CreatePolicy(CreatePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePolicyResponseUnmarshaller.Instance;

            return Invoke<CreatePolicyResponse>(request, options);
        }
#else
        internal virtual CreatePolicyResponse CreatePolicy(CreatePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePolicyResponseUnmarshaller.Instance;

            return Invoke<CreatePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a resilience policy that defines availability and disaster recovery requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreatePolicy">REST API Reference for CreatePolicy Operation</seealso>
        public virtual Task<CreatePolicyResponse> CreatePolicyAsync(CreatePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<CreatePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// On-demand report creation. Idempotent — duplicate requests with same clientToken return
        /// existing result.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateReport service method.</param>
        /// <returns>The response from the CreateReport service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateReport">REST API Reference for CreateReport Operation</seealso>
        public virtual CreateReportResponse CreateReport(CreateReportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateReportResponseUnmarshaller.Instance;

            return Invoke<CreateReportResponse>(request, options);
        }
#else
        internal virtual CreateReportResponse CreateReport(CreateReportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateReportResponseUnmarshaller.Instance;

            return Invoke<CreateReportResponse>(request, options);
        }
#endif

        /// <summary>
        /// On-demand report creation. Idempotent — duplicate requests with same clientToken return
        /// existing result.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateReport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateReport service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateReport">REST API Reference for CreateReport Operation</seealso>
        public virtual Task<CreateReportResponse> CreateReportAsync(CreateReportRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateReportResponseUnmarshaller.Instance;

            return InvokeAsync<CreateReportResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateService service method.</param>
        /// <returns>The response from the CreateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateService">REST API Reference for CreateService Operation</seealso>
        public virtual CreateServiceResponse CreateService(CreateServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceResponseUnmarshaller.Instance;

            return Invoke<CreateServiceResponse>(request, options);
        }
#else
        internal virtual CreateServiceResponse CreateService(CreateServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceResponseUnmarshaller.Instance;

            return Invoke<CreateServiceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateService">REST API Reference for CreateService Operation</seealso>
        public virtual Task<CreateServiceResponse> CreateServiceAsync(CreateServiceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceResponseUnmarshaller.Instance;

            return InvokeAsync<CreateServiceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a service function within a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunction service method.</param>
        /// <returns>The response from the CreateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunction">REST API Reference for CreateServiceFunction Operation</seealso>
        public virtual CreateServiceFunctionResponse CreateServiceFunction(CreateServiceFunctionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceFunctionResponseUnmarshaller.Instance;

            return Invoke<CreateServiceFunctionResponse>(request, options);
        }
#else
        internal virtual CreateServiceFunctionResponse CreateServiceFunction(CreateServiceFunctionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceFunctionResponseUnmarshaller.Instance;

            return Invoke<CreateServiceFunctionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a service function within a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunction">REST API Reference for CreateServiceFunction Operation</seealso>
        public virtual Task<CreateServiceFunctionResponse> CreateServiceFunctionAsync(CreateServiceFunctionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceFunctionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateServiceFunctionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Associates resources with a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunctionResources service method.</param>
        /// <returns>The response from the CreateServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunctionResources">REST API Reference for CreateServiceFunctionResources Operation</seealso>
        public virtual CreateServiceFunctionResourcesResponse CreateServiceFunctionResources(CreateServiceFunctionResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceFunctionResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceFunctionResourcesResponseUnmarshaller.Instance;

            return Invoke<CreateServiceFunctionResourcesResponse>(request, options);
        }
#else
        internal virtual CreateServiceFunctionResourcesResponse CreateServiceFunctionResources(CreateServiceFunctionResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceFunctionResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceFunctionResourcesResponseUnmarshaller.Instance;

            return Invoke<CreateServiceFunctionResourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates resources with a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateServiceFunctionResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateServiceFunctionResources">REST API Reference for CreateServiceFunctionResources Operation</seealso>
        public virtual Task<CreateServiceFunctionResourcesResponse> CreateServiceFunctionResourcesAsync(CreateServiceFunctionResourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateServiceFunctionResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateServiceFunctionResourcesResponseUnmarshaller.Instance;

            return InvokeAsync<CreateServiceFunctionResourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a system that represents a logical grouping of services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSystem service method.</param>
        /// <returns>The response from the CreateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateSystem">REST API Reference for CreateSystem Operation</seealso>
        public virtual CreateSystemResponse CreateSystem(CreateSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSystemResponseUnmarshaller.Instance;

            return Invoke<CreateSystemResponse>(request, options);
        }
#else
        internal virtual CreateSystemResponse CreateSystem(CreateSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSystemResponseUnmarshaller.Instance;

            return Invoke<CreateSystemResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a system that represents a logical grouping of services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateSystem">REST API Reference for CreateSystem Operation</seealso>
        public virtual Task<CreateSystemResponse> CreateSystemAsync(CreateSystemRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSystemResponseUnmarshaller.Instance;

            return InvokeAsync<CreateSystemResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a test for a service by configuring a test template. Each service has one
        /// test per template.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTest service method.</param>
        /// <returns>The response from the CreateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTest">REST API Reference for CreateTest Operation</seealso>
        public virtual CreateTestResponse CreateTest(CreateTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestResponseUnmarshaller.Instance;

            return Invoke<CreateTestResponse>(request, options);
        }
#else
        internal virtual CreateTestResponse CreateTest(CreateTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestResponseUnmarshaller.Instance;

            return Invoke<CreateTestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a test for a service by configuring a test template. Each service has one
        /// test per template.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTest">REST API Reference for CreateTest Operation</seealso>
        public virtual Task<CreateTestResponse> CreateTestAsync(CreateTestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestResponseUnmarshaller.Instance;

            return InvokeAsync<CreateTestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The <c>CreateTestTemplate</c> operation creates a custom test template in AWS Resilience
        /// Hub. A custom test template defines the fault actions to run, the order to run them
        /// in, the test boundary, and the evaluation criteria. You can then create tests for
        /// your services from the template. The new template starts at version 1.
        /// 
        ///  
        /// <para>
        /// You don't specify a test duration. The maximum duration of a test run is the duration
        /// of the longest chain of actions in the template, up to 720 minutes. Each account has
        /// a quota of 100 test templates. If you exceed this quota, the operation fails with
        /// a <c>ServiceQuotaExceededException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplate service method.</param>
        /// <returns>The response from the CreateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplate">REST API Reference for CreateTestTemplate Operation</seealso>
        public virtual CreateTestTemplateResponse CreateTestTemplate(CreateTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestTemplateResponseUnmarshaller.Instance;

            return Invoke<CreateTestTemplateResponse>(request, options);
        }
#else
        internal virtual CreateTestTemplateResponse CreateTestTemplate(CreateTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestTemplateResponseUnmarshaller.Instance;

            return Invoke<CreateTestTemplateResponse>(request, options);
        }
#endif

        /// <summary>
        /// The <c>CreateTestTemplate</c> operation creates a custom test template in AWS Resilience
        /// Hub. A custom test template defines the fault actions to run, the order to run them
        /// in, the test boundary, and the evaluation criteria. You can then create tests for
        /// your services from the template. The new template starts at version 1.
        /// 
        ///  
        /// <para>
        /// You don't specify a test duration. The maximum duration of a test run is the duration
        /// of the longest chain of actions in the template, up to 720 minutes. Each account has
        /// a quota of 100 test templates. If you exceed this quota, the operation fails with
        /// a <c>ServiceQuotaExceededException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplate">REST API Reference for CreateTestTemplate Operation</seealso>
        public virtual Task<CreateTestTemplateResponse> CreateTestTemplateAsync(CreateTestTemplateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestTemplateResponseUnmarshaller.Instance;

            return InvokeAsync<CreateTestTemplateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new version of a custom test template. You must specify at least one of
        /// <c>evaluationCriteria</c>, <c>actions</c>, or <c>versionDescription</c>. Every request
        /// creates a new version, even if it matches the previous version. The new version becomes
        /// the latest version of the template, and fields that you don't specify keep their values
        /// from the previous latest version.
        /// 
        ///  
        /// <para>
        /// Tests that you pinned to an earlier version keep using that version until you update
        /// them. You can't create versions of recommended test templates.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplateVersion service method.</param>
        /// <returns>The response from the CreateTestTemplateVersion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplateVersion">REST API Reference for CreateTestTemplateVersion Operation</seealso>
        public virtual CreateTestTemplateVersionResponse CreateTestTemplateVersion(CreateTestTemplateVersionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestTemplateVersionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestTemplateVersionResponseUnmarshaller.Instance;

            return Invoke<CreateTestTemplateVersionResponse>(request, options);
        }
#else
        internal virtual CreateTestTemplateVersionResponse CreateTestTemplateVersion(CreateTestTemplateVersionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestTemplateVersionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestTemplateVersionResponseUnmarshaller.Instance;

            return Invoke<CreateTestTemplateVersionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new version of a custom test template. You must specify at least one of
        /// <c>evaluationCriteria</c>, <c>actions</c>, or <c>versionDescription</c>. Every request
        /// creates a new version, even if it matches the previous version. The new version becomes
        /// the latest version of the template, and fields that you don't specify keep their values
        /// from the previous latest version.
        /// 
        ///  
        /// <para>
        /// Tests that you pinned to an earlier version keep using that version until you update
        /// them. You can't create versions of recommended test templates.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTestTemplateVersion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTestTemplateVersion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateTestTemplateVersion">REST API Reference for CreateTestTemplateVersion Operation</seealso>
        public virtual Task<CreateTestTemplateVersionResponse> CreateTestTemplateVersionAsync(CreateTestTemplateVersionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTestTemplateVersionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTestTemplateVersionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateTestTemplateVersionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a user journey within a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateUserJourney service method.</param>
        /// <returns>The response from the CreateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateUserJourney">REST API Reference for CreateUserJourney Operation</seealso>
        public virtual CreateUserJourneyResponse CreateUserJourney(CreateUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateUserJourneyResponseUnmarshaller.Instance;

            return Invoke<CreateUserJourneyResponse>(request, options);
        }
#else
        internal virtual CreateUserJourneyResponse CreateUserJourney(CreateUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateUserJourneyResponseUnmarshaller.Instance;

            return Invoke<CreateUserJourneyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a user journey within a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/CreateUserJourney">REST API Reference for CreateUserJourney Operation</seealso>
        public virtual Task<CreateUserJourneyResponse> CreateUserJourneyAsync(CreateUserJourneyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateUserJourneyResponseUnmarshaller.Instance;

            return InvokeAsync<CreateUserJourneyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a resilience assertion from a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssertion service method.</param>
        /// <returns>The response from the DeleteAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteAssertion">REST API Reference for DeleteAssertion Operation</seealso>
        public virtual DeleteAssertionResponse DeleteAssertion(DeleteAssertionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAssertionResponseUnmarshaller.Instance;

            return Invoke<DeleteAssertionResponse>(request, options);
        }
#else
        internal virtual DeleteAssertionResponse DeleteAssertion(DeleteAssertionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAssertionResponseUnmarshaller.Instance;

            return Invoke<DeleteAssertionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a resilience assertion from a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssertion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteAssertion">REST API Reference for DeleteAssertion Operation</seealso>
        public virtual Task<DeleteAssertionResponse> DeleteAssertionAsync(DeleteAssertionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAssertionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAssertionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an input source.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInputSource service method.</param>
        /// <returns>The response from the DeleteInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteInputSource">REST API Reference for DeleteInputSource Operation</seealso>
        public virtual DeleteInputSourceResponse DeleteInputSource(DeleteInputSourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInputSourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInputSourceResponseUnmarshaller.Instance;

            return Invoke<DeleteInputSourceResponse>(request, options);
        }
#else
        internal virtual DeleteInputSourceResponse DeleteInputSource(DeleteInputSourceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInputSourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInputSourceResponseUnmarshaller.Instance;

            return Invoke<DeleteInputSourceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an input source.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInputSource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInputSource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteInputSource">REST API Reference for DeleteInputSource Operation</seealso>
        public virtual Task<DeleteInputSourceResponse> DeleteInputSourceAsync(DeleteInputSourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInputSourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInputSourceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteInputSourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePolicy service method.</param>
        /// <returns>The response from the DeletePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeletePolicy">REST API Reference for DeletePolicy Operation</seealso>
        public virtual DeletePolicyResponse DeletePolicy(DeletePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePolicyResponseUnmarshaller.Instance;

            return Invoke<DeletePolicyResponse>(request, options);
        }
#else
        internal virtual DeletePolicyResponse DeletePolicy(DeletePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePolicyResponseUnmarshaller.Instance;

            return Invoke<DeletePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeletePolicy">REST API Reference for DeletePolicy Operation</seealso>
        public virtual Task<DeletePolicyResponse> DeletePolicyAsync(DeletePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeletePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteService service method.</param>
        /// <returns>The response from the DeleteService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteService">REST API Reference for DeleteService Operation</seealso>
        public virtual DeleteServiceResponse DeleteService(DeleteServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceResponseUnmarshaller.Instance;

            return Invoke<DeleteServiceResponse>(request, options);
        }
#else
        internal virtual DeleteServiceResponse DeleteService(DeleteServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceResponseUnmarshaller.Instance;

            return Invoke<DeleteServiceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteService">REST API Reference for DeleteService Operation</seealso>
        public virtual Task<DeleteServiceResponse> DeleteServiceAsync(DeleteServiceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteServiceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunction service method.</param>
        /// <returns>The response from the DeleteServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunction">REST API Reference for DeleteServiceFunction Operation</seealso>
        public virtual DeleteServiceFunctionResponse DeleteServiceFunction(DeleteServiceFunctionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceFunctionResponseUnmarshaller.Instance;

            return Invoke<DeleteServiceFunctionResponse>(request, options);
        }
#else
        internal virtual DeleteServiceFunctionResponse DeleteServiceFunction(DeleteServiceFunctionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceFunctionResponseUnmarshaller.Instance;

            return Invoke<DeleteServiceFunctionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunction">REST API Reference for DeleteServiceFunction Operation</seealso>
        public virtual Task<DeleteServiceFunctionResponse> DeleteServiceFunctionAsync(DeleteServiceFunctionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceFunctionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteServiceFunctionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes resources from a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunctionResources service method.</param>
        /// <returns>The response from the DeleteServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunctionResources">REST API Reference for DeleteServiceFunctionResources Operation</seealso>
        public virtual DeleteServiceFunctionResourcesResponse DeleteServiceFunctionResources(DeleteServiceFunctionResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceFunctionResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceFunctionResourcesResponseUnmarshaller.Instance;

            return Invoke<DeleteServiceFunctionResourcesResponse>(request, options);
        }
#else
        internal virtual DeleteServiceFunctionResourcesResponse DeleteServiceFunctionResources(DeleteServiceFunctionResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceFunctionResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceFunctionResourcesResponseUnmarshaller.Instance;

            return Invoke<DeleteServiceFunctionResourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes resources from a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteServiceFunctionResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteServiceFunctionResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteServiceFunctionResources">REST API Reference for DeleteServiceFunctionResources Operation</seealso>
        public virtual Task<DeleteServiceFunctionResourcesResponse> DeleteServiceFunctionResourcesAsync(DeleteServiceFunctionResourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteServiceFunctionResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteServiceFunctionResourcesResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteServiceFunctionResourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSystem service method.</param>
        /// <returns>The response from the DeleteSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteSystem">REST API Reference for DeleteSystem Operation</seealso>
        public virtual DeleteSystemResponse DeleteSystem(DeleteSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSystemResponseUnmarshaller.Instance;

            return Invoke<DeleteSystemResponse>(request, options);
        }
#else
        internal virtual DeleteSystemResponse DeleteSystem(DeleteSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSystemResponseUnmarshaller.Instance;

            return Invoke<DeleteSystemResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteSystem">REST API Reference for DeleteSystem Operation</seealso>
        public virtual Task<DeleteSystemResponse> DeleteSystemAsync(DeleteSystemRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteSystemResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteSystemResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTest service method.</param>
        /// <returns>The response from the DeleteTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTest">REST API Reference for DeleteTest Operation</seealso>
        public virtual DeleteTestResponse DeleteTest(DeleteTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestResponseUnmarshaller.Instance;

            return Invoke<DeleteTestResponse>(request, options);
        }
#else
        internal virtual DeleteTestResponse DeleteTest(DeleteTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestResponseUnmarshaller.Instance;

            return Invoke<DeleteTestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTest">REST API Reference for DeleteTest Operation</seealso>
        public virtual Task<DeleteTestResponse> DeleteTestAsync(DeleteTestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes monitoring sources from a test. The operation is transactional and idempotent
        /// — removing a source that is not attached is a no-op.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestSources service method.</param>
        /// <returns>The response from the DeleteTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestSources">REST API Reference for DeleteTestSources Operation</seealso>
        public virtual DeleteTestSourcesResponse DeleteTestSources(DeleteTestSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestSourcesResponseUnmarshaller.Instance;

            return Invoke<DeleteTestSourcesResponse>(request, options);
        }
#else
        internal virtual DeleteTestSourcesResponse DeleteTestSources(DeleteTestSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestSourcesResponseUnmarshaller.Instance;

            return Invoke<DeleteTestSourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes monitoring sources from a test. The operation is transactional and idempotent
        /// — removing a source that is not attached is a no-op.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestSources">REST API Reference for DeleteTestSources Operation</seealso>
        public virtual Task<DeleteTestSourcesResponse> DeleteTestSourcesAsync(DeleteTestSourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestSourcesResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTestSourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom test template and all of its versions. You can't delete recommended
        /// test templates.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestTemplate service method.</param>
        /// <returns>The response from the DeleteTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestTemplate">REST API Reference for DeleteTestTemplate Operation</seealso>
        public virtual DeleteTestTemplateResponse DeleteTestTemplate(DeleteTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestTemplateResponseUnmarshaller.Instance;

            return Invoke<DeleteTestTemplateResponse>(request, options);
        }
#else
        internal virtual DeleteTestTemplateResponse DeleteTestTemplate(DeleteTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestTemplateResponseUnmarshaller.Instance;

            return Invoke<DeleteTestTemplateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a custom test template and all of its versions. You can't delete recommended
        /// test templates.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteTestTemplate">REST API Reference for DeleteTestTemplate Operation</seealso>
        public virtual Task<DeleteTestTemplateResponse> DeleteTestTemplateAsync(DeleteTestTemplateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTestTemplateResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTestTemplateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteUserJourney service method.</param>
        /// <returns>The response from the DeleteUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteUserJourney">REST API Reference for DeleteUserJourney Operation</seealso>
        public virtual DeleteUserJourneyResponse DeleteUserJourney(DeleteUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteUserJourneyResponseUnmarshaller.Instance;

            return Invoke<DeleteUserJourneyResponse>(request, options);
        }
#else
        internal virtual DeleteUserJourneyResponse DeleteUserJourney(DeleteUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteUserJourneyResponseUnmarshaller.Instance;

            return Invoke<DeleteUserJourneyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/DeleteUserJourney">REST API Reference for DeleteUserJourney Operation</seealso>
        public virtual Task<DeleteUserJourneyResponse> DeleteUserJourneyAsync(DeleteUserJourneyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteUserJourneyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteUserJourneyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the dependency insights generated for a service. The response reports the
        /// current generation status; insights are populated once generation has completed. If
        /// generation failed, the response includes an error code, whose possible values are
        /// listed under the response's errorCode field, and a message describing the cause. To
        /// use this operation, you must have the <c>resiliencehub:GetDependencyInsights</c> permission
        /// on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDependencyInsights service method.</param>
        /// <returns>The response from the GetDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetDependencyInsights">REST API Reference for GetDependencyInsights Operation</seealso>
        public virtual GetDependencyInsightsResponse GetDependencyInsights(GetDependencyInsightsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDependencyInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDependencyInsightsResponseUnmarshaller.Instance;

            return Invoke<GetDependencyInsightsResponse>(request, options);
        }
#else
        internal virtual GetDependencyInsightsResponse GetDependencyInsights(GetDependencyInsightsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDependencyInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDependencyInsightsResponseUnmarshaller.Instance;

            return Invoke<GetDependencyInsightsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the dependency insights generated for a service. The response reports the
        /// current generation status; insights are populated once generation has completed. If
        /// generation failed, the response includes an error code, whose possible values are
        /// listed under the response's errorCode field, and a message describing the cause. To
        /// use this operation, you must have the <c>resiliencehub:GetDependencyInsights</c> permission
        /// on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDependencyInsights service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetDependencyInsights">REST API Reference for GetDependencyInsights Operation</seealso>
        public virtual Task<GetDependencyInsightsResponse> GetDependencyInsightsAsync(GetDependencyInsightsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDependencyInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDependencyInsightsResponseUnmarshaller.Instance;

            return InvokeAsync<GetDependencyInsightsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a finding by findingId.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFailureModeFinding service method.</param>
        /// <returns>The response from the GetFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetFailureModeFinding">REST API Reference for GetFailureModeFinding Operation</seealso>
        public virtual GetFailureModeFindingResponse GetFailureModeFinding(GetFailureModeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFailureModeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFailureModeFindingResponseUnmarshaller.Instance;

            return Invoke<GetFailureModeFindingResponse>(request, options);
        }
#else
        internal virtual GetFailureModeFindingResponse GetFailureModeFinding(GetFailureModeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFailureModeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFailureModeFindingResponseUnmarshaller.Instance;

            return Invoke<GetFailureModeFindingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a finding by findingId.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFailureModeFinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetFailureModeFinding">REST API Reference for GetFailureModeFinding Operation</seealso>
        public virtual Task<GetFailureModeFindingResponse> GetFailureModeFindingAsync(GetFailureModeFindingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFailureModeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFailureModeFindingResponseUnmarshaller.Instance;

            return InvokeAsync<GetFailureModeFindingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a resilience policy by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPolicy service method.</param>
        /// <returns>The response from the GetPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetPolicy">REST API Reference for GetPolicy Operation</seealso>
        public virtual GetPolicyResponse GetPolicy(GetPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPolicyResponseUnmarshaller.Instance;

            return Invoke<GetPolicyResponse>(request, options);
        }
#else
        internal virtual GetPolicyResponse GetPolicy(GetPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPolicyResponseUnmarshaller.Instance;

            return Invoke<GetPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a resilience policy by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetPolicy">REST API Reference for GetPolicy Operation</seealso>
        public virtual Task<GetPolicyResponse> GetPolicyAsync(GetPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the resilience score of a service, or previews it under a proposed scoring
        /// configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResilienceScore service method.</param>
        /// <returns>The response from the GetResilienceScore service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetResilienceScore">REST API Reference for GetResilienceScore Operation</seealso>
        public virtual GetResilienceScoreResponse GetResilienceScore(GetResilienceScoreRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResilienceScoreRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResilienceScoreResponseUnmarshaller.Instance;

            return Invoke<GetResilienceScoreResponse>(request, options);
        }
#else
        internal virtual GetResilienceScoreResponse GetResilienceScore(GetResilienceScoreRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResilienceScoreRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResilienceScoreResponseUnmarshaller.Instance;

            return Invoke<GetResilienceScoreResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the resilience score of a service, or previews it under a proposed scoring
        /// configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResilienceScore service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResilienceScore service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetResilienceScore">REST API Reference for GetResilienceScore Operation</seealso>
        public virtual Task<GetResilienceScoreResponse> GetResilienceScoreAsync(GetResilienceScoreRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResilienceScoreRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResilienceScoreResponseUnmarshaller.Instance;

            return InvokeAsync<GetResilienceScoreResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the active resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetScoringConfiguration service method.</param>
        /// <returns>The response from the GetScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetScoringConfiguration">REST API Reference for GetScoringConfiguration Operation</seealso>
        public virtual GetScoringConfigurationResponse GetScoringConfiguration(GetScoringConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetScoringConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetScoringConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetScoringConfigurationResponse>(request, options);
        }
#else
        internal virtual GetScoringConfigurationResponse GetScoringConfiguration(GetScoringConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetScoringConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetScoringConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetScoringConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the active resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetScoringConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetScoringConfiguration">REST API Reference for GetScoringConfiguration Operation</seealso>
        public virtual Task<GetScoringConfigurationResponse> GetScoringConfigurationAsync(GetScoringConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetScoringConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetScoringConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetScoringConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a service by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetService service method.</param>
        /// <returns>The response from the GetService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetService">REST API Reference for GetService Operation</seealso>
        public virtual GetServiceResponse GetService(GetServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetServiceResponseUnmarshaller.Instance;

            return Invoke<GetServiceResponse>(request, options);
        }
#else
        internal virtual GetServiceResponse GetService(GetServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetServiceResponseUnmarshaller.Instance;

            return Invoke<GetServiceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a service by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetService">REST API Reference for GetService Operation</seealso>
        public virtual Task<GetServiceResponse> GetServiceAsync(GetServiceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetServiceResponseUnmarshaller.Instance;

            return InvokeAsync<GetServiceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a system by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSystem service method.</param>
        /// <returns>The response from the GetSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetSystem">REST API Reference for GetSystem Operation</seealso>
        public virtual GetSystemResponse GetSystem(GetSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSystemResponseUnmarshaller.Instance;

            return Invoke<GetSystemResponse>(request, options);
        }
#else
        internal virtual GetSystemResponse GetSystem(GetSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSystemResponseUnmarshaller.Instance;

            return Invoke<GetSystemResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a system by ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetSystem">REST API Reference for GetSystem Operation</seealso>
        public virtual Task<GetSystemResponse> GetSystemAsync(GetSystemRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSystemResponseUnmarshaller.Instance;

            return InvokeAsync<GetSystemResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a test by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTest service method.</param>
        /// <returns>The response from the GetTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTest">REST API Reference for GetTest Operation</seealso>
        public virtual GetTestResponse GetTest(GetTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestResponseUnmarshaller.Instance;

            return Invoke<GetTestResponse>(request, options);
        }
#else
        internal virtual GetTestResponse GetTest(GetTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestResponseUnmarshaller.Instance;

            return Invoke<GetTestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a test by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTest">REST API Reference for GetTest Operation</seealso>
        public virtual Task<GetTestResponse> GetTestAsync(GetTestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestResponseUnmarshaller.Instance;

            return InvokeAsync<GetTestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a test run by ID, including its status, results, and the configuration snapshotted
        /// when the run started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestRun service method.</param>
        /// <returns>The response from the GetTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestRun">REST API Reference for GetTestRun Operation</seealso>
        public virtual GetTestRunResponse GetTestRun(GetTestRunRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestRunResponseUnmarshaller.Instance;

            return Invoke<GetTestRunResponse>(request, options);
        }
#else
        internal virtual GetTestRunResponse GetTestRun(GetTestRunRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestRunResponseUnmarshaller.Instance;

            return Invoke<GetTestRunResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a test run by ID, including its status, results, and the configuration snapshotted
        /// when the run started.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestRun">REST API Reference for GetTestRun Operation</seealso>
        public virtual Task<GetTestRunResponse> GetTestRunAsync(GetTestRunRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestRunResponseUnmarshaller.Instance;

            return InvokeAsync<GetTestRunResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a resilience test template by ARN, including the parameters it accepts and
        /// the fault actions it runs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestTemplate service method.</param>
        /// <returns>The response from the GetTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestTemplate">REST API Reference for GetTestTemplate Operation</seealso>
        public virtual GetTestTemplateResponse GetTestTemplate(GetTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestTemplateResponseUnmarshaller.Instance;

            return Invoke<GetTestTemplateResponse>(request, options);
        }
#else
        internal virtual GetTestTemplateResponse GetTestTemplate(GetTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestTemplateResponseUnmarshaller.Instance;

            return Invoke<GetTestTemplateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a resilience test template by ARN, including the parameters it accepts and
        /// the fault actions it runs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetTestTemplate">REST API Reference for GetTestTemplate Operation</seealso>
        public virtual Task<GetTestTemplateResponse> GetTestTemplateAsync(GetTestTemplateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTestTemplateResponseUnmarshaller.Instance;

            return InvokeAsync<GetTestTemplateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetUserJourney service method.</param>
        /// <returns>The response from the GetUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetUserJourney">REST API Reference for GetUserJourney Operation</seealso>
        public virtual GetUserJourneyResponse GetUserJourney(GetUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetUserJourneyResponseUnmarshaller.Instance;

            return Invoke<GetUserJourneyResponse>(request, options);
        }
#else
        internal virtual GetUserJourneyResponse GetUserJourney(GetUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetUserJourneyResponseUnmarshaller.Instance;

            return Invoke<GetUserJourneyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/GetUserJourney">REST API Reference for GetUserJourney Operation</seealso>
        public virtual Task<GetUserJourneyResponse> GetUserJourneyAsync(GetUserJourneyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetUserJourneyResponseUnmarshaller.Instance;

            return InvokeAsync<GetUserJourneyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Imports a V1 app into the V2 resource model, creating a service with the same name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportApp service method.</param>
        /// <returns>The response from the ImportApp service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportApp">REST API Reference for ImportApp Operation</seealso>
        public virtual ImportAppResponse ImportApp(ImportAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportAppResponseUnmarshaller.Instance;

            return Invoke<ImportAppResponse>(request, options);
        }
#else
        internal virtual ImportAppResponse ImportApp(ImportAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportAppResponseUnmarshaller.Instance;

            return Invoke<ImportAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Imports a V1 app into the V2 resource model, creating a service with the same name.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ImportApp service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportApp">REST API Reference for ImportApp Operation</seealso>
        public virtual Task<ImportAppResponse> ImportAppAsync(ImportAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportAppResponseUnmarshaller.Instance;

            return InvokeAsync<ImportAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Imports a V1 policy into V2, mapping RTO/RPO values from V1 scenarios.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportPolicy service method.</param>
        /// <returns>The response from the ImportPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportPolicy">REST API Reference for ImportPolicy Operation</seealso>
        public virtual ImportPolicyResponse ImportPolicy(ImportPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportPolicyResponseUnmarshaller.Instance;

            return Invoke<ImportPolicyResponse>(request, options);
        }
#else
        internal virtual ImportPolicyResponse ImportPolicy(ImportPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportPolicyResponseUnmarshaller.Instance;

            return Invoke<ImportPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Imports a V1 policy into V2, mapping RTO/RPO values from V1 scenarios.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ImportPolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ImportPolicy">REST API Reference for ImportPolicy Operation</seealso>
        public virtual Task<ImportPolicyResponse> ImportPolicyAsync(ImportPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<ImportPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists resilience assertions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssertions service method.</param>
        /// <returns>The response from the ListAssertions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListAssertions">REST API Reference for ListAssertions Operation</seealso>
        public virtual ListAssertionsResponse ListAssertions(ListAssertionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssertionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssertionsResponseUnmarshaller.Instance;

            return Invoke<ListAssertionsResponse>(request, options);
        }
#else
        internal virtual ListAssertionsResponse ListAssertions(ListAssertionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssertionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssertionsResponseUnmarshaller.Instance;

            return Invoke<ListAssertionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists resilience assertions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssertions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssertions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListAssertions">REST API Reference for ListAssertions Operation</seealso>
        public virtual Task<ListAssertionsResponse> ListAssertionsAsync(ListAssertionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssertionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssertionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssertionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists dependencies discovered for services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDependencies service method.</param>
        /// <returns>The response from the ListDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListDependencies">REST API Reference for ListDependencies Operation</seealso>
        public virtual ListDependenciesResponse ListDependencies(ListDependenciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDependenciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDependenciesResponseUnmarshaller.Instance;

            return Invoke<ListDependenciesResponse>(request, options);
        }
#else
        internal virtual ListDependenciesResponse ListDependencies(ListDependenciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDependenciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDependenciesResponseUnmarshaller.Instance;

            return Invoke<ListDependenciesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists dependencies discovered for services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDependencies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListDependencies">REST API Reference for ListDependencies Operation</seealso>
        public virtual Task<ListDependenciesResponse> ListDependenciesAsync(ListDependenciesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDependenciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDependenciesResponseUnmarshaller.Instance;

            return InvokeAsync<ListDependenciesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists failure mode assessments.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeAssessments service method.</param>
        /// <returns>The response from the ListFailureModeAssessments service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeAssessments">REST API Reference for ListFailureModeAssessments Operation</seealso>
        public virtual ListFailureModeAssessmentsResponse ListFailureModeAssessments(ListFailureModeAssessmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFailureModeAssessmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFailureModeAssessmentsResponseUnmarshaller.Instance;

            return Invoke<ListFailureModeAssessmentsResponse>(request, options);
        }
#else
        internal virtual ListFailureModeAssessmentsResponse ListFailureModeAssessments(ListFailureModeAssessmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFailureModeAssessmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFailureModeAssessmentsResponseUnmarshaller.Instance;

            return Invoke<ListFailureModeAssessmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists failure mode assessments.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeAssessments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFailureModeAssessments service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeAssessments">REST API Reference for ListFailureModeAssessments Operation</seealso>
        public virtual Task<ListFailureModeAssessmentsResponse> ListFailureModeAssessmentsAsync(ListFailureModeAssessmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFailureModeAssessmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFailureModeAssessmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListFailureModeAssessmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// List findings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeFindings service method.</param>
        /// <returns>The response from the ListFailureModeFindings service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeFindings">REST API Reference for ListFailureModeFindings Operation</seealso>
        public virtual ListFailureModeFindingsResponse ListFailureModeFindings(ListFailureModeFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFailureModeFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFailureModeFindingsResponseUnmarshaller.Instance;

            return Invoke<ListFailureModeFindingsResponse>(request, options);
        }
#else
        internal virtual ListFailureModeFindingsResponse ListFailureModeFindings(ListFailureModeFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFailureModeFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFailureModeFindingsResponseUnmarshaller.Instance;

            return Invoke<ListFailureModeFindingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// List findings.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFailureModeFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFailureModeFindings service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListFailureModeFindings">REST API Reference for ListFailureModeFindings Operation</seealso>
        public virtual Task<ListFailureModeFindingsResponse> ListFailureModeFindingsAsync(ListFailureModeFindingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFailureModeFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFailureModeFindingsResponseUnmarshaller.Instance;

            return InvokeAsync<ListFailureModeFindingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists input sources for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInputSources service method.</param>
        /// <returns>The response from the ListInputSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListInputSources">REST API Reference for ListInputSources Operation</seealso>
        public virtual ListInputSourcesResponse ListInputSources(ListInputSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInputSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInputSourcesResponseUnmarshaller.Instance;

            return Invoke<ListInputSourcesResponse>(request, options);
        }
#else
        internal virtual ListInputSourcesResponse ListInputSources(ListInputSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInputSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInputSourcesResponseUnmarshaller.Instance;

            return Invoke<ListInputSourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists input sources for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInputSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInputSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListInputSources">REST API Reference for ListInputSources Operation</seealso>
        public virtual Task<ListInputSourcesResponse> ListInputSourcesAsync(ListInputSourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInputSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInputSourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListInputSourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists resilience policies.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicies service method.</param>
        /// <returns>The response from the ListPolicies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicies">REST API Reference for ListPolicies Operation</seealso>
        public virtual ListPoliciesResponse ListPolicies(ListPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListPoliciesResponse>(request, options);
        }
#else
        internal virtual ListPoliciesResponse ListPolicies(ListPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListPoliciesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists resilience policies.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPolicies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicies">REST API Reference for ListPolicies Operation</seealso>
        public virtual Task<ListPoliciesResponse> ListPoliciesAsync(ListPoliciesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPoliciesResponseUnmarshaller.Instance;

            return InvokeAsync<ListPoliciesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists events for a resilience policy, including services that started or stopped using
        /// it, changes to cross-account sharing, and deletion of the policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicyEvents service method.</param>
        /// <returns>The response from the ListPolicyEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicyEvents">REST API Reference for ListPolicyEvents Operation</seealso>
        public virtual ListPolicyEventsResponse ListPolicyEvents(ListPolicyEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPolicyEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPolicyEventsResponseUnmarshaller.Instance;

            return Invoke<ListPolicyEventsResponse>(request, options);
        }
#else
        internal virtual ListPolicyEventsResponse ListPolicyEvents(ListPolicyEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPolicyEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPolicyEventsResponseUnmarshaller.Instance;

            return Invoke<ListPolicyEventsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists events for a resilience policy, including services that started or stopped using
        /// it, changes to cross-account sharing, and deletion of the policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPolicyEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPolicyEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListPolicyEvents">REST API Reference for ListPolicyEvents Operation</seealso>
        public virtual Task<ListPolicyEventsResponse> ListPolicyEventsAsync(ListPolicyEventsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPolicyEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPolicyEventsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPolicyEventsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// List reports for a service, or all reports owned by the account if serviceArn is not
        /// provided.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListReports service method.</param>
        /// <returns>The response from the ListReports service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListReports">REST API Reference for ListReports Operation</seealso>
        public virtual ListReportsResponse ListReports(ListReportsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListReportsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListReportsResponseUnmarshaller.Instance;

            return Invoke<ListReportsResponse>(request, options);
        }
#else
        internal virtual ListReportsResponse ListReports(ListReportsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListReportsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListReportsResponseUnmarshaller.Instance;

            return Invoke<ListReportsResponse>(request, options);
        }
#endif

        /// <summary>
        /// List reports for a service, or all reports owned by the account if serviceArn is not
        /// provided.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListReports service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListReports service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListReports">REST API Reference for ListReports Operation</seealso>
        public virtual Task<ListReportsResponse> ListReportsAsync(ListReportsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListReportsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListReportsResponseUnmarshaller.Instance;

            return InvokeAsync<ListReportsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the AWS resources that AWS Fault Injection Service (AWS FIS) resolved as targets
        /// for a test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResolvedTestRunTargetResources service method.</param>
        /// <returns>The response from the ListResolvedTestRunTargetResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResolvedTestRunTargetResources">REST API Reference for ListResolvedTestRunTargetResources Operation</seealso>
        public virtual ListResolvedTestRunTargetResourcesResponse ListResolvedTestRunTargetResources(ListResolvedTestRunTargetResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResolvedTestRunTargetResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResolvedTestRunTargetResourcesResponseUnmarshaller.Instance;

            return Invoke<ListResolvedTestRunTargetResourcesResponse>(request, options);
        }
#else
        internal virtual ListResolvedTestRunTargetResourcesResponse ListResolvedTestRunTargetResources(ListResolvedTestRunTargetResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResolvedTestRunTargetResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResolvedTestRunTargetResourcesResponseUnmarshaller.Instance;

            return Invoke<ListResolvedTestRunTargetResourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the AWS resources that AWS Fault Injection Service (AWS FIS) resolved as targets
        /// for a test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResolvedTestRunTargetResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListResolvedTestRunTargetResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResolvedTestRunTargetResources">REST API Reference for ListResolvedTestRunTargetResources Operation</seealso>
        public virtual Task<ListResolvedTestRunTargetResourcesResponse> ListResolvedTestRunTargetResourcesAsync(ListResolvedTestRunTargetResourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResolvedTestRunTargetResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResolvedTestRunTargetResourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListResolvedTestRunTargetResourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// List resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResources service method.</param>
        /// <returns>The response from the ListResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResources">REST API Reference for ListResources Operation</seealso>
        public virtual ListResourcesResponse ListResources(ListResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourcesResponseUnmarshaller.Instance;

            return Invoke<ListResourcesResponse>(request, options);
        }
#else
        internal virtual ListResourcesResponse ListResources(ListResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourcesResponseUnmarshaller.Instance;

            return Invoke<ListResourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// List resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListResources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListResources">REST API Reference for ListResources Operation</seealso>
        public virtual Task<ListResourcesResponse> ListResourcesAsync(ListResourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListResourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListResourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceEvents service method.</param>
        /// <returns>The response from the ListServiceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceEvents">REST API Reference for ListServiceEvents Operation</seealso>
        public virtual ListServiceEventsResponse ListServiceEvents(ListServiceEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceEventsResponseUnmarshaller.Instance;

            return Invoke<ListServiceEventsResponse>(request, options);
        }
#else
        internal virtual ListServiceEventsResponse ListServiceEvents(ListServiceEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceEventsResponseUnmarshaller.Instance;

            return Invoke<ListServiceEventsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceEvents">REST API Reference for ListServiceEvents Operation</seealso>
        public virtual Task<ListServiceEventsResponse> ListServiceEventsAsync(ListServiceEventsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceEventsResponseUnmarshaller.Instance;

            return InvokeAsync<ListServiceEventsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists service functions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceFunctions service method.</param>
        /// <returns>The response from the ListServiceFunctions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceFunctions">REST API Reference for ListServiceFunctions Operation</seealso>
        public virtual ListServiceFunctionsResponse ListServiceFunctions(ListServiceFunctionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceFunctionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceFunctionsResponseUnmarshaller.Instance;

            return Invoke<ListServiceFunctionsResponse>(request, options);
        }
#else
        internal virtual ListServiceFunctionsResponse ListServiceFunctions(ListServiceFunctionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceFunctionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceFunctionsResponseUnmarshaller.Instance;

            return Invoke<ListServiceFunctionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists service functions for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceFunctions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceFunctions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceFunctions">REST API Reference for ListServiceFunctions Operation</seealso>
        public virtual Task<ListServiceFunctionsResponse> ListServiceFunctionsAsync(ListServiceFunctionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceFunctionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceFunctionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListServiceFunctionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists score events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceScoreEvents service method.</param>
        /// <returns>The response from the ListServiceScoreEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceScoreEvents">REST API Reference for ListServiceScoreEvents Operation</seealso>
        public virtual ListServiceScoreEventsResponse ListServiceScoreEvents(ListServiceScoreEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceScoreEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceScoreEventsResponseUnmarshaller.Instance;

            return Invoke<ListServiceScoreEventsResponse>(request, options);
        }
#else
        internal virtual ListServiceScoreEventsResponse ListServiceScoreEvents(ListServiceScoreEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceScoreEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceScoreEventsResponseUnmarshaller.Instance;

            return Invoke<ListServiceScoreEventsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists score events for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceScoreEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceScoreEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceScoreEvents">REST API Reference for ListServiceScoreEvents Operation</seealso>
        public virtual Task<ListServiceScoreEventsResponse> ListServiceScoreEventsAsync(ListServiceScoreEventsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceScoreEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceScoreEventsResponseUnmarshaller.Instance;

            return InvokeAsync<ListServiceScoreEventsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists topology edges for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceTopologyEdges service method.</param>
        /// <returns>The response from the ListServiceTopologyEdges service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceTopologyEdges">REST API Reference for ListServiceTopologyEdges Operation</seealso>
        public virtual ListServiceTopologyEdgesResponse ListServiceTopologyEdges(ListServiceTopologyEdgesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceTopologyEdgesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceTopologyEdgesResponseUnmarshaller.Instance;

            return Invoke<ListServiceTopologyEdgesResponse>(request, options);
        }
#else
        internal virtual ListServiceTopologyEdgesResponse ListServiceTopologyEdges(ListServiceTopologyEdgesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceTopologyEdgesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceTopologyEdgesResponseUnmarshaller.Instance;

            return Invoke<ListServiceTopologyEdgesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists topology edges for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServiceTopologyEdges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServiceTopologyEdges service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServiceTopologyEdges">REST API Reference for ListServiceTopologyEdges Operation</seealso>
        public virtual Task<ListServiceTopologyEdgesResponse> ListServiceTopologyEdgesAsync(ListServiceTopologyEdgesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServiceTopologyEdgesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServiceTopologyEdgesResponseUnmarshaller.Instance;

            return InvokeAsync<ListServiceTopologyEdgesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServices service method.</param>
        /// <returns>The response from the ListServices service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServices">REST API Reference for ListServices Operation</seealso>
        public virtual ListServicesResponse ListServices(ListServicesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServicesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServicesResponseUnmarshaller.Instance;

            return Invoke<ListServicesResponse>(request, options);
        }
#else
        internal virtual ListServicesResponse ListServices(ListServicesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServicesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServicesResponseUnmarshaller.Instance;

            return Invoke<ListServicesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists services.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListServices service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListServices service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListServices">REST API Reference for ListServices Operation</seealso>
        public virtual Task<ListServicesResponse> ListServicesAsync(ListServicesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListServicesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListServicesResponseUnmarshaller.Instance;

            return InvokeAsync<ListServicesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists events for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystemEvents service method.</param>
        /// <returns>The response from the ListSystemEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystemEvents">REST API Reference for ListSystemEvents Operation</seealso>
        public virtual ListSystemEventsResponse ListSystemEvents(ListSystemEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSystemEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSystemEventsResponseUnmarshaller.Instance;

            return Invoke<ListSystemEventsResponse>(request, options);
        }
#else
        internal virtual ListSystemEventsResponse ListSystemEvents(ListSystemEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSystemEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSystemEventsResponseUnmarshaller.Instance;

            return Invoke<ListSystemEventsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists events for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystemEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSystemEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystemEvents">REST API Reference for ListSystemEvents Operation</seealso>
        public virtual Task<ListSystemEventsResponse> ListSystemEventsAsync(ListSystemEventsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSystemEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSystemEventsResponseUnmarshaller.Instance;

            return InvokeAsync<ListSystemEventsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists systems.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystems service method.</param>
        /// <returns>The response from the ListSystems service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystems">REST API Reference for ListSystems Operation</seealso>
        public virtual ListSystemsResponse ListSystems(ListSystemsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSystemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSystemsResponseUnmarshaller.Instance;

            return Invoke<ListSystemsResponse>(request, options);
        }
#else
        internal virtual ListSystemsResponse ListSystems(ListSystemsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSystemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSystemsResponseUnmarshaller.Instance;

            return Invoke<ListSystemsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists systems.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSystems service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSystems service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListSystems">REST API Reference for ListSystems Operation</seealso>
        public virtual Task<ListSystemsResponse> ListSystemsAsync(ListSystemsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSystemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSystemsResponseUnmarshaller.Instance;

            return InvokeAsync<ListSystemsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Lists the tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the dependencies that a test run blocked. Each dependency reflects the discovered
        /// classification captured when the run started, so results do not change if a dependency
        /// is reclassified after the run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunDependencies service method.</param>
        /// <returns>The response from the ListTestRunDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunDependencies">REST API Reference for ListTestRunDependencies Operation</seealso>
        public virtual ListTestRunDependenciesResponse ListTestRunDependencies(ListTestRunDependenciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunDependenciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunDependenciesResponseUnmarshaller.Instance;

            return Invoke<ListTestRunDependenciesResponse>(request, options);
        }
#else
        internal virtual ListTestRunDependenciesResponse ListTestRunDependencies(ListTestRunDependenciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunDependenciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunDependenciesResponseUnmarshaller.Instance;

            return Invoke<ListTestRunDependenciesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the dependencies that a test run blocked. Each dependency reflects the discovered
        /// classification captured when the run started, so results do not change if a dependency
        /// is reclassified after the run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunDependencies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunDependencies service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunDependencies">REST API Reference for ListTestRunDependencies Operation</seealso>
        public virtual Task<ListTestRunDependenciesResponse> ListTestRunDependenciesAsync(ListTestRunDependenciesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunDependenciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunDependenciesResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestRunDependenciesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the events in a test run's timeline.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunEvents service method.</param>
        /// <returns>The response from the ListTestRunEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunEvents">REST API Reference for ListTestRunEvents Operation</seealso>
        public virtual ListTestRunEventsResponse ListTestRunEvents(ListTestRunEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunEventsResponseUnmarshaller.Instance;

            return Invoke<ListTestRunEventsResponse>(request, options);
        }
#else
        internal virtual ListTestRunEventsResponse ListTestRunEvents(ListTestRunEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunEventsResponseUnmarshaller.Instance;

            return Invoke<ListTestRunEventsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the events in a test run's timeline.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunEvents">REST API Reference for ListTestRunEvents Operation</seealso>
        public virtual Task<ListTestRunEventsResponse> ListTestRunEventsAsync(ListTestRunEventsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunEventsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestRunEventsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the state-change events observed for a test run monitoring source. Events are
        /// returned for one source per call, in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSourceEvents service method.</param>
        /// <returns>The response from the ListTestRunSourceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSourceEvents">REST API Reference for ListTestRunSourceEvents Operation</seealso>
        public virtual ListTestRunSourceEventsResponse ListTestRunSourceEvents(ListTestRunSourceEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunSourceEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunSourceEventsResponseUnmarshaller.Instance;

            return Invoke<ListTestRunSourceEventsResponse>(request, options);
        }
#else
        internal virtual ListTestRunSourceEventsResponse ListTestRunSourceEvents(ListTestRunSourceEventsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunSourceEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunSourceEventsResponseUnmarshaller.Instance;

            return Invoke<ListTestRunSourceEventsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the state-change events observed for a test run monitoring source. Events are
        /// returned for one source per call, in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSourceEvents service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunSourceEvents service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSourceEvents">REST API Reference for ListTestRunSourceEvents Operation</seealso>
        public virtual Task<ListTestRunSourceEventsResponse> ListTestRunSourceEventsAsync(ListTestRunSourceEventsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunSourceEventsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunSourceEventsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestRunSourceEventsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the monitoring source snapshots captured for a test run, optionally filtered
        /// by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSources service method.</param>
        /// <returns>The response from the ListTestRunSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSources">REST API Reference for ListTestRunSources Operation</seealso>
        public virtual ListTestRunSourcesResponse ListTestRunSources(ListTestRunSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunSourcesResponseUnmarshaller.Instance;

            return Invoke<ListTestRunSourcesResponse>(request, options);
        }
#else
        internal virtual ListTestRunSourcesResponse ListTestRunSources(ListTestRunSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunSourcesResponseUnmarshaller.Instance;

            return Invoke<ListTestRunSourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the monitoring source snapshots captured for a test run, optionally filtered
        /// by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRunSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRunSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRunSources">REST API Reference for ListTestRunSources Operation</seealso>
        public virtual Task<ListTestRunSourcesResponse> ListTestRunSourcesAsync(ListTestRunSourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunSourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestRunSourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the runs of a test, or all test runs for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRuns service method.</param>
        /// <returns>The response from the ListTestRuns service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRuns">REST API Reference for ListTestRuns Operation</seealso>
        public virtual ListTestRunsResponse ListTestRuns(ListTestRunsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunsResponseUnmarshaller.Instance;

            return Invoke<ListTestRunsResponse>(request, options);
        }
#else
        internal virtual ListTestRunsResponse ListTestRuns(ListTestRunsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunsResponseUnmarshaller.Instance;

            return Invoke<ListTestRunsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the runs of a test, or all test runs for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestRuns service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestRuns service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestRuns">REST API Reference for ListTestRuns Operation</seealso>
        public virtual Task<ListTestRunsResponse> ListTestRunsAsync(ListTestRunsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestRunsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestRunsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestRunsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the monitoring sources attached to a test, optionally filtered by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestSources service method.</param>
        /// <returns>The response from the ListTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestSources">REST API Reference for ListTestSources Operation</seealso>
        public virtual ListTestSourcesResponse ListTestSources(ListTestSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestSourcesResponseUnmarshaller.Instance;

            return Invoke<ListTestSourcesResponse>(request, options);
        }
#else
        internal virtual ListTestSourcesResponse ListTestSources(ListTestSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestSourcesResponseUnmarshaller.Instance;

            return Invoke<ListTestSourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the monitoring sources attached to a test, optionally filtered by type.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestSources">REST API Reference for ListTestSources Operation</seealso>
        public virtual Task<ListTestSourcesResponse> ListTestSourcesAsync(ListTestSourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestSourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestSourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the versions of a test template. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplateVersions service method.</param>
        /// <returns>The response from the ListTestTemplateVersions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplateVersions">REST API Reference for ListTestTemplateVersions Operation</seealso>
        public virtual ListTestTemplateVersionsResponse ListTestTemplateVersions(ListTestTemplateVersionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestTemplateVersionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestTemplateVersionsResponseUnmarshaller.Instance;

            return Invoke<ListTestTemplateVersionsResponse>(request, options);
        }
#else
        internal virtual ListTestTemplateVersionsResponse ListTestTemplateVersions(ListTestTemplateVersionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestTemplateVersionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestTemplateVersionsResponseUnmarshaller.Instance;

            return Invoke<ListTestTemplateVersionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the versions of a test template. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplateVersions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestTemplateVersions service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplateVersions">REST API Reference for ListTestTemplateVersions Operation</seealso>
        public virtual Task<ListTestTemplateVersionsResponse> ListTestTemplateVersionsAsync(ListTestTemplateVersionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestTemplateVersionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestTemplateVersionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestTemplateVersionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the available resilience test templates. A test template is a pre-configured,
        /// AWS recommended test that defines which resilience capability to validate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplates service method.</param>
        /// <returns>The response from the ListTestTemplates service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplates">REST API Reference for ListTestTemplates Operation</seealso>
        public virtual ListTestTemplatesResponse ListTestTemplates(ListTestTemplatesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestTemplatesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestTemplatesResponseUnmarshaller.Instance;

            return Invoke<ListTestTemplatesResponse>(request, options);
        }
#else
        internal virtual ListTestTemplatesResponse ListTestTemplates(ListTestTemplatesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestTemplatesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestTemplatesResponseUnmarshaller.Instance;

            return Invoke<ListTestTemplatesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the available resilience test templates. A test template is a pre-configured,
        /// AWS recommended test that defines which resilience capability to validate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTestTemplates service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTestTemplates service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTestTemplates">REST API Reference for ListTestTemplates Operation</seealso>
        public virtual Task<ListTestTemplatesResponse> ListTestTemplatesAsync(ListTestTemplatesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestTemplatesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestTemplatesResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestTemplatesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tests configured for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTests service method.</param>
        /// <returns>The response from the ListTests service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTests">REST API Reference for ListTests Operation</seealso>
        public virtual ListTestsResponse ListTests(ListTestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestsResponseUnmarshaller.Instance;

            return Invoke<ListTestsResponse>(request, options);
        }
#else
        internal virtual ListTestsResponse ListTests(ListTestsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestsResponseUnmarshaller.Instance;

            return Invoke<ListTestsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the tests configured for a service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTests service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTests service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListTests">REST API Reference for ListTests Operation</seealso>
        public virtual Task<ListTestsResponse> ListTestsAsync(ListTestsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTestsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTestsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTestsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists user journeys for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUserJourneys service method.</param>
        /// <returns>The response from the ListUserJourneys service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListUserJourneys">REST API Reference for ListUserJourneys Operation</seealso>
        public virtual ListUserJourneysResponse ListUserJourneys(ListUserJourneysRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUserJourneysRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUserJourneysResponseUnmarshaller.Instance;

            return Invoke<ListUserJourneysResponse>(request, options);
        }
#else
        internal virtual ListUserJourneysResponse ListUserJourneys(ListUserJourneysRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUserJourneysRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUserJourneysResponseUnmarshaller.Instance;

            return Invoke<ListUserJourneysResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists user journeys for a system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUserJourneys service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListUserJourneys service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/ListUserJourneys">REST API Reference for ListUserJourneys Operation</seealso>
        public virtual Task<ListUserJourneysResponse> ListUserJourneysAsync(ListUserJourneysRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUserJourneysRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUserJourneysResponseUnmarshaller.Instance;

            return InvokeAsync<ListUserJourneysResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets the resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutScoringConfiguration service method.</param>
        /// <returns>The response from the PutScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutScoringConfiguration">REST API Reference for PutScoringConfiguration Operation</seealso>
        public virtual PutScoringConfigurationResponse PutScoringConfiguration(PutScoringConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutScoringConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutScoringConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutScoringConfigurationResponse>(request, options);
        }
#else
        internal virtual PutScoringConfigurationResponse PutScoringConfiguration(PutScoringConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutScoringConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutScoringConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutScoringConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets the resilience scoring configuration for your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutScoringConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutScoringConfiguration service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutScoringConfiguration">REST API Reference for PutScoringConfiguration Operation</seealso>
        public virtual Task<PutScoringConfigurationResponse> PutScoringConfigurationAsync(PutScoringConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutScoringConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutScoringConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutScoringConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or updates the monitoring sources on a test. The operation is transactional —
        /// either every source is written or the call fails and nothing is written.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTestSources service method.</param>
        /// <returns>The response from the PutTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutTestSources">REST API Reference for PutTestSources Operation</seealso>
        public virtual PutTestSourcesResponse PutTestSources(PutTestSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTestSourcesResponseUnmarshaller.Instance;

            return Invoke<PutTestSourcesResponse>(request, options);
        }
#else
        internal virtual PutTestSourcesResponse PutTestSources(PutTestSourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTestSourcesResponseUnmarshaller.Instance;

            return Invoke<PutTestSourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds or updates the monitoring sources on a test. The operation is transactional —
        /// either every source is written or the call fails and nothing is written.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTestSources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTestSources service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/PutTestSources">REST API Reference for PutTestSources Operation</seealso>
        public virtual Task<PutTestSourcesResponse> PutTestSourcesAsync(PutTestSourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTestSourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTestSourcesResponseUnmarshaller.Instance;

            return InvokeAsync<PutTestSourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts generating dependency insights for a service. Generation runs asynchronously;
        /// the response returns the initial status, and you retrieve the results with GetDependencyInsights.
        /// To use this operation, you must have the <c>resiliencehub:StartDependencyInsights</c>
        /// permission on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartDependencyInsights service method.</param>
        /// <returns>The response from the StartDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartDependencyInsights">REST API Reference for StartDependencyInsights Operation</seealso>
        public virtual StartDependencyInsightsResponse StartDependencyInsights(StartDependencyInsightsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartDependencyInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartDependencyInsightsResponseUnmarshaller.Instance;

            return Invoke<StartDependencyInsightsResponse>(request, options);
        }
#else
        internal virtual StartDependencyInsightsResponse StartDependencyInsights(StartDependencyInsightsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartDependencyInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartDependencyInsightsResponseUnmarshaller.Instance;

            return Invoke<StartDependencyInsightsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts generating dependency insights for a service. Generation runs asynchronously;
        /// the response returns the initial status, and you retrieve the results with GetDependencyInsights.
        /// To use this operation, you must have the <c>resiliencehub:StartDependencyInsights</c>
        /// permission on the service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartDependencyInsights service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartDependencyInsights service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartDependencyInsights">REST API Reference for StartDependencyInsights Operation</seealso>
        public virtual Task<StartDependencyInsightsResponse> StartDependencyInsightsAsync(StartDependencyInsightsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartDependencyInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartDependencyInsightsResponseUnmarshaller.Instance;

            return InvokeAsync<StartDependencyInsightsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts a failure mode assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartFailureModeAssessment service method.</param>
        /// <returns>The response from the StartFailureModeAssessment service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartFailureModeAssessment">REST API Reference for StartFailureModeAssessment Operation</seealso>
        public virtual StartFailureModeAssessmentResponse StartFailureModeAssessment(StartFailureModeAssessmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartFailureModeAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartFailureModeAssessmentResponseUnmarshaller.Instance;

            return Invoke<StartFailureModeAssessmentResponse>(request, options);
        }
#else
        internal virtual StartFailureModeAssessmentResponse StartFailureModeAssessment(StartFailureModeAssessmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartFailureModeAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartFailureModeAssessmentResponseUnmarshaller.Instance;

            return Invoke<StartFailureModeAssessmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts a failure mode assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartFailureModeAssessment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartFailureModeAssessment service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartFailureModeAssessment">REST API Reference for StartFailureModeAssessment Operation</seealso>
        public virtual Task<StartFailureModeAssessmentResponse> StartFailureModeAssessmentAsync(StartFailureModeAssessmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartFailureModeAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartFailureModeAssessmentResponseUnmarshaller.Instance;

            return InvokeAsync<StartFailureModeAssessmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts a run of a test. Each run scopes to the current resources in the service and
        /// produces a pass or fail outcome.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTestRun service method.</param>
        /// <returns>The response from the StartTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartTestRun">REST API Reference for StartTestRun Operation</seealso>
        public virtual StartTestRunResponse StartTestRun(StartTestRunRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTestRunResponseUnmarshaller.Instance;

            return Invoke<StartTestRunResponse>(request, options);
        }
#else
        internal virtual StartTestRunResponse StartTestRun(StartTestRunRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTestRunResponseUnmarshaller.Instance;

            return Invoke<StartTestRunResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts a run of a test. Each run scopes to the current resources in the service and
        /// produces a pass or fail outcome.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTestRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StartTestRun">REST API Reference for StartTestRun Operation</seealso>
        public virtual Task<StartTestRunResponse> StartTestRunAsync(StartTestRunRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTestRunResponseUnmarshaller.Instance;

            return InvokeAsync<StartTestRunResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Stops an in-progress test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTestRun service method.</param>
        /// <returns>The response from the StopTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StopTestRun">REST API Reference for StopTestRun Operation</seealso>
        public virtual StopTestRunResponse StopTestRun(StopTestRunRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StopTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StopTestRunResponseUnmarshaller.Instance;

            return Invoke<StopTestRunResponse>(request, options);
        }
#else
        internal virtual StopTestRunResponse StopTestRun(StopTestRunRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StopTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StopTestRunResponseUnmarshaller.Instance;

            return Invoke<StopTestRunResponse>(request, options);
        }
#endif

        /// <summary>
        /// Stops an in-progress test run.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StopTestRun service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StopTestRun service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/StopTestRun">REST API Reference for StopTestRun Operation</seealso>
        public virtual Task<StopTestRunResponse> StopTestRunAsync(StopTestRunRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StopTestRunRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StopTestRunResponseUnmarshaller.Instance;

            return InvokeAsync<StopTestRunResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds tags to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds tags to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a resilience assertion.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssertion service method.</param>
        /// <returns>The response from the UpdateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateAssertion">REST API Reference for UpdateAssertion Operation</seealso>
        public virtual UpdateAssertionResponse UpdateAssertion(UpdateAssertionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAssertionResponseUnmarshaller.Instance;

            return Invoke<UpdateAssertionResponse>(request, options);
        }
#else
        internal virtual UpdateAssertionResponse UpdateAssertion(UpdateAssertionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAssertionResponseUnmarshaller.Instance;

            return Invoke<UpdateAssertionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a resilience assertion.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssertion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAssertion service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateAssertion">REST API Reference for UpdateAssertion Operation</seealso>
        public virtual Task<UpdateAssertionResponse> UpdateAssertionAsync(UpdateAssertionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAssertionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAssertionResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAssertionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a dependency classification.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDependency service method.</param>
        /// <returns>The response from the UpdateDependency service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateDependency">REST API Reference for UpdateDependency Operation</seealso>
        public virtual UpdateDependencyResponse UpdateDependency(UpdateDependencyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateDependencyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateDependencyResponseUnmarshaller.Instance;

            return Invoke<UpdateDependencyResponse>(request, options);
        }
#else
        internal virtual UpdateDependencyResponse UpdateDependency(UpdateDependencyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateDependencyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateDependencyResponseUnmarshaller.Instance;

            return Invoke<UpdateDependencyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a dependency classification.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateDependency service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateDependency service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateDependency">REST API Reference for UpdateDependency Operation</seealso>
        public virtual Task<UpdateDependencyResponse> UpdateDependencyAsync(UpdateDependencyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateDependencyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateDependencyResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateDependencyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing finding.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFailureModeFinding service method.</param>
        /// <returns>The response from the UpdateFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateFailureModeFinding">REST API Reference for UpdateFailureModeFinding Operation</seealso>
        public virtual UpdateFailureModeFindingResponse UpdateFailureModeFinding(UpdateFailureModeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFailureModeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFailureModeFindingResponseUnmarshaller.Instance;

            return Invoke<UpdateFailureModeFindingResponse>(request, options);
        }
#else
        internal virtual UpdateFailureModeFindingResponse UpdateFailureModeFinding(UpdateFailureModeFindingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFailureModeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFailureModeFindingResponseUnmarshaller.Instance;

            return Invoke<UpdateFailureModeFindingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing finding.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFailureModeFinding service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateFailureModeFinding service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateFailureModeFinding">REST API Reference for UpdateFailureModeFinding Operation</seealso>
        public virtual Task<UpdateFailureModeFindingResponse> UpdateFailureModeFindingAsync(UpdateFailureModeFindingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFailureModeFindingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFailureModeFindingResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateFailureModeFindingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePolicy service method.</param>
        /// <returns>The response from the UpdatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdatePolicy">REST API Reference for UpdatePolicy Operation</seealso>
        public virtual UpdatePolicyResponse UpdatePolicy(UpdatePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePolicyResponseUnmarshaller.Instance;

            return Invoke<UpdatePolicyResponse>(request, options);
        }
#else
        internal virtual UpdatePolicyResponse UpdatePolicy(UpdatePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePolicyResponseUnmarshaller.Instance;

            return Invoke<UpdatePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing resilience policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePolicy service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdatePolicy">REST API Reference for UpdatePolicy Operation</seealso>
        public virtual Task<UpdatePolicyResponse> UpdatePolicyAsync(UpdatePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<UpdatePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateService service method.</param>
        /// <returns>The response from the UpdateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateService">REST API Reference for UpdateService Operation</seealso>
        public virtual UpdateServiceResponse UpdateService(UpdateServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateServiceResponseUnmarshaller.Instance;

            return Invoke<UpdateServiceResponse>(request, options);
        }
#else
        internal virtual UpdateServiceResponse UpdateService(UpdateServiceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateServiceResponseUnmarshaller.Instance;

            return Invoke<UpdateServiceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateService service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateService service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ServiceQuotaExceededException">
        /// Service quota exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateService">REST API Reference for UpdateService Operation</seealso>
        public virtual Task<UpdateServiceResponse> UpdateServiceAsync(UpdateServiceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateServiceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateServiceResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateServiceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateServiceFunction service method.</param>
        /// <returns>The response from the UpdateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateServiceFunction">REST API Reference for UpdateServiceFunction Operation</seealso>
        public virtual UpdateServiceFunctionResponse UpdateServiceFunction(UpdateServiceFunctionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateServiceFunctionResponseUnmarshaller.Instance;

            return Invoke<UpdateServiceFunctionResponse>(request, options);
        }
#else
        internal virtual UpdateServiceFunctionResponse UpdateServiceFunction(UpdateServiceFunctionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateServiceFunctionResponseUnmarshaller.Instance;

            return Invoke<UpdateServiceFunctionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a service function.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateServiceFunction service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateServiceFunction service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateServiceFunction">REST API Reference for UpdateServiceFunction Operation</seealso>
        public virtual Task<UpdateServiceFunctionResponse> UpdateServiceFunctionAsync(UpdateServiceFunctionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateServiceFunctionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateServiceFunctionResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateServiceFunctionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSystem service method.</param>
        /// <returns>The response from the UpdateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateSystem">REST API Reference for UpdateSystem Operation</seealso>
        public virtual UpdateSystemResponse UpdateSystem(UpdateSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSystemResponseUnmarshaller.Instance;

            return Invoke<UpdateSystemResponse>(request, options);
        }
#else
        internal virtual UpdateSystemResponse UpdateSystem(UpdateSystemRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSystemResponseUnmarshaller.Instance;

            return Invoke<UpdateSystemResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing system.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSystem service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSystem service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateSystem">REST API Reference for UpdateSystem Operation</seealso>
        public virtual Task<UpdateSystemResponse> UpdateSystemAsync(UpdateSystemRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSystemRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSystemResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSystemResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the configuration of an existing test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTest service method.</param>
        /// <returns>The response from the UpdateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTest">REST API Reference for UpdateTest Operation</seealso>
        public virtual UpdateTestResponse UpdateTest(UpdateTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTestResponseUnmarshaller.Instance;

            return Invoke<UpdateTestResponse>(request, options);
        }
#else
        internal virtual UpdateTestResponse UpdateTest(UpdateTestRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTestResponseUnmarshaller.Instance;

            return Invoke<UpdateTestResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the configuration of an existing test.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTest service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTest service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTest">REST API Reference for UpdateTest Operation</seealso>
        public virtual Task<UpdateTestResponse> UpdateTestAsync(UpdateTestRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTestRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTestResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateTestResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the description and organization sharing of a custom test template. These
        /// settings apply to the template as a whole and don't create a new version. To change
        /// the actions or evaluation criteria, use <c>CreateTestTemplateVersion</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTestTemplate service method.</param>
        /// <returns>The response from the UpdateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTestTemplate">REST API Reference for UpdateTestTemplate Operation</seealso>
        public virtual UpdateTestTemplateResponse UpdateTestTemplate(UpdateTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTestTemplateResponseUnmarshaller.Instance;

            return Invoke<UpdateTestTemplateResponse>(request, options);
        }
#else
        internal virtual UpdateTestTemplateResponse UpdateTestTemplate(UpdateTestTemplateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTestTemplateResponseUnmarshaller.Instance;

            return Invoke<UpdateTestTemplateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the description and organization sharing of a custom test template. These
        /// settings apply to the template as a whole and don't create a new version. To change
        /// the actions or evaluation criteria, use <c>CreateTestTemplateVersion</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTestTemplate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTestTemplate service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ThrottlingException">
        /// Too many requests — rate limit exceeded.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateTestTemplate">REST API Reference for UpdateTestTemplate Operation</seealso>
        public virtual Task<UpdateTestTemplateResponse> UpdateTestTemplateAsync(UpdateTestTemplateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTestTemplateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTestTemplateResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateTestTemplateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateUserJourney service method.</param>
        /// <returns>The response from the UpdateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateUserJourney">REST API Reference for UpdateUserJourney Operation</seealso>
        public virtual UpdateUserJourneyResponse UpdateUserJourney(UpdateUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateUserJourneyResponseUnmarshaller.Instance;

            return Invoke<UpdateUserJourneyResponse>(request, options);
        }
#else
        internal virtual UpdateUserJourneyResponse UpdateUserJourney(UpdateUserJourneyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateUserJourneyResponseUnmarshaller.Instance;

            return Invoke<UpdateUserJourneyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing user journey.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateUserJourney service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateUserJourney service method, as returned by Resiliencehubv2.</returns>
        /// <exception cref="Amazon.Resiliencehubv2.Model.AccessDeniedException">
        /// Access denied — caller lacks required permissions.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ConflictException">
        /// Conflict — resource already exists.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.InternalServerException">
        /// Internal service error.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ResourceNotFoundException">
        /// Resource not found.
        /// </exception>
        /// <exception cref="Amazon.Resiliencehubv2.Model.ValidationException">
        /// Validation error — invalid input parameters.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/resiliencehubv2-2026-02-17/UpdateUserJourney">REST API Reference for UpdateUserJourney Operation</seealso>
        public virtual Task<UpdateUserJourneyResponse> UpdateUserJourneyAsync(UpdateUserJourneyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateUserJourneyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateUserJourneyResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateUserJourneyResponse>(request, options, cancellationToken);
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
