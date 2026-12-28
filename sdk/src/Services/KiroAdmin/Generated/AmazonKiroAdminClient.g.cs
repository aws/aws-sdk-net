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
using Amazon.KiroAdmin.Model;
using Amazon.KiroAdmin.Model.Internal.MarshallTransformations;
using Amazon.KiroAdmin.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.KiroAdmin
{
    /// <summary>
    /// <para>Implementation for accessing KiroAdmin</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Use the Kiro Admin API to manage Kiro subscriptions and credit pools for the users
    /// and groups in your organization. With the Kiro Admin API, you can: - Create, update,
    /// delete, and list your Kiro profiles, and find the identifiers you need for other calls,
    /// such as the profile ARN and the credit pool ARN. - Subscribe users and groups to a
    /// Kiro subscription tier, change their tier, unsubscribe them, and list who is subscribed.
    /// - Add users and groups to a credit pool and list its members, and set and list credit
    /// usage limits for the pool, a group, or a user. - Look up the users and groups in the
    /// external identity provider connected to your Kiro profile. - Check whether your account
    /// can use a prepaid or postpaid credit pool, and list your credit purchases. Users and
    /// groups must already exist in IAM Identity Center or in your external identity provider.
    /// To manage users and groups in IAM Identity Center, use the Identity Store API. For
    /// more information, see [Subscription management](https://kiro.dev/docs/enterprise/subscription-management/)
    /// in the Kiro documentation.
    /// </summary>
    public partial class AmazonKiroAdminClient : AmazonServiceClient, IAmazonKiroAdmin
    {
        private static IServiceMetadata serviceMetadata = new AmazonKiroAdminMetadata();
        private IKiroAdminPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IKiroAdminPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new KiroAdminPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonKiroAdminClient with the credentials loaded from the application's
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
        public AmazonKiroAdminClient() : base(new AmazonKiroAdminConfig()) { }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with the credentials loaded from the application's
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
        public AmazonKiroAdminClient(RegionEndpoint region) : base(new AmazonKiroAdminConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonKiroAdminClient Configuration Object</param>
        public AmazonKiroAdminClient(AmazonKiroAdminConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonKiroAdminClient(AWSCredentials credentials)
            : this(credentials, new AmazonKiroAdminConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonKiroAdminClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonKiroAdminConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Credentials and an
        /// AmazonKiroAdminClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonKiroAdminClient Configuration Object</param>
        public AmazonKiroAdminClient(AWSCredentials credentials, AmazonKiroAdminConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonKiroAdminClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonKiroAdminConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonKiroAdminClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonKiroAdminConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonKiroAdminClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonKiroAdminClient Configuration Object</param>
        public AmazonKiroAdminClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonKiroAdminConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonKiroAdminClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonKiroAdminConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonKiroAdminClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonKiroAdminConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonKiroAdminClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonKiroAdminClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonKiroAdminClient Configuration Object</param>
        public AmazonKiroAdminClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonKiroAdminConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonKiroAdminEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonKiroAdminAuthSchemeHandler());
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
        /// Returns details for up to 50 groups in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeGroups service method.</param>
        /// <returns>The response from the BatchDescribeGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeGroups">REST API Reference for BatchDescribeGroups Operation</seealso>
        public virtual BatchDescribeGroupsResponse BatchDescribeGroups(BatchDescribeGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDescribeGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDescribeGroupsResponseUnmarshaller.Instance;

            return Invoke<BatchDescribeGroupsResponse>(request, options);
        }
#else
        internal virtual BatchDescribeGroupsResponse BatchDescribeGroups(BatchDescribeGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDescribeGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDescribeGroupsResponseUnmarshaller.Instance;

            return Invoke<BatchDescribeGroupsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns details for up to 50 groups in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchDescribeGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeGroups">REST API Reference for BatchDescribeGroups Operation</seealso>
        public virtual Task<BatchDescribeGroupsResponse> BatchDescribeGroupsAsync(BatchDescribeGroupsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDescribeGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDescribeGroupsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchDescribeGroupsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns details for up to 50 users in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeUsers service method.</param>
        /// <returns>The response from the BatchDescribeUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeUsers">REST API Reference for BatchDescribeUsers Operation</seealso>
        public virtual BatchDescribeUsersResponse BatchDescribeUsers(BatchDescribeUsersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDescribeUsersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDescribeUsersResponseUnmarshaller.Instance;

            return Invoke<BatchDescribeUsersResponse>(request, options);
        }
#else
        internal virtual BatchDescribeUsersResponse BatchDescribeUsers(BatchDescribeUsersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDescribeUsersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDescribeUsersResponseUnmarshaller.Instance;

            return Invoke<BatchDescribeUsersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns details for up to 50 users in the external identity provider connected to
        /// your Kiro profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDescribeUsers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchDescribeUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/BatchDescribeUsers">REST API Reference for BatchDescribeUsers Operation</seealso>
        public virtual Task<BatchDescribeUsersResponse> BatchDescribeUsersAsync(BatchDescribeUsersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDescribeUsersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDescribeUsersResponseUnmarshaller.Instance;

            return InvokeAsync<BatchDescribeUsersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Subscribes a user or group to a Kiro subscription tier, or adds a user or group to
        /// your account's credit pool. To subscribe a user or group, set `subscriptionType` to
        /// a Kiro tier. To add a user or group to the credit pool, set `subscriptionType` to
        /// `CREDIT_POOL`. To create the credit pool, set `assignmentType` to `CREATE_POOL` and
        /// `subscriptionType` to `CREDIT_POOL`, and omit `principalId` and `principalType`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssignment service method.</param>
        /// <returns>The response from the CreateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateAssignment">REST API Reference for CreateAssignment Operation</seealso>
        public virtual CreateAssignmentResponse CreateAssignment(CreateAssignmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAssignmentResponseUnmarshaller.Instance;

            return Invoke<CreateAssignmentResponse>(request, options);
        }
#else
        internal virtual CreateAssignmentResponse CreateAssignment(CreateAssignmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAssignmentResponseUnmarshaller.Instance;

            return Invoke<CreateAssignmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Subscribes a user or group to a Kiro subscription tier, or adds a user or group to
        /// your account's credit pool. To subscribe a user or group, set `subscriptionType` to
        /// a Kiro tier. To add a user or group to the credit pool, set `subscriptionType` to
        /// `CREDIT_POOL`. To create the credit pool, set `assignmentType` to `CREATE_POOL` and
        /// `subscriptionType` to `CREDIT_POOL`, and omit `principalId` and `principalType`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAssignment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateAssignment">REST API Reference for CreateAssignment Operation</seealso>
        public virtual Task<CreateAssignmentResponse> CreateAssignmentAsync(CreateAssignmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAssignmentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAssignmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a Kiro profile, which you can then use to give the users and groups of an
        /// identity source access to Kiro. Creation is asynchronous: the profile status is `CREATING`
        /// until it is `ACTIVE` or `CREATE_FAILED`. An account can have one profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfile service method.</param>
        /// <returns>The response from the CreateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateProfile">REST API Reference for CreateProfile Operation</seealso>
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
        /// Creates a Kiro profile, which you can then use to give the users and groups of an
        /// identity source access to Kiro. Creation is asynchronous: the profile status is `CREATING`
        /// until it is `ACTIVE` or `CREATE_FAILED`. An account can have one profile.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/CreateProfile">REST API Reference for CreateProfile Operation</seealso>
        public virtual Task<CreateProfileResponse> CreateProfileAsync(CreateProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProfileResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProfileResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Unsubscribes a user or group from Kiro, or removes them from the credit pool when
        /// `subscriptionType` is `CREDIT_POOL`. Use `deletionMode` to choose whether access ends
        /// now or at the end of the billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssignment service method.</param>
        /// <returns>The response from the DeleteAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteAssignment">REST API Reference for DeleteAssignment Operation</seealso>
        public virtual DeleteAssignmentResponse DeleteAssignment(DeleteAssignmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAssignmentResponseUnmarshaller.Instance;

            return Invoke<DeleteAssignmentResponse>(request, options);
        }
#else
        internal virtual DeleteAssignmentResponse DeleteAssignment(DeleteAssignmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAssignmentResponseUnmarshaller.Instance;

            return Invoke<DeleteAssignmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Unsubscribes a user or group from Kiro, or removes them from the credit pool when
        /// `subscriptionType` is `CREDIT_POOL`. Use `deletionMode` to choose whether access ends
        /// now or at the end of the billing period.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAssignment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteAssignment">REST API Reference for DeleteAssignment Operation</seealso>
        public virtual Task<DeleteAssignmentResponse> DeleteAssignmentAsync(DeleteAssignmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAssignmentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAssignmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a Kiro profile, its subscriptions and credit pool, and, for a profile that
        /// uses IAM Identity Center, the application that Kiro created for it. Deletion is asynchronous:
        /// the profile status is `DELETING` until the profile is removed or `DELETE_FAILED`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfile service method.</param>
        /// <returns>The response from the DeleteProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteProfile">REST API Reference for DeleteProfile Operation</seealso>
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
        /// Deletes a Kiro profile, its subscriptions and credit pool, and, for a profile that
        /// uses IAM Identity Center, the application that Kiro created for it. Deletion is asynchronous:
        /// the profile status is `DELETING` until the profile is removed or `DELETE_FAILED`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/DeleteProfile">REST API Reference for DeleteProfile Operation</seealso>
        public virtual Task<DeleteProfileResponse> DeleteProfileAsync(DeleteProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProfileResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProfileResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns whether your account uses, or would use, a prepaid or postpaid credit pool.
        /// Also returns whether another account pays for your account (for example, a member
        /// account in consolidated billing), whether credit pooling is available for your account's
        /// seller of record, and whether your account can add individual Kiro subscriptions.
        /// The result always applies to the account that makes the request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPaymentModelEligibility service method.</param>
        /// <returns>The response from the GetPaymentModelEligibility service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/GetPaymentModelEligibility">REST API Reference for GetPaymentModelEligibility Operation</seealso>
        public virtual GetPaymentModelEligibilityResponse GetPaymentModelEligibility(GetPaymentModelEligibilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPaymentModelEligibilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPaymentModelEligibilityResponseUnmarshaller.Instance;

            return Invoke<GetPaymentModelEligibilityResponse>(request, options);
        }
#else
        internal virtual GetPaymentModelEligibilityResponse GetPaymentModelEligibility(GetPaymentModelEligibilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPaymentModelEligibilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPaymentModelEligibilityResponseUnmarshaller.Instance;

            return Invoke<GetPaymentModelEligibilityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns whether your account uses, or would use, a prepaid or postpaid credit pool.
        /// Also returns whether another account pays for your account (for example, a member
        /// account in consolidated billing), whether credit pooling is available for your account's
        /// seller of record, and whether your account can add individual Kiro subscriptions.
        /// The result always applies to the account that makes the request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPaymentModelEligibility service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPaymentModelEligibility service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/GetPaymentModelEligibility">REST API Reference for GetPaymentModelEligibility Operation</seealso>
        public virtual Task<GetPaymentModelEligibilityResponse> GetPaymentModelEligibilityAsync(GetPaymentModelEligibilityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPaymentModelEligibilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPaymentModelEligibilityResponseUnmarshaller.Instance;

            return InvokeAsync<GetPaymentModelEligibilityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the users and groups subscribed to a Kiro tier, or the users and groups in your
        /// account's credit pool. Set `assignmentCategory` to `SUBSCRIPTION` to list subscribed
        /// users and groups across all Kiro tiers. Set it to `CREDIT_POOL` to list the users
        /// and groups in the credit pool. The results are the assignments you created with CreateAssignment.
        /// A group is listed once, not expanded into its members.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssignments service method.</param>
        /// <returns>The response from the ListAssignments service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListAssignments">REST API Reference for ListAssignments Operation</seealso>
        public virtual ListAssignmentsResponse ListAssignments(ListAssignmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssignmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssignmentsResponseUnmarshaller.Instance;

            return Invoke<ListAssignmentsResponse>(request, options);
        }
#else
        internal virtual ListAssignmentsResponse ListAssignments(ListAssignmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssignmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssignmentsResponseUnmarshaller.Instance;

            return Invoke<ListAssignmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the users and groups subscribed to a Kiro tier, or the users and groups in your
        /// account's credit pool. Set `assignmentCategory` to `SUBSCRIPTION` to list subscribed
        /// users and groups across all Kiro tiers. Set it to `CREDIT_POOL` to list the users
        /// and groups in the credit pool. The results are the assignments you created with CreateAssignment.
        /// A group is listed once, not expanded into its members.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssignments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssignments service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListAssignments">REST API Reference for ListAssignments Operation</seealso>
        public virtual Task<ListAssignmentsResponse> ListAssignmentsAsync(ListAssignmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssignmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssignmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssignmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the credit purchases for the credit pool.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCreditPurchases service method.</param>
        /// <returns>The response from the ListCreditPurchases service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListCreditPurchases">REST API Reference for ListCreditPurchases Operation</seealso>
        public virtual ListCreditPurchasesResponse ListCreditPurchases(ListCreditPurchasesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCreditPurchasesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCreditPurchasesResponseUnmarshaller.Instance;

            return Invoke<ListCreditPurchasesResponse>(request, options);
        }
#else
        internal virtual ListCreditPurchasesResponse ListCreditPurchases(ListCreditPurchasesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCreditPurchasesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCreditPurchasesResponseUnmarshaller.Instance;

            return Invoke<ListCreditPurchasesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the credit purchases for the credit pool.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCreditPurchases service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCreditPurchases service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListCreditPurchases">REST API Reference for ListCreditPurchases Operation</seealso>
        public virtual Task<ListCreditPurchasesResponse> ListCreditPurchasesAsync(ListCreditPurchasesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCreditPurchasesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCreditPurchasesResponseUnmarshaller.Instance;

            return InvokeAsync<ListCreditPurchasesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the groups in the external identity provider connected to your Kiro profile.
        /// Pass the ARN of your credit pool instead of the profile ARN to list only the groups
        /// in the credit pool. For profiles that use IAM Identity Center, use the Identity Store
        /// ListGroups operation instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGroups service method.</param>
        /// <returns>The response from the ListGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListGroups">REST API Reference for ListGroups Operation</seealso>
        public virtual ListGroupsResponse ListGroups(ListGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGroupsResponseUnmarshaller.Instance;

            return Invoke<ListGroupsResponse>(request, options);
        }
#else
        internal virtual ListGroupsResponse ListGroups(ListGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGroupsResponseUnmarshaller.Instance;

            return Invoke<ListGroupsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the groups in the external identity provider connected to your Kiro profile.
        /// Pass the ARN of your credit pool instead of the profile ARN to list only the groups
        /// in the credit pool. For profiles that use IAM Identity Center, use the Identity Store
        /// ListGroups operation instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListGroups service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListGroups">REST API Reference for ListGroups Operation</seealso>
        public virtual Task<ListGroupsResponse> ListGroupsAsync(ListGroupsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListGroupsResponseUnmarshaller.Instance;

            return InvokeAsync<ListGroupsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists one or more Kiro profiles that you have created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfiles service method.</param>
        /// <returns>The response from the ListProfiles service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListProfiles">REST API Reference for ListProfiles Operation</seealso>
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
        /// Lists one or more Kiro profiles that you have created.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProfiles service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProfiles service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListProfiles">REST API Reference for ListProfiles Operation</seealso>
        public virtual Task<ListProfilesResponse> ListProfilesAsync(ListProfilesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProfilesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProfilesResponseUnmarshaller.Instance;

            return InvokeAsync<ListProfilesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the credit usage limits set for the credit pool, its groups, and its users.
        /// Each limit is the one currently in effect for its scope.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsageLimits service method.</param>
        /// <returns>The response from the ListUsageLimits service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsageLimits">REST API Reference for ListUsageLimits Operation</seealso>
        public virtual ListUsageLimitsResponse ListUsageLimits(ListUsageLimitsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUsageLimitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUsageLimitsResponseUnmarshaller.Instance;

            return Invoke<ListUsageLimitsResponse>(request, options);
        }
#else
        internal virtual ListUsageLimitsResponse ListUsageLimits(ListUsageLimitsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUsageLimitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUsageLimitsResponseUnmarshaller.Instance;

            return Invoke<ListUsageLimitsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the credit usage limits set for the credit pool, its groups, and its users.
        /// Each limit is the one currently in effect for its scope.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsageLimits service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListUsageLimits service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsageLimits">REST API Reference for ListUsageLimits Operation</seealso>
        public virtual Task<ListUsageLimitsResponse> ListUsageLimitsAsync(ListUsageLimitsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUsageLimitsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUsageLimitsResponseUnmarshaller.Instance;

            return InvokeAsync<ListUsageLimitsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the users in the external identity provider connected to your Kiro profile.
        /// For profiles that use IAM Identity Center, use the Identity Store ListUsers operation
        /// instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsers service method.</param>
        /// <returns>The response from the ListUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsers">REST API Reference for ListUsers Operation</seealso>
        public virtual ListUsersResponse ListUsers(ListUsersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUsersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUsersResponseUnmarshaller.Instance;

            return Invoke<ListUsersResponse>(request, options);
        }
#else
        internal virtual ListUsersResponse ListUsers(ListUsersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUsersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUsersResponseUnmarshaller.Instance;

            return Invoke<ListUsersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the users in the external identity provider connected to your Kiro profile.
        /// For profiles that use IAM Identity Center, use the Identity Store ListUsers operation
        /// instead.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListUsers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListUsers service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/ListUsers">REST API Reference for ListUsers Operation</seealso>
        public virtual Task<ListUsersResponse> ListUsersAsync(ListUsersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListUsersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListUsersResponseUnmarshaller.Instance;

            return InvokeAsync<ListUsersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets or removes a credit usage limit for the credit pool, a group, or a user.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SetUsageLimit service method.</param>
        /// <returns>The response from the SetUsageLimit service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/SetUsageLimit">REST API Reference for SetUsageLimit Operation</seealso>
        public virtual SetUsageLimitResponse SetUsageLimit(SetUsageLimitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SetUsageLimitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SetUsageLimitResponseUnmarshaller.Instance;

            return Invoke<SetUsageLimitResponse>(request, options);
        }
#else
        internal virtual SetUsageLimitResponse SetUsageLimit(SetUsageLimitRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SetUsageLimitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SetUsageLimitResponseUnmarshaller.Instance;

            return Invoke<SetUsageLimitResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets or removes a credit usage limit for the credit pool, a group, or a user.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SetUsageLimit service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SetUsageLimit service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/SetUsageLimit">REST API Reference for SetUsageLimit Operation</seealso>
        public virtual Task<SetUsageLimitResponse> SetUsageLimitAsync(SetUsageLimitRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SetUsageLimitRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SetUsageLimitResponseUnmarshaller.Instance;

            return InvokeAsync<SetUsageLimitResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Changes the Kiro subscription tier of a user or group that already has a Kiro subscription.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssignment service method.</param>
        /// <returns>The response from the UpdateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateAssignment">REST API Reference for UpdateAssignment Operation</seealso>
        public virtual UpdateAssignmentResponse UpdateAssignment(UpdateAssignmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAssignmentResponseUnmarshaller.Instance;

            return Invoke<UpdateAssignmentResponse>(request, options);
        }
#else
        internal virtual UpdateAssignmentResponse UpdateAssignment(UpdateAssignmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAssignmentResponseUnmarshaller.Instance;

            return Invoke<UpdateAssignmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Changes the Kiro subscription tier of a user or group that already has a Kiro subscription.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAssignment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAssignment service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateAssignment">REST API Reference for UpdateAssignment Operation</seealso>
        public virtual Task<UpdateAssignmentResponse> UpdateAssignmentAsync(UpdateAssignmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAssignmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAssignmentResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAssignmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name, description, code reference configuration, or encryption key of
        /// a Kiro profile. The update is asynchronous: the profile status is `UPDATING` until
        /// the update finishes, and then `ACTIVE`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfile service method.</param>
        /// <returns>The response from the UpdateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateProfile">REST API Reference for UpdateProfile Operation</seealso>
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
        /// Updates the name, description, code reference configuration, or encryption key of
        /// a Kiro profile. The update is asynchronous: the profile status is `UPDATING` until
        /// the update finishes, and then `ACTIVE`.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProfile service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProfile service method, as returned by KiroAdmin.</returns>
        /// <exception cref="Amazon.KiroAdmin.Model.AccessDeniedException">
        /// You don't have sufficient access to perform this action.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ConflictException">
        /// The request conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.InternalServerException">
        /// An unexpected error occurred while processing the request.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ThrottlingException">
        /// The request was denied because of request throttling.
        /// </exception>
        /// <exception cref="Amazon.KiroAdmin.Model.ValidationException">
        /// The input fails to satisfy the constraints specified by the service.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/kiro-admin-2025-01-12/UpdateProfile">REST API Reference for UpdateProfile Operation</seealso>
        public virtual Task<UpdateProfileResponse> UpdateProfileAsync(UpdateProfileRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProfileRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProfileResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProfileResponse>(request, options, cancellationToken);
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
