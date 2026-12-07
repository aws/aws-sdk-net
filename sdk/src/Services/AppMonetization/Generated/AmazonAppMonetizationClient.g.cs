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
using Amazon.AppMonetization.Model;
using Amazon.AppMonetization.Model.Internal.MarshallTransformations;
using Amazon.AppMonetization.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.AppMonetization
{
    /// <summary>
    /// <para>Implementation for accessing AppMonetization</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS App Monetization is a billing and entitlement service for applications that you
    /// build on AWS. You define pricing plans and usage metrics for an app, record usage
    /// as it occurs, and check whether a user is entitled to a feature. Your users subscribe,
    /// pay, and manage their billing through hosted pages that AWS App Monetization provides.
    /// The service also reports subscription, usage, revenue, and AWS infrastructure cost
    /// analytics for each app.
    /// </summary>
    public partial class AmazonAppMonetizationClient : AmazonServiceClient, IAmazonAppMonetization
    {
        private static IServiceMetadata serviceMetadata = new AmazonAppMonetizationMetadata();
        private IAppMonetizationPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IAppMonetizationPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new AppMonetizationPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonAppMonetizationClient with the credentials loaded from the application's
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
        public AmazonAppMonetizationClient() : base(new AmazonAppMonetizationConfig()) { }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with the credentials loaded from the application's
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
        public AmazonAppMonetizationClient(RegionEndpoint region) : base(new AmazonAppMonetizationConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonAppMonetizationClient Configuration Object</param>
        public AmazonAppMonetizationClient(AmazonAppMonetizationConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonAppMonetizationClient(AWSCredentials credentials)
            : this(credentials, new AmazonAppMonetizationConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAppMonetizationClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonAppMonetizationConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Credentials and an
        /// AmazonAppMonetizationClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonAppMonetizationClient Configuration Object</param>
        public AmazonAppMonetizationClient(AWSCredentials credentials, AmazonAppMonetizationConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonAppMonetizationClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAppMonetizationConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAppMonetizationClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAppMonetizationConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAppMonetizationClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonAppMonetizationClient Configuration Object</param>
        public AmazonAppMonetizationClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonAppMonetizationConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonAppMonetizationClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAppMonetizationConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAppMonetizationClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAppMonetizationConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAppMonetizationClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAppMonetizationClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonAppMonetizationClient Configuration Object</param>
        public AmazonAppMonetizationClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonAppMonetizationConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAppMonetizationEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAppMonetizationAuthSchemeHandler());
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
        /// Archives a metric, removing its definition from the app's draft configuration. The
        /// removal takes effect on the next call to PublishDraft. Already-recorded usage events
        /// and usage history are retained; archiving only stops the metric from aggregating further
        /// usage. Any plan quota or usage pack keyed to the metric is removed with it. If the
        /// metric was published, its metric ID and display name are permanently retired and cannot
        /// be reused.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchiveMetric service method.</param>
        /// <returns>The response from the ArchiveMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchiveMetric">REST API Reference for ArchiveMetric Operation</seealso>
        public virtual ArchiveMetricResponse ArchiveMetric(ArchiveMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ArchiveMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ArchiveMetricResponseUnmarshaller.Instance;

            return Invoke<ArchiveMetricResponse>(request, options);
        }
#else
        internal virtual ArchiveMetricResponse ArchiveMetric(ArchiveMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ArchiveMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ArchiveMetricResponseUnmarshaller.Instance;

            return Invoke<ArchiveMetricResponse>(request, options);
        }
#endif

        /// <summary>
        /// Archives a metric, removing its definition from the app's draft configuration. The
        /// removal takes effect on the next call to PublishDraft. Already-recorded usage events
        /// and usage history are retained; archiving only stops the metric from aggregating further
        /// usage. Any plan quota or usage pack keyed to the metric is removed with it. If the
        /// metric was published, its metric ID and display name are permanently retired and cannot
        /// be reused.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchiveMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ArchiveMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchiveMetric">REST API Reference for ArchiveMetric Operation</seealso>
        public virtual Task<ArchiveMetricResponse> ArchiveMetricAsync(ArchiveMetricRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ArchiveMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ArchiveMetricResponseUnmarshaller.Instance;

            return InvokeAsync<ArchiveMetricResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Archives a plan, removing it from the app's draft configuration so that it can no
        /// longer be subscribed to. The removal takes effect on the next call to PublishDraft.
        /// Existing subscriptions to the plan are unaffected, and the plan's display name is
        /// freed for reuse. The plan's included quotas are removed with it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchivePlan service method.</param>
        /// <returns>The response from the ArchivePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchivePlan">REST API Reference for ArchivePlan Operation</seealso>
        public virtual ArchivePlanResponse ArchivePlan(ArchivePlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ArchivePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ArchivePlanResponseUnmarshaller.Instance;

            return Invoke<ArchivePlanResponse>(request, options);
        }
#else
        internal virtual ArchivePlanResponse ArchivePlan(ArchivePlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ArchivePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ArchivePlanResponseUnmarshaller.Instance;

            return Invoke<ArchivePlanResponse>(request, options);
        }
#endif

        /// <summary>
        /// Archives a plan, removing it from the app's draft configuration so that it can no
        /// longer be subscribed to. The removal takes effect on the next call to PublishDraft.
        /// Existing subscriptions to the plan are unaffected, and the plan's display name is
        /// freed for reuse. The plan's included quotas are removed with it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ArchivePlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ArchivePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ArchivePlan">REST API Reference for ArchivePlan Operation</seealso>
        public virtual Task<ArchivePlanResponse> ArchivePlanAsync(ArchivePlanRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ArchivePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ArchivePlanResponseUnmarshaller.Instance;

            return InvokeAsync<ArchivePlanResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a user's subscription at the end of the current billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelSubscription service method.</param>
        /// <returns>The response from the CancelSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CancelSubscription">REST API Reference for CancelSubscription Operation</seealso>
        public virtual CancelSubscriptionResponse CancelSubscription(CancelSubscriptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelSubscriptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelSubscriptionResponseUnmarshaller.Instance;

            return Invoke<CancelSubscriptionResponse>(request, options);
        }
#else
        internal virtual CancelSubscriptionResponse CancelSubscription(CancelSubscriptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelSubscriptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelSubscriptionResponseUnmarshaller.Instance;

            return Invoke<CancelSubscriptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Cancels a user's subscription at the end of the current billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CancelSubscription">REST API Reference for CancelSubscription Operation</seealso>
        public virtual Task<CancelSubscriptionResponse> CancelSubscriptionAsync(CancelSubscriptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelSubscriptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelSubscriptionResponseUnmarshaller.Instance;

            return InvokeAsync<CancelSubscriptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an app. AWS App Monetization assigns a unique app identifier. This operation
        /// is idempotent: a repeated request with the same clientToken returns the app created
        /// by the original request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateApp service method.</param>
        /// <returns>The response from the CreateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateApp">REST API Reference for CreateApp Operation</seealso>
        public virtual CreateAppResponse CreateApp(CreateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppResponseUnmarshaller.Instance;

            return Invoke<CreateAppResponse>(request, options);
        }
#else
        internal virtual CreateAppResponse CreateApp(CreateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppResponseUnmarshaller.Instance;

            return Invoke<CreateAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an app. AWS App Monetization assigns a unique app identifier. This operation
        /// is idempotent: a repeated request with the same clientToken returns the app created
        /// by the original request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateApp">REST API Reference for CreateApp Operation</seealso>
        public virtual Task<CreateAppResponse> CreateAppAsync(CreateAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a hosted URL that an app owner uses to register payment and tax details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAppPaymentRegistration service method.</param>
        /// <returns>The response from the CreateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateAppPaymentRegistration">REST API Reference for CreateAppPaymentRegistration Operation</seealso>
        public virtual CreateAppPaymentRegistrationResponse CreateAppPaymentRegistration(CreateAppPaymentRegistrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppPaymentRegistrationResponseUnmarshaller.Instance;

            return Invoke<CreateAppPaymentRegistrationResponse>(request, options);
        }
#else
        internal virtual CreateAppPaymentRegistrationResponse CreateAppPaymentRegistration(CreateAppPaymentRegistrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppPaymentRegistrationResponseUnmarshaller.Instance;

            return Invoke<CreateAppPaymentRegistrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a hosted URL that an app owner uses to register payment and tax details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAppPaymentRegistration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateAppPaymentRegistration">REST API Reference for CreateAppPaymentRegistration Operation</seealso>
        public virtual Task<CreateAppPaymentRegistrationResponse> CreateAppPaymentRegistrationAsync(CreateAppPaymentRegistrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAppPaymentRegistrationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAppPaymentRegistrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Opens the AWS App Monetization hosted customer billing portal for a user. This operation
        /// returns the billing portal URL that your application redirects the user's browser
        /// to. No state is persisted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateBillingPortalSession service method.</param>
        /// <returns>The response from the CreateBillingPortalSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateBillingPortalSession">REST API Reference for CreateBillingPortalSession Operation</seealso>
        public virtual CreateBillingPortalSessionResponse CreateBillingPortalSession(CreateBillingPortalSessionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateBillingPortalSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateBillingPortalSessionResponseUnmarshaller.Instance;

            return Invoke<CreateBillingPortalSessionResponse>(request, options);
        }
#else
        internal virtual CreateBillingPortalSessionResponse CreateBillingPortalSession(CreateBillingPortalSessionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateBillingPortalSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateBillingPortalSessionResponseUnmarshaller.Instance;

            return Invoke<CreateBillingPortalSessionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Opens the AWS App Monetization hosted customer billing portal for a user. This operation
        /// returns the billing portal URL that your application redirects the user's browser
        /// to. No state is persisted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateBillingPortalSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateBillingPortalSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateBillingPortalSession">REST API Reference for CreateBillingPortalSession Operation</seealso>
        public virtual Task<CreateBillingPortalSessionResponse> CreateBillingPortalSessionAsync(CreateBillingPortalSessionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateBillingPortalSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateBillingPortalSessionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateBillingPortalSessionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a usage metric definition for an app. A metric beyond the Metrics per app
        /// quota is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateMetric service method.</param>
        /// <returns>The response from the CreateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateMetric">REST API Reference for CreateMetric Operation</seealso>
        public virtual CreateMetricResponse CreateMetric(CreateMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateMetricResponseUnmarshaller.Instance;

            return Invoke<CreateMetricResponse>(request, options);
        }
#else
        internal virtual CreateMetricResponse CreateMetric(CreateMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateMetricResponseUnmarshaller.Instance;

            return Invoke<CreateMetricResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a usage metric definition for an app. A metric beyond the Metrics per app
        /// quota is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateMetric">REST API Reference for CreateMetric Operation</seealso>
        public virtual Task<CreateMetricResponse> CreateMetricAsync(CreateMetricRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateMetricResponseUnmarshaller.Instance;

            return InvokeAsync<CreateMetricResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a checkout session for a one-time purchase of usage packs or add-ons against
        /// the user's current subscription, or against the app when the user has no subscription.
        /// A one-time purchase always requires payment, so the response returns a checkout URL
        /// and a checkout session identifier. To subscribe a user to a plan or change the user's
        /// plan, use CreateSubscriptionCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimeCheckoutSession service method.</param>
        /// <returns>The response from the CreateOneTimeCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimeCheckoutSession">REST API Reference for CreateOneTimeCheckoutSession Operation</seealso>
        public virtual CreateOneTimeCheckoutSessionResponse CreateOneTimeCheckoutSession(CreateOneTimeCheckoutSessionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOneTimeCheckoutSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOneTimeCheckoutSessionResponseUnmarshaller.Instance;

            return Invoke<CreateOneTimeCheckoutSessionResponse>(request, options);
        }
#else
        internal virtual CreateOneTimeCheckoutSessionResponse CreateOneTimeCheckoutSession(CreateOneTimeCheckoutSessionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOneTimeCheckoutSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOneTimeCheckoutSessionResponseUnmarshaller.Instance;

            return Invoke<CreateOneTimeCheckoutSessionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a checkout session for a one-time purchase of usage packs or add-ons against
        /// the user's current subscription, or against the app when the user has no subscription.
        /// A one-time purchase always requires payment, so the response returns a checkout URL
        /// and a checkout session identifier. To subscribe a user to a plan or change the user's
        /// plan, use CreateSubscriptionCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimeCheckoutSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOneTimeCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimeCheckoutSession">REST API Reference for CreateOneTimeCheckoutSession Operation</seealso>
        public virtual Task<CreateOneTimeCheckoutSessionResponse> CreateOneTimeCheckoutSessionAsync(CreateOneTimeCheckoutSessionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOneTimeCheckoutSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOneTimeCheckoutSessionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateOneTimeCheckoutSessionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a one-time price for an app. The one-time price exists on the draft (DRAFT)
        /// offering until published.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimePrice service method.</param>
        /// <returns>The response from the CreateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimePrice">REST API Reference for CreateOneTimePrice Operation</seealso>
        public virtual CreateOneTimePriceResponse CreateOneTimePrice(CreateOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<CreateOneTimePriceResponse>(request, options);
        }
#else
        internal virtual CreateOneTimePriceResponse CreateOneTimePrice(CreateOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<CreateOneTimePriceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a one-time price for an app. The one-time price exists on the draft (DRAFT)
        /// offering until published.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateOneTimePrice">REST API Reference for CreateOneTimePrice Operation</seealso>
        public virtual Task<CreateOneTimePriceResponse> CreateOneTimePriceAsync(CreateOneTimePriceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateOneTimePriceResponseUnmarshaller.Instance;

            return InvokeAsync<CreateOneTimePriceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a pricing plan for an app. The plan's identifier is not supplied in the request;
        /// AWS App Monetization mints a server-generated planId and returns it on the created
        /// plan. The new plan exists on the draft (DRAFT) offering until it is published with
        /// PublishDraft.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePlan service method.</param>
        /// <returns>The response from the CreatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreatePlan">REST API Reference for CreatePlan Operation</seealso>
        public virtual CreatePlanResponse CreatePlan(CreatePlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePlanResponseUnmarshaller.Instance;

            return Invoke<CreatePlanResponse>(request, options);
        }
#else
        internal virtual CreatePlanResponse CreatePlan(CreatePlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePlanResponseUnmarshaller.Instance;

            return Invoke<CreatePlanResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a pricing plan for an app. The plan's identifier is not supplied in the request;
        /// AWS App Monetization mints a server-generated planId and returns it on the created
        /// plan. The new plan exists on the draft (DRAFT) offering until it is published with
        /// PublishDraft.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreatePlan">REST API Reference for CreatePlan Operation</seealso>
        public virtual Task<CreatePlanResponse> CreatePlanAsync(CreatePlanRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePlanResponseUnmarshaller.Instance;

            return InvokeAsync<CreatePlanResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Subscribes a user to a plan or changes the user's current plan. The response returns
        /// exactly one outcome: payment is required (a checkout URL is returned), payment is
        /// not required (an effective date is returned), or, when no plan identifier is provided,
        /// plan selection is required (the hosted pricing page URL is returned). To make a one-time
        /// purchase of usage packs or add-ons, use CreateOneTimeCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSubscriptionCheckoutSession service method.</param>
        /// <returns>The response from the CreateSubscriptionCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateSubscriptionCheckoutSession">REST API Reference for CreateSubscriptionCheckoutSession Operation</seealso>
        public virtual CreateSubscriptionCheckoutSessionResponse CreateSubscriptionCheckoutSession(CreateSubscriptionCheckoutSessionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSubscriptionCheckoutSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSubscriptionCheckoutSessionResponseUnmarshaller.Instance;

            return Invoke<CreateSubscriptionCheckoutSessionResponse>(request, options);
        }
#else
        internal virtual CreateSubscriptionCheckoutSessionResponse CreateSubscriptionCheckoutSession(CreateSubscriptionCheckoutSessionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSubscriptionCheckoutSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSubscriptionCheckoutSessionResponseUnmarshaller.Instance;

            return Invoke<CreateSubscriptionCheckoutSessionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Subscribes a user to a plan or changes the user's current plan. The response returns
        /// exactly one outcome: payment is required (a checkout URL is returned), payment is
        /// not required (an effective date is returned), or, when no plan identifier is provided,
        /// plan selection is required (the hosted pricing page URL is returned). To make a one-time
        /// purchase of usage packs or add-ons, use CreateOneTimeCheckoutSession.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateSubscriptionCheckoutSession service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateSubscriptionCheckoutSession service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceUnavailableException">
        /// The service is temporarily unavailable. Retry the request after the time in retryAfterSeconds.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/CreateSubscriptionCheckoutSession">REST API Reference for CreateSubscriptionCheckoutSession Operation</seealso>
        public virtual Task<CreateSubscriptionCheckoutSessionResponse> CreateSubscriptionCheckoutSessionAsync(CreateSubscriptionCheckoutSessionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateSubscriptionCheckoutSessionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateSubscriptionCheckoutSessionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateSubscriptionCheckoutSessionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an app. If the app's published offering still has plans or metrics, the request
        /// fails with a `ConflictException`. Deleting an app that no longer exists returns a
        /// `ResourceNotFoundException`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteApp service method.</param>
        /// <returns>The response from the DeleteApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteApp">REST API Reference for DeleteApp Operation</seealso>
        public virtual DeleteAppResponse DeleteApp(DeleteAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAppResponseUnmarshaller.Instance;

            return Invoke<DeleteAppResponse>(request, options);
        }
#else
        internal virtual DeleteAppResponse DeleteApp(DeleteAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAppResponseUnmarshaller.Instance;

            return Invoke<DeleteAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an app. If the app's published offering still has plans or metrics, the request
        /// fails with a `ConflictException`. Deleting an app that no longer exists returns a
        /// `ResourceNotFoundException`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteApp">REST API Reference for DeleteApp Operation</seealso>
        public virtual Task<DeleteAppResponse> DeleteAppAsync(DeleteAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAppResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a one-time price from an app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOneTimePrice service method.</param>
        /// <returns>The response from the DeleteOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteOneTimePrice">REST API Reference for DeleteOneTimePrice Operation</seealso>
        public virtual DeleteOneTimePriceResponse DeleteOneTimePrice(DeleteOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<DeleteOneTimePriceResponse>(request, options);
        }
#else
        internal virtual DeleteOneTimePriceResponse DeleteOneTimePrice(DeleteOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<DeleteOneTimePriceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a one-time price from an app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteOneTimePrice">REST API Reference for DeleteOneTimePrice Operation</seealso>
        public virtual Task<DeleteOneTimePriceResponse> DeleteOneTimePriceAsync(DeleteOneTimePriceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteOneTimePriceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteOneTimePriceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes a third-party cost. This operation is idempotent: removing a cost that is
        /// already absent still succeeds. A missing or unauthorized parent app returns a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteThirdPartyCost service method.</param>
        /// <returns>The response from the DeleteThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteThirdPartyCost">REST API Reference for DeleteThirdPartyCost Operation</seealso>
        public virtual DeleteThirdPartyCostResponse DeleteThirdPartyCost(DeleteThirdPartyCostRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteThirdPartyCostResponseUnmarshaller.Instance;

            return Invoke<DeleteThirdPartyCostResponse>(request, options);
        }
#else
        internal virtual DeleteThirdPartyCostResponse DeleteThirdPartyCost(DeleteThirdPartyCostRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteThirdPartyCostResponseUnmarshaller.Instance;

            return Invoke<DeleteThirdPartyCostResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes a third-party cost. This operation is idempotent: removing a cost that is
        /// already absent still succeeds. A missing or unauthorized parent app returns a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteThirdPartyCost service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/DeleteThirdPartyCost">REST API Reference for DeleteThirdPartyCost Operation</seealso>
        public virtual Task<DeleteThirdPartyCostResponse> DeleteThirdPartyCostAsync(DeleteThirdPartyCostRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteThirdPartyCostResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteThirdPartyCostResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApp service method.</param>
        /// <returns>The response from the GetApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetApp">REST API Reference for GetApp Operation</seealso>
        public virtual GetAppResponse GetApp(GetAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppResponseUnmarshaller.Instance;

            return Invoke<GetAppResponse>(request, options);
        }
#else
        internal virtual GetAppResponse GetApp(GetAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppResponseUnmarshaller.Instance;

            return Invoke<GetAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetApp">REST API Reference for GetApp Operation</seealso>
        public virtual Task<GetAppResponse> GetAppAsync(GetAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns infrastructure cost for an app, grouped by service (the default), user, or
        /// time. To use this operation, you must also have permission for ce:GetCostAndUsage
        /// on your primary billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppInfraCostSummary service method.</param>
        /// <returns>The response from the GetAppInfraCostSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppInfraCostSummary">REST API Reference for GetAppInfraCostSummary Operation</seealso>
        public virtual GetAppInfraCostSummaryResponse GetAppInfraCostSummary(GetAppInfraCostSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppInfraCostSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppInfraCostSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppInfraCostSummaryResponse>(request, options);
        }
#else
        internal virtual GetAppInfraCostSummaryResponse GetAppInfraCostSummary(GetAppInfraCostSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppInfraCostSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppInfraCostSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppInfraCostSummaryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns infrastructure cost for an app, grouped by service (the default), user, or
        /// time. To use this operation, you must also have permission for ce:GetCostAndUsage
        /// on your primary billing view.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppInfraCostSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppInfraCostSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppInfraCostSummary">REST API Reference for GetAppInfraCostSummary Operation</seealso>
        public virtual Task<GetAppInfraCostSummaryResponse> GetAppInfraCostSummaryAsync(GetAppInfraCostSummaryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppInfraCostSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppInfraCostSummaryResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppInfraCostSummaryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the current payment registration status and seller profile for an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppPaymentRegistration service method.</param>
        /// <returns>The response from the GetAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppPaymentRegistration">REST API Reference for GetAppPaymentRegistration Operation</seealso>
        public virtual GetAppPaymentRegistrationResponse GetAppPaymentRegistration(GetAppPaymentRegistrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppPaymentRegistrationResponseUnmarshaller.Instance;

            return Invoke<GetAppPaymentRegistrationResponse>(request, options);
        }
#else
        internal virtual GetAppPaymentRegistrationResponse GetAppPaymentRegistration(GetAppPaymentRegistrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppPaymentRegistrationResponseUnmarshaller.Instance;

            return Invoke<GetAppPaymentRegistrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the current payment registration status and seller profile for an app.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppPaymentRegistration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppPaymentRegistration">REST API Reference for GetAppPaymentRegistration Operation</seealso>
        public virtual Task<GetAppPaymentRegistrationResponse> GetAppPaymentRegistrationAsync(GetAppPaymentRegistrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppPaymentRegistrationResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppPaymentRegistrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns billed revenue for an app for a billing period, grouped by plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppRevenueSummary service method.</param>
        /// <returns>The response from the GetAppRevenueSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppRevenueSummary">REST API Reference for GetAppRevenueSummary Operation</seealso>
        public virtual GetAppRevenueSummaryResponse GetAppRevenueSummary(GetAppRevenueSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRevenueSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppRevenueSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppRevenueSummaryResponse>(request, options);
        }
#else
        internal virtual GetAppRevenueSummaryResponse GetAppRevenueSummary(GetAppRevenueSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRevenueSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppRevenueSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppRevenueSummaryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns billed revenue for an app for a billing period, grouped by plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppRevenueSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppRevenueSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppRevenueSummary">REST API Reference for GetAppRevenueSummary Operation</seealso>
        public virtual Task<GetAppRevenueSummaryResponse> GetAppRevenueSummaryAsync(GetAppRevenueSummaryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppRevenueSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppRevenueSummaryResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppRevenueSummaryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns subscription counts for an app, grouped by status (the default) or by plan.
        /// The summary contains no subscriber personally identifiable information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppSubscriptionSummary service method.</param>
        /// <returns>The response from the GetAppSubscriptionSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppSubscriptionSummary">REST API Reference for GetAppSubscriptionSummary Operation</seealso>
        public virtual GetAppSubscriptionSummaryResponse GetAppSubscriptionSummary(GetAppSubscriptionSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppSubscriptionSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppSubscriptionSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppSubscriptionSummaryResponse>(request, options);
        }
#else
        internal virtual GetAppSubscriptionSummaryResponse GetAppSubscriptionSummary(GetAppSubscriptionSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppSubscriptionSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppSubscriptionSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppSubscriptionSummaryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns subscription counts for an app, grouped by status (the default) or by plan.
        /// The summary contains no subscriber personally identifiable information.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppSubscriptionSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppSubscriptionSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppSubscriptionSummary">REST API Reference for GetAppSubscriptionSummary Operation</seealso>
        public virtual Task<GetAppSubscriptionSummaryResponse> GetAppSubscriptionSummaryAsync(GetAppSubscriptionSummaryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppSubscriptionSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppSubscriptionSummaryResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppSubscriptionSummaryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns usage for an app, grouped by metric (the default), user, or time.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppUsageSummary service method.</param>
        /// <returns>The response from the GetAppUsageSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppUsageSummary">REST API Reference for GetAppUsageSummary Operation</seealso>
        public virtual GetAppUsageSummaryResponse GetAppUsageSummary(GetAppUsageSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppUsageSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppUsageSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppUsageSummaryResponse>(request, options);
        }
#else
        internal virtual GetAppUsageSummaryResponse GetAppUsageSummary(GetAppUsageSummaryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppUsageSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppUsageSummaryResponseUnmarshaller.Instance;

            return Invoke<GetAppUsageSummaryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns usage for an app, grouped by metric (the default), user, or time.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAppUsageSummary service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAppUsageSummary service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetAppUsageSummary">REST API Reference for GetAppUsageSummary Operation</seealso>
        public virtual Task<GetAppUsageSummaryResponse> GetAppUsageSummaryAsync(GetAppUsageSummaryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAppUsageSummaryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAppUsageSummaryResponseUnmarshaller.Instance;

            return InvokeAsync<GetAppUsageSummaryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an entitlement decision for a user action, indicating whether the action is
        /// allowed and why. It takes the pending event's quantity and properties so the check
        /// sizes the decision per metric the way PutEvent counts the event: it applies each metric's
        /// filter to the properties, counts 1 for a COUNT metric, and reads the summed or maxed
        /// field value for a SUM or MAX metric. The decision is DENY when usage already reached
        /// the limit, or when folding this event in would push it past (a SUM or COUNT metric
        /// adds the increment to current usage, a MAX metric takes the larger of the two). Send
        /// the same eventType, quantity and properties you will send on the event: the check
        /// applies the rules PutEvent applies to that event. A SUM or MAX metric that reads a
        /// property rejects the check with a ValidationException when the property is missing
        /// or not a plain decimal, including when properties are omitted or sent as {}; a metric
        /// filter matches only properties that are present, so a filtered metric is skipped for
        /// an event with no properties, as PutEvent skips it. It is idempotent, and it may create
        /// the user's default-plan subscription on first use.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEntitlementDecision service method.</param>
        /// <returns>The response from the GetEntitlementDecision service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetEntitlementDecision">REST API Reference for GetEntitlementDecision Operation</seealso>
        public virtual GetEntitlementDecisionResponse GetEntitlementDecision(GetEntitlementDecisionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEntitlementDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEntitlementDecisionResponseUnmarshaller.Instance;

            return Invoke<GetEntitlementDecisionResponse>(request, options);
        }
#else
        internal virtual GetEntitlementDecisionResponse GetEntitlementDecision(GetEntitlementDecisionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEntitlementDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEntitlementDecisionResponseUnmarshaller.Instance;

            return Invoke<GetEntitlementDecisionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an entitlement decision for a user action, indicating whether the action is
        /// allowed and why. It takes the pending event's quantity and properties so the check
        /// sizes the decision per metric the way PutEvent counts the event: it applies each metric's
        /// filter to the properties, counts 1 for a COUNT metric, and reads the summed or maxed
        /// field value for a SUM or MAX metric. The decision is DENY when usage already reached
        /// the limit, or when folding this event in would push it past (a SUM or COUNT metric
        /// adds the increment to current usage, a MAX metric takes the larger of the two). Send
        /// the same eventType, quantity and properties you will send on the event: the check
        /// applies the rules PutEvent applies to that event. A SUM or MAX metric that reads a
        /// property rejects the check with a ValidationException when the property is missing
        /// or not a plain decimal, including when properties are omitted or sent as {}; a metric
        /// filter matches only properties that are present, so a filtered metric is skipped for
        /// an event with no properties, as PutEvent skips it. It is idempotent, and it may create
        /// the user's default-plan subscription on first use.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEntitlementDecision service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEntitlementDecision service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetEntitlementDecision">REST API Reference for GetEntitlementDecision Operation</seealso>
        public virtual Task<GetEntitlementDecisionResponse> GetEntitlementDecisionAsync(GetEntitlementDecisionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEntitlementDecisionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEntitlementDecisionResponseUnmarshaller.Instance;

            return InvokeAsync<GetEntitlementDecisionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetric service method.</param>
        /// <returns>The response from the GetMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetric">REST API Reference for GetMetric Operation</seealso>
        public virtual GetMetricResponse GetMetric(GetMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricResponseUnmarshaller.Instance;

            return Invoke<GetMetricResponse>(request, options);
        }
#else
        internal virtual GetMetricResponse GetMetric(GetMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricResponseUnmarshaller.Instance;

            return Invoke<GetMetricResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of a metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetric">REST API Reference for GetMetric Operation</seealso>
        public virtual Task<GetMetricResponse> GetMetricAsync(GetMetricRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricResponseUnmarshaller.Instance;

            return InvokeAsync<GetMetricResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a user's raw per-metric usage over a caller-supplied window. Usage is aggregated
        /// by event time with each metric's aggregation function: summed or counted, or the largest
        /// value for a MAX metric, in the environment the scope selects (the live app or its
        /// sandbox). It returns usage only: it does not resolve the user's plan, apply quota,
        /// or attribute usage to a plan. Combine it with GetSubscriptionHistory to compute charges
        /// for each plan the user was on, or compare it against a plan's allowance to make an
        /// entitlement decision. Usage is read at hour resolution: startedAt is floored to its
        /// hour and endedAt is rounded up to the next hour boundary, so the window read can be
        /// wider than the requested one. Paginated over the app's metric set: one page of per-metric
        /// usage per call, continued with nextToken. The window is fixed across a pagination
        /// sequence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricUsage service method.</param>
        /// <returns>The response from the GetMetricUsage service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetricUsage">REST API Reference for GetMetricUsage Operation</seealso>
        public virtual GetMetricUsageResponse GetMetricUsage(GetMetricUsageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricUsageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricUsageResponseUnmarshaller.Instance;

            return Invoke<GetMetricUsageResponse>(request, options);
        }
#else
        internal virtual GetMetricUsageResponse GetMetricUsage(GetMetricUsageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricUsageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricUsageResponseUnmarshaller.Instance;

            return Invoke<GetMetricUsageResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a user's raw per-metric usage over a caller-supplied window. Usage is aggregated
        /// by event time with each metric's aggregation function: summed or counted, or the largest
        /// value for a MAX metric, in the environment the scope selects (the live app or its
        /// sandbox). It returns usage only: it does not resolve the user's plan, apply quota,
        /// or attribute usage to a plan. Combine it with GetSubscriptionHistory to compute charges
        /// for each plan the user was on, or compare it against a plan's allowance to make an
        /// entitlement decision. Usage is read at hour resolution: startedAt is floored to its
        /// hour and endedAt is rounded up to the next hour boundary, so the window read can be
        /// wider than the requested one. Paginated over the app's metric set: one page of per-metric
        /// usage per call, continued with nextToken. The window is fixed across a pagination
        /// sequence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMetricUsage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMetricUsage service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetMetricUsage">REST API Reference for GetMetricUsage Operation</seealso>
        public virtual Task<GetMetricUsageResponse> GetMetricUsageAsync(GetMetricUsageRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMetricUsageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMetricUsageResponseUnmarshaller.Instance;

            return InvokeAsync<GetMetricUsageResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOneTimePrice service method.</param>
        /// <returns>The response from the GetOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetOneTimePrice">REST API Reference for GetOneTimePrice Operation</seealso>
        public virtual GetOneTimePriceResponse GetOneTimePrice(GetOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<GetOneTimePriceResponse>(request, options);
        }
#else
        internal virtual GetOneTimePriceResponse GetOneTimePrice(GetOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<GetOneTimePriceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of a one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetOneTimePrice">REST API Reference for GetOneTimePrice Operation</seealso>
        public virtual Task<GetOneTimePriceResponse> GetOneTimePriceAsync(GetOneTimePriceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetOneTimePriceResponseUnmarshaller.Instance;

            return InvokeAsync<GetOneTimePriceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlan service method.</param>
        /// <returns>The response from the GetPlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlan">REST API Reference for GetPlan Operation</seealso>
        public virtual GetPlanResponse GetPlan(GetPlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPlanResponseUnmarshaller.Instance;

            return Invoke<GetPlanResponse>(request, options);
        }
#else
        internal virtual GetPlanResponse GetPlan(GetPlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPlanResponseUnmarshaller.Instance;

            return Invoke<GetPlanResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of a plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlan">REST API Reference for GetPlan Operation</seealso>
        public virtual Task<GetPlanResponse> GetPlanAsync(GetPlanRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPlanResponseUnmarshaller.Instance;

            return InvokeAsync<GetPlanResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a recommended pricing model and plan set for an app, calculated from the billable
        /// actions, costs, customer types, alternatives and preferences in the request. Built
        /// to be called by an agent working with the developer: most inputs are estimates the
        /// agent gathers from the app's code and from the developer (who the users are, what
        /// an action saves them, what it costs to serve), and each optional member's documentation
        /// says what its absence means, so send only the inputs you have a basis for. Stateless:
        /// nothing is stored, no app is required, and repeating a request returns the same recommendation
        /// unless the service has been updated in between. Every response carries the rendered
        /// texts summary and details. Smallest call (MEDIUM confidence): {"segment":"CONSUMER","appType":"DAILY_WORKFLOW","actions":[{"unitCost":0.02,"typicalMonthlyUsage":30,"valuePerUse":0.40}]}.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlanRecommendation service method.</param>
        /// <returns>The response from the GetPlanRecommendation service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlanRecommendation">REST API Reference for GetPlanRecommendation Operation</seealso>
        public virtual GetPlanRecommendationResponse GetPlanRecommendation(GetPlanRecommendationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPlanRecommendationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPlanRecommendationResponseUnmarshaller.Instance;

            return Invoke<GetPlanRecommendationResponse>(request, options);
        }
#else
        internal virtual GetPlanRecommendationResponse GetPlanRecommendation(GetPlanRecommendationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPlanRecommendationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPlanRecommendationResponseUnmarshaller.Instance;

            return Invoke<GetPlanRecommendationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a recommended pricing model and plan set for an app, calculated from the billable
        /// actions, costs, customer types, alternatives and preferences in the request. Built
        /// to be called by an agent working with the developer: most inputs are estimates the
        /// agent gathers from the app's code and from the developer (who the users are, what
        /// an action saves them, what it costs to serve), and each optional member's documentation
        /// says what its absence means, so send only the inputs you have a basis for. Stateless:
        /// nothing is stored, no app is required, and repeating a request returns the same recommendation
        /// unless the service has been updated in between. Every response carries the rendered
        /// texts summary and details. Smallest call (MEDIUM confidence): {"segment":"CONSUMER","appType":"DAILY_WORKFLOW","actions":[{"unitCost":0.02,"typicalMonthlyUsage":30,"valuePerUse":0.40}]}.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPlanRecommendation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPlanRecommendation service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetPlanRecommendation">REST API Reference for GetPlanRecommendation Operation</seealso>
        public virtual Task<GetPlanRecommendationResponse> GetPlanRecommendationAsync(GetPlanRecommendationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPlanRecommendationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPlanRecommendationResponseUnmarshaller.Instance;

            return InvokeAsync<GetPlanRecommendationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a user's current subscription and any pending change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscription service method.</param>
        /// <returns>The response from the GetSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscription">REST API Reference for GetSubscription Operation</seealso>
        public virtual GetSubscriptionResponse GetSubscription(GetSubscriptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSubscriptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSubscriptionResponseUnmarshaller.Instance;

            return Invoke<GetSubscriptionResponse>(request, options);
        }
#else
        internal virtual GetSubscriptionResponse GetSubscription(GetSubscriptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSubscriptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSubscriptionResponseUnmarshaller.Instance;

            return Invoke<GetSubscriptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a user's current subscription and any pending change.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscription service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSubscription service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscription">REST API Reference for GetSubscription Operation</seealso>
        public virtual Task<GetSubscriptionResponse> GetSubscriptionAsync(GetSubscriptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSubscriptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSubscriptionResponseUnmarshaller.Instance;

            return InvokeAsync<GetSubscriptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the historical subscription records for a user. We recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscriptionHistory service method.</param>
        /// <returns>The response from the GetSubscriptionHistory service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscriptionHistory">REST API Reference for GetSubscriptionHistory Operation</seealso>
        public virtual GetSubscriptionHistoryResponse GetSubscriptionHistory(GetSubscriptionHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSubscriptionHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSubscriptionHistoryResponseUnmarshaller.Instance;

            return Invoke<GetSubscriptionHistoryResponse>(request, options);
        }
#else
        internal virtual GetSubscriptionHistoryResponse GetSubscriptionHistory(GetSubscriptionHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSubscriptionHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSubscriptionHistoryResponseUnmarshaller.Instance;

            return Invoke<GetSubscriptionHistoryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the historical subscription records for a user. We recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSubscriptionHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSubscriptionHistory service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetSubscriptionHistory">REST API Reference for GetSubscriptionHistory Operation</seealso>
        public virtual Task<GetSubscriptionHistoryResponse> GetSubscriptionHistoryAsync(GetSubscriptionHistoryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSubscriptionHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSubscriptionHistoryResponseUnmarshaller.Instance;

            return InvokeAsync<GetSubscriptionHistoryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a single third-party cost by its identifier. An unknown cost identifier returns
        /// a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetThirdPartyCost service method.</param>
        /// <returns>The response from the GetThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetThirdPartyCost">REST API Reference for GetThirdPartyCost Operation</seealso>
        public virtual GetThirdPartyCostResponse GetThirdPartyCost(GetThirdPartyCostRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetThirdPartyCostResponseUnmarshaller.Instance;

            return Invoke<GetThirdPartyCostResponse>(request, options);
        }
#else
        internal virtual GetThirdPartyCostResponse GetThirdPartyCost(GetThirdPartyCostRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetThirdPartyCostResponseUnmarshaller.Instance;

            return Invoke<GetThirdPartyCostResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a single third-party cost by its identifier. An unknown cost identifier returns
        /// a ResourceNotFoundException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetThirdPartyCost service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/GetThirdPartyCost">REST API Reference for GetThirdPartyCost Operation</seealso>
        public virtual Task<GetThirdPartyCostResponse> GetThirdPartyCostAsync(GetThirdPartyCostRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetThirdPartyCostResponseUnmarshaller.Instance;

            return InvokeAsync<GetThirdPartyCostResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the apps owned by the caller. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApps service method.</param>
        /// <returns>The response from the ListApps service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListApps">REST API Reference for ListApps Operation</seealso>
        public virtual ListAppsResponse ListApps(ListAppsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppsResponseUnmarshaller.Instance;

            return Invoke<ListAppsResponse>(request, options);
        }
#else
        internal virtual ListAppsResponse ListApps(ListAppsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppsResponseUnmarshaller.Instance;

            return Invoke<ListAppsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the apps owned by the caller. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListApps service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListApps service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListApps">REST API Reference for ListApps Operation</seealso>
        public virtual Task<ListAppsResponse> ListAppsAsync(ListAppsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAppsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAppsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAppsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the metrics for an app. Returns a paginated list; we recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListMetrics service method.</param>
        /// <returns>The response from the ListMetrics service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListMetrics">REST API Reference for ListMetrics Operation</seealso>
        public virtual ListMetricsResponse ListMetrics(ListMetricsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListMetricsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListMetricsResponseUnmarshaller.Instance;

            return Invoke<ListMetricsResponse>(request, options);
        }
#else
        internal virtual ListMetricsResponse ListMetrics(ListMetricsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListMetricsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListMetricsResponseUnmarshaller.Instance;

            return Invoke<ListMetricsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the metrics for an app. Returns a paginated list; we recommend using pagination
        /// to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListMetrics service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListMetrics service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListMetrics">REST API Reference for ListMetrics Operation</seealso>
        public virtual Task<ListMetricsResponse> ListMetricsAsync(ListMetricsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListMetricsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListMetricsResponseUnmarshaller.Instance;

            return InvokeAsync<ListMetricsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the one-time prices for an app. Returns a paginated list; use the nextToken
        /// value to retrieve additional pages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOneTimePrices service method.</param>
        /// <returns>The response from the ListOneTimePrices service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListOneTimePrices">REST API Reference for ListOneTimePrices Operation</seealso>
        public virtual ListOneTimePricesResponse ListOneTimePrices(ListOneTimePricesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOneTimePricesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOneTimePricesResponseUnmarshaller.Instance;

            return Invoke<ListOneTimePricesResponse>(request, options);
        }
#else
        internal virtual ListOneTimePricesResponse ListOneTimePrices(ListOneTimePricesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOneTimePricesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOneTimePricesResponseUnmarshaller.Instance;

            return Invoke<ListOneTimePricesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the one-time prices for an app. Returns a paginated list; use the nextToken
        /// value to retrieve additional pages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOneTimePrices service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOneTimePrices service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListOneTimePrices">REST API Reference for ListOneTimePrices Operation</seealso>
        public virtual Task<ListOneTimePricesResponse> ListOneTimePricesAsync(ListOneTimePricesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOneTimePricesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOneTimePricesResponseUnmarshaller.Instance;

            return InvokeAsync<ListOneTimePricesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the plans for an app. We recommend using pagination to ensure that the operation
        /// returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPlans service method.</param>
        /// <returns>The response from the ListPlans service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListPlans">REST API Reference for ListPlans Operation</seealso>
        public virtual ListPlansResponse ListPlans(ListPlansRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPlansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPlansResponseUnmarshaller.Instance;

            return Invoke<ListPlansResponse>(request, options);
        }
#else
        internal virtual ListPlansResponse ListPlans(ListPlansRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPlansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPlansResponseUnmarshaller.Instance;

            return Invoke<ListPlansResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the plans for an app. We recommend using pagination to ensure that the operation
        /// returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPlans service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPlans service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListPlans">REST API Reference for ListPlans Operation</seealso>
        public virtual Task<ListPlansResponse> ListPlansAsync(ListPlansRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPlansRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPlansResponseUnmarshaller.Instance;

            return InvokeAsync<ListPlansResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the subscriptions for an app. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSubscriptions service method.</param>
        /// <returns>The response from the ListSubscriptions service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListSubscriptions">REST API Reference for ListSubscriptions Operation</seealso>
        public virtual ListSubscriptionsResponse ListSubscriptions(ListSubscriptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSubscriptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSubscriptionsResponseUnmarshaller.Instance;

            return Invoke<ListSubscriptionsResponse>(request, options);
        }
#else
        internal virtual ListSubscriptionsResponse ListSubscriptions(ListSubscriptionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSubscriptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSubscriptionsResponseUnmarshaller.Instance;

            return Invoke<ListSubscriptionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the subscriptions for an app. We recommend using pagination to ensure that
        /// the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSubscriptions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSubscriptions service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListSubscriptions">REST API Reference for ListSubscriptions Operation</seealso>
        public virtual Task<ListSubscriptionsResponse> ListSubscriptionsAsync(ListSubscriptionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSubscriptionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSubscriptionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListSubscriptionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Lists the tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the third-party costs for an app. To calculate a total, sum the amount of
        /// the returned items; the costs are not prorated. Returns a paginated list; we recommend
        /// using pagination to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListThirdPartyCosts service method.</param>
        /// <returns>The response from the ListThirdPartyCosts service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListThirdPartyCosts">REST API Reference for ListThirdPartyCosts Operation</seealso>
        public virtual ListThirdPartyCostsResponse ListThirdPartyCosts(ListThirdPartyCostsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListThirdPartyCostsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListThirdPartyCostsResponseUnmarshaller.Instance;

            return Invoke<ListThirdPartyCostsResponse>(request, options);
        }
#else
        internal virtual ListThirdPartyCostsResponse ListThirdPartyCosts(ListThirdPartyCostsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListThirdPartyCostsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListThirdPartyCostsResponseUnmarshaller.Instance;

            return Invoke<ListThirdPartyCostsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the third-party costs for an app. To calculate a total, sum the amount of
        /// the returned items; the costs are not prorated. Returns a paginated list; we recommend
        /// using pagination to ensure that the operation returns quickly and successfully.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListThirdPartyCosts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListThirdPartyCosts service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/ListThirdPartyCosts">REST API Reference for ListThirdPartyCosts Operation</seealso>
        public virtual Task<ListThirdPartyCostsResponse> ListThirdPartyCostsAsync(ListThirdPartyCostsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListThirdPartyCostsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListThirdPartyCostsResponseUnmarshaller.Instance;

            return InvokeAsync<ListThirdPartyCostsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Publishes the app's current draft configuration to live in a single atomic operation.
        /// The published configuration includes all plans, metrics, capabilities, usage packs,
        /// add-ons, and free trials. A draft with more plans than the Published plans per app
        /// quota allows is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishDraft service method.</param>
        /// <returns>The response from the PublishDraft service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PublishDraft">REST API Reference for PublishDraft Operation</seealso>
        public virtual PublishDraftResponse PublishDraft(PublishDraftRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PublishDraftRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PublishDraftResponseUnmarshaller.Instance;

            return Invoke<PublishDraftResponse>(request, options);
        }
#else
        internal virtual PublishDraftResponse PublishDraft(PublishDraftRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PublishDraftRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PublishDraftResponseUnmarshaller.Instance;

            return Invoke<PublishDraftResponse>(request, options);
        }
#endif

        /// <summary>
        /// Publishes the app's current draft configuration to live in a single atomic operation.
        /// The published configuration includes all plans, metrics, capabilities, usage packs,
        /// add-ons, and free trials. A draft with more plans than the Published plans per app
        /// quota allows is refused with ServiceQuotaExceededException.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishDraft service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PublishDraft service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PublishDraft">REST API Reference for PublishDraft Operation</seealso>
        public virtual Task<PublishDraftResponse> PublishDraftAsync(PublishDraftRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PublishDraftRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PublishDraftResponseUnmarshaller.Instance;

            return InvokeAsync<PublishDraftResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Records an AWS service usage event for cost attribution. The event is accepted and
        /// processed asynchronously.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAwsServiceEvent service method.</param>
        /// <returns>The response from the PutAwsServiceEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutAwsServiceEvent">REST API Reference for PutAwsServiceEvent Operation</seealso>
        public virtual PutAwsServiceEventResponse PutAwsServiceEvent(PutAwsServiceEventRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAwsServiceEventRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAwsServiceEventResponseUnmarshaller.Instance;

            return Invoke<PutAwsServiceEventResponse>(request, options);
        }
#else
        internal virtual PutAwsServiceEventResponse PutAwsServiceEvent(PutAwsServiceEventRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAwsServiceEventRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAwsServiceEventResponseUnmarshaller.Instance;

            return Invoke<PutAwsServiceEventResponse>(request, options);
        }
#endif

        /// <summary>
        /// Records an AWS service usage event for cost attribution. The event is accepted and
        /// processed asynchronously.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAwsServiceEvent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAwsServiceEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutAwsServiceEvent">REST API Reference for PutAwsServiceEvent Operation</seealso>
        public virtual Task<PutAwsServiceEventResponse> PutAwsServiceEventAsync(PutAwsServiceEventRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAwsServiceEventRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAwsServiceEventResponseUnmarshaller.Instance;

            return InvokeAsync<PutAwsServiceEventResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds charges that you compute to the end user's next subscription invoice. The charges
        /// go to the billing period of the user's current subscription that contains the current
        /// time. You don't specify a period. Each charge has a `chargeId` that you choose. If
        /// you submit a `chargeId` again in the same billing period, the existing charge is replaced
        /// instead of added again. A `chargeId` belongs to the first billing period that accepts
        /// it, so use a value that is unique for this user across all billing periods, such as
        /// a UUID or your own invoice line ID. The request succeeds or fails as a whole: either
        /// every charge is accepted or none is. A successful response means that every charge
        /// was accepted. If you submit a `chargeId` after its billing period has ended, the request
        /// fails with a `ConflictException`. The charge is already recorded. Don't submit it
        /// again under a new `chargeId`, because that bills it twice. A billing period holds
        /// at most 100 `chargeId` values for each user. If a request would exceed 100, it fails
        /// with a `ServiceQuotaExceededException`. Submitting a `chargeId` that is already in
        /// the period doesn't count toward the limit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutCustomCharges service method.</param>
        /// <returns>The response from the PutCustomCharges service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutCustomCharges">REST API Reference for PutCustomCharges Operation</seealso>
        public virtual PutCustomChargesResponse PutCustomCharges(PutCustomChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutCustomChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutCustomChargesResponseUnmarshaller.Instance;

            return Invoke<PutCustomChargesResponse>(request, options);
        }
#else
        internal virtual PutCustomChargesResponse PutCustomCharges(PutCustomChargesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutCustomChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutCustomChargesResponseUnmarshaller.Instance;

            return Invoke<PutCustomChargesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds charges that you compute to the end user's next subscription invoice. The charges
        /// go to the billing period of the user's current subscription that contains the current
        /// time. You don't specify a period. Each charge has a `chargeId` that you choose. If
        /// you submit a `chargeId` again in the same billing period, the existing charge is replaced
        /// instead of added again. A `chargeId` belongs to the first billing period that accepts
        /// it, so use a value that is unique for this user across all billing periods, such as
        /// a UUID or your own invoice line ID. The request succeeds or fails as a whole: either
        /// every charge is accepted or none is. A successful response means that every charge
        /// was accepted. If you submit a `chargeId` after its billing period has ended, the request
        /// fails with a `ConflictException`. The charge is already recorded. Don't submit it
        /// again under a new `chargeId`, because that bills it twice. A billing period holds
        /// at most 100 `chargeId` values for each user. If a request would exceed 100, it fails
        /// with a `ServiceQuotaExceededException`. Submitting a `chargeId` that is already in
        /// the period doesn't count toward the limit.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutCustomCharges service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutCustomCharges service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutCustomCharges">REST API Reference for PutCustomCharges Operation</seealso>
        public virtual Task<PutCustomChargesResponse> PutCustomChargesAsync(PutCustomChargesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutCustomChargesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutCustomChargesResponseUnmarshaller.Instance;

            return InvokeAsync<PutCustomChargesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Records a usage event for a user of an app. Usage events are the raw input that metrics
        /// aggregate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvent service method.</param>
        /// <returns>The response from the PutEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutEvent">REST API Reference for PutEvent Operation</seealso>
        public virtual PutEventResponse PutEvent(PutEventRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEventRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEventResponseUnmarshaller.Instance;

            return Invoke<PutEventResponse>(request, options);
        }
#else
        internal virtual PutEventResponse PutEvent(PutEventRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEventRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEventResponseUnmarshaller.Instance;

            return Invoke<PutEventResponse>(request, options);
        }
#endif

        /// <summary>
        /// Records a usage event for a user of an app. Usage events are the raw input that metrics
        /// aggregate.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutEvent service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutEvent">REST API Reference for PutEvent Operation</seealso>
        public virtual Task<PutEventResponse> PutEventAsync(PutEventRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEventRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEventResponseUnmarshaller.Instance;

            return InvokeAsync<PutEventResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or updates a seller-declared third-party (non-AWS) monthly cost for an app. Omit
        /// the cost identifier to create a new cost, or supply an existing cost identifier to
        /// update it in place. The amount is a flat monthly value, and currency defaults to USD
        /// when omitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutThirdPartyCost service method.</param>
        /// <returns>The response from the PutThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutThirdPartyCost">REST API Reference for PutThirdPartyCost Operation</seealso>
        public virtual PutThirdPartyCostResponse PutThirdPartyCost(PutThirdPartyCostRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutThirdPartyCostResponseUnmarshaller.Instance;

            return Invoke<PutThirdPartyCostResponse>(request, options);
        }
#else
        internal virtual PutThirdPartyCostResponse PutThirdPartyCost(PutThirdPartyCostRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutThirdPartyCostResponseUnmarshaller.Instance;

            return Invoke<PutThirdPartyCostResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds or updates a seller-declared third-party (non-AWS) monthly cost for an app. Omit
        /// the cost identifier to create a new cost, or supply an existing cost identifier to
        /// update it in place. The amount is a flat monthly value, and currency defaults to USD
        /// when omitted.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutThirdPartyCost service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutThirdPartyCost service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/PutThirdPartyCost">REST API Reference for PutThirdPartyCost Operation</seealso>
        public virtual Task<PutThirdPartyCostResponse> PutThirdPartyCostAsync(PutThirdPartyCostRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutThirdPartyCostRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutThirdPartyCostResponseUnmarshaller.Instance;

            return InvokeAsync<PutThirdPartyCostResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds or overwrites tags on an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes tags from an app, pricing plan, billing metric or one-time price.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateApp service method.</param>
        /// <returns>The response from the UpdateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateApp">REST API Reference for UpdateApp Operation</seealso>
        public virtual UpdateAppResponse UpdateApp(UpdateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppResponseUnmarshaller.Instance;

            return Invoke<UpdateAppResponse>(request, options);
        }
#else
        internal virtual UpdateAppResponse UpdateApp(UpdateAppRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppResponseUnmarshaller.Instance;

            return Invoke<UpdateAppResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing app. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateApp service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateApp service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateApp">REST API Reference for UpdateApp Operation</seealso>
        public virtual Task<UpdateAppResponse> UpdateAppAsync(UpdateAppRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAppResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the payment and tax details on an app's payment registration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAppPaymentRegistration service method.</param>
        /// <returns>The response from the UpdateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateAppPaymentRegistration">REST API Reference for UpdateAppPaymentRegistration Operation</seealso>
        public virtual UpdateAppPaymentRegistrationResponse UpdateAppPaymentRegistration(UpdateAppPaymentRegistrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppPaymentRegistrationResponseUnmarshaller.Instance;

            return Invoke<UpdateAppPaymentRegistrationResponse>(request, options);
        }
#else
        internal virtual UpdateAppPaymentRegistrationResponse UpdateAppPaymentRegistration(UpdateAppPaymentRegistrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppPaymentRegistrationResponseUnmarshaller.Instance;

            return Invoke<UpdateAppPaymentRegistrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the payment and tax details on an app's payment registration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAppPaymentRegistration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAppPaymentRegistration service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateAppPaymentRegistration">REST API Reference for UpdateAppPaymentRegistration Operation</seealso>
        public virtual Task<UpdateAppPaymentRegistrationResponse> UpdateAppPaymentRegistrationAsync(UpdateAppPaymentRegistrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAppPaymentRegistrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAppPaymentRegistrationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAppPaymentRegistrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing metric. Only a draft metric, one that has never been published,
        /// can be modified. After a metric is published, every field is frozen and any update
        /// is rejected with a ConflictException. To change a published metric, archive it and
        /// create a new metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateMetric service method.</param>
        /// <returns>The response from the UpdateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateMetric">REST API Reference for UpdateMetric Operation</seealso>
        public virtual UpdateMetricResponse UpdateMetric(UpdateMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateMetricResponseUnmarshaller.Instance;

            return Invoke<UpdateMetricResponse>(request, options);
        }
#else
        internal virtual UpdateMetricResponse UpdateMetric(UpdateMetricRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateMetricResponseUnmarshaller.Instance;

            return Invoke<UpdateMetricResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing metric. Only a draft metric, one that has never been published,
        /// can be modified. After a metric is published, every field is frozen and any update
        /// is rejected with a ConflictException. To change a published metric, archive it and
        /// create a new metric.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateMetric service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateMetric service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateMetric">REST API Reference for UpdateMetric Operation</seealso>
        public virtual Task<UpdateMetricResponse> UpdateMetricAsync(UpdateMetricRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateMetricRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateMetricResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateMetricResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the definition of a one-time price. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOneTimePrice service method.</param>
        /// <returns>The response from the UpdateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateOneTimePrice">REST API Reference for UpdateOneTimePrice Operation</seealso>
        public virtual UpdateOneTimePriceResponse UpdateOneTimePrice(UpdateOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<UpdateOneTimePriceResponse>(request, options);
        }
#else
        internal virtual UpdateOneTimePriceResponse UpdateOneTimePrice(UpdateOneTimePriceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateOneTimePriceResponseUnmarshaller.Instance;

            return Invoke<UpdateOneTimePriceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the definition of a one-time price. This operation is idempotent.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOneTimePrice service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateOneTimePrice service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.IdempotencyConflictException">
        /// The clientToken was reused with a request that differs from the original request.
        /// Retry the operation with a new clientToken.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdateOneTimePrice">REST API Reference for UpdateOneTimePrice Operation</seealso>
        public virtual Task<UpdateOneTimePriceResponse> UpdateOneTimePriceAsync(UpdateOneTimePriceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateOneTimePriceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateOneTimePriceResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateOneTimePriceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing plan. Only a draft plan, one that has never been published, can
        /// be modified. After a plan is published, all of its fields are frozen and any update
        /// is rejected with a ConflictException. To change the terms of a published plan, archive
        /// it and create a new plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePlan service method.</param>
        /// <returns>The response from the UpdatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdatePlan">REST API Reference for UpdatePlan Operation</seealso>
        public virtual UpdatePlanResponse UpdatePlan(UpdatePlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePlanResponseUnmarshaller.Instance;

            return Invoke<UpdatePlanResponse>(request, options);
        }
#else
        internal virtual UpdatePlanResponse UpdatePlan(UpdatePlanRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePlanResponseUnmarshaller.Instance;

            return Invoke<UpdatePlanResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing plan. Only a draft plan, one that has never been published, can
        /// be modified. After a plan is published, all of its fields are frozen and any update
        /// is rejected with a ConflictException. To change the terms of a published plan, archive
        /// it and create a new plan.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePlan service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePlan service method, as returned by AppMonetization.</returns>
        /// <exception cref="Amazon.AppMonetization.Model.AccessDeniedException">
        /// The caller does not have sufficient permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ConflictException">
        /// The request conflicts with the current state of the resource, such as a duplicate
        /// identifier or a version mismatch. Retrieve the current state of the resource and retry
        /// the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.InvalidConfigurationException">
        /// The requested configuration is not valid.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ResourceNotFoundException">
        /// The referenced resource does not exist.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.RevisionConflictException">
        /// The request's revision does not match the resource's current revision. Retry with
        /// the current revision.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ServiceQuotaExceededException">
        /// The request would cause a service quota to be exceeded.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ThrottlingException">
        /// The request was denied due to request throttling.
        /// </exception>
        /// <exception cref="Amazon.AppMonetization.Model.ValidationException">
        /// The request failed input validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/appmonetization-2022-07-26/UpdatePlan">REST API Reference for UpdatePlan Operation</seealso>
        public virtual Task<UpdatePlanResponse> UpdatePlanAsync(UpdatePlanRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePlanRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePlanResponseUnmarshaller.Instance;

            return InvokeAsync<UpdatePlanResponse>(request, options, cancellationToken);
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
