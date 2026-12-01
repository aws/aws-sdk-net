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
using Amazon.Assurance.Model;
using Amazon.Assurance.Model.Internal.MarshallTransformations;
using Amazon.Assurance.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Assurance
{
    /// <summary>
    /// <para>Implementation for accessing Assurance</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS Assurance is a compliance service that helps you achieve and maintain compliance
    /// with security and governance frameworks by discovering in-scope resources, running
    /// assessments against framework controls, capturing evidence, and tracking remediation
    /// tasks.
    /// </summary>
    public partial class AmazonAssuranceClient : AmazonServiceClient, IAmazonAssurance
    {
        private static IServiceMetadata serviceMetadata = new AmazonAssuranceMetadata();
        private IAssurancePaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IAssurancePaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new AssurancePaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonAssuranceClient with the credentials loaded from the application's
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
        public AmazonAssuranceClient() : base(new AmazonAssuranceConfig()) { }

        /// <summary>
        /// Constructs AmazonAssuranceClient with the credentials loaded from the application's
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
        public AmazonAssuranceClient(RegionEndpoint region) : base(new AmazonAssuranceConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonAssuranceClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonAssuranceClient Configuration Object</param>
        public AmazonAssuranceClient(AmazonAssuranceConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonAssuranceClient(AWSCredentials credentials)
            : this(credentials, new AmazonAssuranceConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAssuranceClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonAssuranceConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Credentials and an
        /// AmazonAssuranceClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonAssuranceClient Configuration Object</param>
        public AmazonAssuranceClient(AWSCredentials credentials, AmazonAssuranceConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonAssuranceClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAssuranceConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAssuranceClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAssuranceConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAssuranceClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonAssuranceClient Configuration Object</param>
        public AmazonAssuranceClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonAssuranceConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonAssuranceClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAssuranceConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAssuranceClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAssuranceConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAssuranceClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAssuranceClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonAssuranceClient Configuration Object</param>
        public AmazonAssuranceClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonAssuranceConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAssuranceEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAssuranceAuthSchemeHandler());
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
        /// Accepts a pending invitation to connect your account to an environment. To use this
        /// operation, you must have permission to call <c>iam:CreateServiceLinkedRole</c>.
        /// 
        ///  
        /// <para>
        /// The invitation becomes ACTIVE when AWS Assurance can assume its service-linked role
        /// in your account. If AWS Assurance can't create or assume the role, the request fails
        /// and the invitation stays PENDING.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptInvitation service method.</param>
        /// <returns>The response from the AcceptInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AcceptInvitation">REST API Reference for AcceptInvitation Operation</seealso>
        public virtual AcceptInvitationResponse AcceptInvitation(AcceptInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptInvitationResponseUnmarshaller.Instance;

            return Invoke<AcceptInvitationResponse>(request, options);
        }
#else
        internal virtual AcceptInvitationResponse AcceptInvitation(AcceptInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptInvitationResponseUnmarshaller.Instance;

            return Invoke<AcceptInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts a pending invitation to connect your account to an environment. To use this
        /// operation, you must have permission to call <c>iam:CreateServiceLinkedRole</c>.
        /// 
        ///  
        /// <para>
        /// The invitation becomes ACTIVE when AWS Assurance can assume its service-linked role
        /// in your account. If AWS Assurance can't create or assume the role, the request fails
        /// and the invitation stays PENDING.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AcceptInvitation">REST API Reference for AcceptInvitation Operation</seealso>
        public virtual Task<AcceptInvitationResponse> AcceptInvitationAsync(AcceptInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Assigns a permission set to a principal with optional scopes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssignPermissionSet service method.</param>
        /// <returns>The response from the AssignPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AssignPermissionSet">REST API Reference for AssignPermissionSet Operation</seealso>
        public virtual AssignPermissionSetResponse AssignPermissionSet(AssignPermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssignPermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssignPermissionSetResponseUnmarshaller.Instance;

            return Invoke<AssignPermissionSetResponse>(request, options);
        }
#else
        internal virtual AssignPermissionSetResponse AssignPermissionSet(AssignPermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssignPermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssignPermissionSetResponseUnmarshaller.Instance;

            return Invoke<AssignPermissionSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Assigns a permission set to a principal with optional scopes.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssignPermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssignPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/AssignPermissionSet">REST API Reference for AssignPermissionSet Operation</seealso>
        public virtual Task<AssignPermissionSetResponse> AssignPermissionSetAsync(AssignPermissionSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssignPermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssignPermissionSetResponseUnmarshaller.Instance;

            return InvokeAsync<AssignPermissionSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple comments in a single request. Use it instead of calling <c>GetComment</c>
        /// for each comment. If the operation can't return a comment, it lists the comment in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetComment service method.</param>
        /// <returns>The response from the BatchGetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetComment">REST API Reference for BatchGetComment Operation</seealso>
        public virtual BatchGetCommentResponse BatchGetComment(BatchGetCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetCommentResponseUnmarshaller.Instance;

            return Invoke<BatchGetCommentResponse>(request, options);
        }
#else
        internal virtual BatchGetCommentResponse BatchGetComment(BatchGetCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetCommentResponseUnmarshaller.Instance;

            return Invoke<BatchGetCommentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves multiple comments in a single request. Use it instead of calling <c>GetComment</c>
        /// for each comment. If the operation can't return a comment, it lists the comment in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetComment">REST API Reference for BatchGetComment Operation</seealso>
        public virtual Task<BatchGetCommentResponse> BatchGetCommentAsync(BatchGetCommentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetCommentResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetCommentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple controls in a single request. Use it instead of calling <c>GetControl</c>
        /// for each control. If the operation can't return a control, it lists the control in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetControl service method.</param>
        /// <returns>The response from the BatchGetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetControl">REST API Reference for BatchGetControl Operation</seealso>
        public virtual BatchGetControlResponse BatchGetControl(BatchGetControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetControlResponseUnmarshaller.Instance;

            return Invoke<BatchGetControlResponse>(request, options);
        }
#else
        internal virtual BatchGetControlResponse BatchGetControl(BatchGetControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetControlResponseUnmarshaller.Instance;

            return Invoke<BatchGetControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves multiple controls in a single request. Use it instead of calling <c>GetControl</c>
        /// for each control. If the operation can't return a control, it lists the control in
        /// <c>errors</c> and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetControl">REST API Reference for BatchGetControl Operation</seealso>
        public virtual Task<BatchGetControlResponse> BatchGetControlAsync(BatchGetControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetControlResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves multiple tasks in a single request. Use it instead of calling <c>GetTask</c>
        /// for each task. If the operation can't return a task, it lists the task in <c>errors</c>
        /// and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetTask service method.</param>
        /// <returns>The response from the BatchGetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetTask">REST API Reference for BatchGetTask Operation</seealso>
        public virtual BatchGetTaskResponse BatchGetTask(BatchGetTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetTaskResponseUnmarshaller.Instance;

            return Invoke<BatchGetTaskResponse>(request, options);
        }
#else
        internal virtual BatchGetTaskResponse BatchGetTask(BatchGetTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetTaskResponseUnmarshaller.Instance;

            return Invoke<BatchGetTaskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves multiple tasks in a single request. Use it instead of calling <c>GetTask</c>
        /// for each task. If the operation can't return a task, it lists the task in <c>errors</c>
        /// and still succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/BatchGetTask">REST API Reference for BatchGetTask Operation</seealso>
        public virtual Task<BatchGetTaskResponse> BatchGetTaskAsync(BatchGetTaskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetTaskResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetTaskResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts a streaming chat turn with the AWS Assurance agent. Returns an event stream
        /// of chat events, including chunks, tool calls, and errors.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Chat service method.</param>
        /// <returns>The response from the Chat service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/Chat">REST API Reference for Chat Operation</seealso>
        public virtual ChatResponse Chat(ChatRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ChatRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ChatResponseUnmarshaller.Instance;

            return Invoke<ChatResponse>(request, options);
        }
#else
        internal virtual ChatResponse Chat(ChatRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ChatRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ChatResponseUnmarshaller.Instance;

            return Invoke<ChatResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts a streaming chat turn with the AWS Assurance agent. Returns an event stream
        /// of chat events, including chunks, tool calls, and errors.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the Chat service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the Chat service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/Chat">REST API Reference for Chat Operation</seealso>
        public virtual Task<ChatResponse> ChatAsync(ChatRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ChatRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ChatResponseUnmarshaller.Instance;

            return InvokeAsync<ChatResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds a new comment to a specific control.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateComment service method.</param>
        /// <returns>The response from the CreateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateComment">REST API Reference for CreateComment Operation</seealso>
        public virtual CreateCommentResponse CreateComment(CreateCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCommentResponseUnmarshaller.Instance;

            return Invoke<CreateCommentResponse>(request, options);
        }
#else
        internal virtual CreateCommentResponse CreateComment(CreateCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCommentResponseUnmarshaller.Instance;

            return Invoke<CreateCommentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds a new comment to a specific control.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateComment">REST API Reference for CreateComment Operation</seealso>
        public virtual Task<CreateCommentResponse> CreateCommentAsync(CreateCommentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCommentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCommentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a leaf control, which is a control with no child controls, in a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControl service method.</param>
        /// <returns>The response from the CreateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControl">REST API Reference for CreateControl Operation</seealso>
        public virtual CreateControlResponse CreateControl(CreateControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateControlResponseUnmarshaller.Instance;

            return Invoke<CreateControlResponse>(request, options);
        }
#else
        internal virtual CreateControlResponse CreateControl(CreateControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateControlResponseUnmarshaller.Instance;

            return Invoke<CreateControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a leaf control, which is a control with no child controls, in a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControl">REST API Reference for CreateControl Operation</seealso>
        public virtual Task<CreateControlResponse> CreateControlAsync(CreateControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateControlResponseUnmarshaller.Instance;

            return InvokeAsync<CreateControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a control group within a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControlGroup service method.</param>
        /// <returns>The response from the CreateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControlGroup">REST API Reference for CreateControlGroup Operation</seealso>
        public virtual CreateControlGroupResponse CreateControlGroup(CreateControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateControlGroupResponseUnmarshaller.Instance;

            return Invoke<CreateControlGroupResponse>(request, options);
        }
#else
        internal virtual CreateControlGroupResponse CreateControlGroup(CreateControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateControlGroupResponseUnmarshaller.Instance;

            return Invoke<CreateControlGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a control group within a custom framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateControlGroup">REST API Reference for CreateControlGroup Operation</seealso>
        public virtual Task<CreateControlGroupResponse> CreateControlGroupAsync(CreateControlGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateControlGroupResponseUnmarshaller.Instance;

            return InvokeAsync<CreateControlGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new governance environment with the specified name and service role. If
        /// you provide <c>identityStore</c>, AWS Assurance creates an IAM Identity Center managed
        /// application for the environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <returns>The response from the CreateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        public virtual CreateEnvironmentResponse CreateEnvironment(CreateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<CreateEnvironmentResponse>(request, options);
        }
#else
        internal virtual CreateEnvironmentResponse CreateEnvironment(CreateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<CreateEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new governance environment with the specified name and service role. If
        /// you provide <c>identityStore</c>, AWS Assurance creates an IAM Identity Center managed
        /// application for the environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironment">REST API Reference for CreateEnvironment Operation</seealso>
        public virtual Task<CreateEnvironmentResponse> CreateEnvironmentAsync(CreateEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a connection between a governance environment and an evidence source. Specify
        /// the source in <c>providerConfig</c>.
        /// 
        ///  
        /// <para>
        /// If you call this operation again for a source that is already connected, AWS Assurance
        /// returns the current status of the connection and doesn't create a second one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironmentConnection service method.</param>
        /// <returns>The response from the CreateEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironmentConnection">REST API Reference for CreateEnvironmentConnection Operation</seealso>
        public virtual CreateEnvironmentConnectionResponse CreateEnvironmentConnection(CreateEnvironmentConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentConnectionResponseUnmarshaller.Instance;

            return Invoke<CreateEnvironmentConnectionResponse>(request, options);
        }
#else
        internal virtual CreateEnvironmentConnectionResponse CreateEnvironmentConnection(CreateEnvironmentConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentConnectionResponseUnmarshaller.Instance;

            return Invoke<CreateEnvironmentConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a connection between a governance environment and an evidence source. Specify
        /// the source in <c>providerConfig</c>.
        /// 
        ///  
        /// <para>
        /// If you call this operation again for a source that is already connected, AWS Assurance
        /// returns the current status of the connection and doesn't create a second one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateEnvironmentConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateEnvironmentConnection">REST API Reference for CreateEnvironmentConnection Operation</seealso>
        public virtual Task<CreateEnvironmentConnectionResponse> CreateEnvironmentConnectionAsync(CreateEnvironmentConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateEnvironmentConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateEnvironmentConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<CreateEnvironmentConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a custom framework. The framework name must not start with <c>AWS:</c>. New
        /// frameworks are created in <c>PENDING</c> status. Use <c>PublishFramework</c> to make
        /// them <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateFramework service method.</param>
        /// <returns>The response from the CreateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateFramework">REST API Reference for CreateFramework Operation</seealso>
        public virtual CreateFrameworkResponse CreateFramework(CreateFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateFrameworkResponseUnmarshaller.Instance;

            return Invoke<CreateFrameworkResponse>(request, options);
        }
#else
        internal virtual CreateFrameworkResponse CreateFramework(CreateFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateFrameworkResponseUnmarshaller.Instance;

            return Invoke<CreateFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a custom framework. The framework name must not start with <c>AWS:</c>. New
        /// frameworks are created in <c>PENDING</c> status. Use <c>PublishFramework</c> to make
        /// them <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateFramework">REST API Reference for CreateFramework Operation</seealso>
        public virtual Task<CreateFrameworkResponse> CreateFrameworkAsync(CreateFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<CreateFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a pending invitation for a customer account to connect to an environment.
        /// Call this operation from the account that owns the environment.
        /// 
        ///  
        /// <para>
        /// At most one non-terminal (PENDING or ACTIVE) invitation can exist per <c>(environment,
        /// inviteeAccountId)</c> pair. If you call this operation when a non-terminal invitation
        /// already exists, the service returns <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInvitation service method.</param>
        /// <returns>The response from the CreateInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateInvitation">REST API Reference for CreateInvitation Operation</seealso>
        public virtual CreateInvitationResponse CreateInvitation(CreateInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInvitationResponseUnmarshaller.Instance;

            return Invoke<CreateInvitationResponse>(request, options);
        }
#else
        internal virtual CreateInvitationResponse CreateInvitation(CreateInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInvitationResponseUnmarshaller.Instance;

            return Invoke<CreateInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a pending invitation for a customer account to connect to an environment.
        /// Call this operation from the account that owns the environment.
        /// 
        ///  
        /// <para>
        /// At most one non-terminal (PENDING or ACTIVE) invitation can exist per <c>(environment,
        /// inviteeAccountId)</c> pair. If you call this operation when a non-terminal invitation
        /// already exists, the service returns <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateInvitation">REST API Reference for CreateInvitation Operation</seealso>
        public virtual Task<CreateInvitationResponse> CreateInvitationAsync(CreateInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new permission set in the environment. Returns the identifier the service
        /// assigned to it; retrieve its attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePermissionSet service method.</param>
        /// <returns>The response from the CreatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreatePermissionSet">REST API Reference for CreatePermissionSet Operation</seealso>
        public virtual CreatePermissionSetResponse CreatePermissionSet(CreatePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePermissionSetResponseUnmarshaller.Instance;

            return Invoke<CreatePermissionSetResponse>(request, options);
        }
#else
        internal virtual CreatePermissionSetResponse CreatePermissionSet(CreatePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePermissionSetResponseUnmarshaller.Instance;

            return Invoke<CreatePermissionSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new permission set in the environment. Returns the identifier the service
        /// assigned to it; retrieve its attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreatePermissionSet">REST API Reference for CreatePermissionSet Operation</seealso>
        public virtual Task<CreatePermissionSetResponse> CreatePermissionSetAsync(CreatePermissionSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePermissionSetResponseUnmarshaller.Instance;

            return InvokeAsync<CreatePermissionSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new project with a list of resources in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProject service method.</param>
        /// <returns>The response from the CreateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateProject">REST API Reference for CreateProject Operation</seealso>
        public virtual CreateProjectResponse CreateProject(CreateProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProjectResponseUnmarshaller.Instance;

            return Invoke<CreateProjectResponse>(request, options);
        }
#else
        internal virtual CreateProjectResponse CreateProject(CreateProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProjectResponseUnmarshaller.Instance;

            return Invoke<CreateProjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new project with a list of resources in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/CreateProject">REST API Reference for CreateProject Operation</seealso>
        public virtual Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProjectResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteComment service method.</param>
        /// <returns>The response from the DeleteComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteComment">REST API Reference for DeleteComment Operation</seealso>
        public virtual DeleteCommentResponse DeleteComment(DeleteCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCommentResponseUnmarshaller.Instance;

            return Invoke<DeleteCommentResponse>(request, options);
        }
#else
        internal virtual DeleteCommentResponse DeleteComment(DeleteCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCommentResponseUnmarshaller.Instance;

            return Invoke<DeleteCommentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteComment">REST API Reference for DeleteComment Operation</seealso>
        public virtual Task<DeleteCommentResponse> DeleteCommentAsync(DeleteCommentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCommentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCommentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom control. The operation also removes any associated evaluation metadata
        /// (control intents and workflow type).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControl service method.</param>
        /// <returns>The response from the DeleteControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControl">REST API Reference for DeleteControl Operation</seealso>
        public virtual DeleteControlResponse DeleteControl(DeleteControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteControlResponseUnmarshaller.Instance;

            return Invoke<DeleteControlResponse>(request, options);
        }
#else
        internal virtual DeleteControlResponse DeleteControl(DeleteControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteControlResponseUnmarshaller.Instance;

            return Invoke<DeleteControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a custom control. The operation also removes any associated evaluation metadata
        /// (control intents and workflow type).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControl">REST API Reference for DeleteControl Operation</seealso>
        public virtual Task<DeleteControlResponse> DeleteControlAsync(DeleteControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteControlResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a control group. The group must be empty (no child controls) before you delete
        /// it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControlGroup service method.</param>
        /// <returns>The response from the DeleteControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControlGroup">REST API Reference for DeleteControlGroup Operation</seealso>
        public virtual DeleteControlGroupResponse DeleteControlGroup(DeleteControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteControlGroupResponseUnmarshaller.Instance;

            return Invoke<DeleteControlGroupResponse>(request, options);
        }
#else
        internal virtual DeleteControlGroupResponse DeleteControlGroup(DeleteControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteControlGroupResponseUnmarshaller.Instance;

            return Invoke<DeleteControlGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a control group. The group must be empty (no child controls) before you delete
        /// it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteControlGroup">REST API Reference for DeleteControlGroup Operation</seealso>
        public virtual Task<DeleteControlGroupResponse> DeleteControlGroupAsync(DeleteControlGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteControlGroupResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteControlGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        public virtual DeleteEnvironmentResponse DeleteEnvironment(DeleteEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentResponse>(request, options);
        }
#else
        internal virtual DeleteEnvironmentResponse DeleteEnvironment(DeleteEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironment">REST API Reference for DeleteEnvironment Operation</seealso>
        public virtual Task<DeleteEnvironmentResponse> DeleteEnvironmentAsync(DeleteEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a connection from a governance environment. Specify the connection in <c>providerConfig</c>.
        /// Deleting a connection doesn't delete any evidence.
        /// 
        ///  
        /// <para>
        /// If the connection doesn't exist, the operation succeeds without returning an error.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironmentConnection service method.</param>
        /// <returns>The response from the DeleteEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironmentConnection">REST API Reference for DeleteEnvironmentConnection Operation</seealso>
        public virtual DeleteEnvironmentConnectionResponse DeleteEnvironmentConnection(DeleteEnvironmentConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentConnectionResponse>(request, options);
        }
#else
        internal virtual DeleteEnvironmentConnectionResponse DeleteEnvironmentConnection(DeleteEnvironmentConnectionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentConnectionResponseUnmarshaller.Instance;

            return Invoke<DeleteEnvironmentConnectionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a connection from a governance environment. Specify the connection in <c>providerConfig</c>.
        /// Deleting a connection doesn't delete any evidence.
        /// 
        ///  
        /// <para>
        /// If the connection doesn't exist, the operation succeeds without returning an error.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEnvironmentConnection service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEnvironmentConnection service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEnvironmentConnection">REST API Reference for DeleteEnvironmentConnection Operation</seealso>
        public virtual Task<DeleteEnvironmentConnectionResponse> DeleteEnvironmentConnectionAsync(DeleteEnvironmentConnectionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEnvironmentConnectionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEnvironmentConnectionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteEnvironmentConnectionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEvidence service method.</param>
        /// <returns>The response from the DeleteEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEvidence">REST API Reference for DeleteEvidence Operation</seealso>
        public virtual DeleteEvidenceResponse DeleteEvidence(DeleteEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEvidenceResponseUnmarshaller.Instance;

            return Invoke<DeleteEvidenceResponse>(request, options);
        }
#else
        internal virtual DeleteEvidenceResponse DeleteEvidence(DeleteEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEvidenceResponseUnmarshaller.Instance;

            return Invoke<DeleteEvidenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteEvidence">REST API Reference for DeleteEvidence Operation</seealso>
        public virtual Task<DeleteEvidenceResponse> DeleteEvidenceAsync(DeleteEvidenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteEvidenceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteEvidenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom framework that you no longer need. You can delete only custom frameworks.
        /// Managed frameworks are read-only. Before you delete a framework, you must disable
        /// it in every project where it is enabled. Otherwise, you receive a <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// A framework in <c>PENDING</c> status must be empty (no control groups or controls)
        /// before you delete it. Otherwise, you receive a <c>ConflictException</c>. When you
        /// delete an <c>ACTIVE</c> (published) framework, AWS Assurance also deletes its control
        /// groups and controls.
        /// </para>
        ///  
        /// <para>
        /// In every project, AWS Assurance also deletes your data for this framework version:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Assessments and their results
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Annotations
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Tasks, task history, and comments
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Decisions that mark a control or requirement as not applicable, and their justifications
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Consider this data permanently deleted as soon as the operation succeeds. Your evidence
        /// remains available, but it is no longer linked to the framework's controls.
        /// </para>
        ///  
        /// <para>
        /// To keep an assessment report, export it before you disable the framework. First, call
        /// <c>StartAssessmentReportExport</c>. Then wait until <c>GetAssessmentReportExport</c>
        /// reports <c>COMPLETED</c>. Finally, get the report with <c>GetAssessmentReportContent</c>.
        /// </para>
        ///  
        /// <para>
        /// The deletion can continue after the operation returns and might take some time. For
        /// example, the deletion might take longer while an assessment that uses the framework
        /// is still running. Until the deletion completes, creating a framework with the same
        /// name and version returns a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteFramework service method.</param>
        /// <returns>The response from the DeleteFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteFramework">REST API Reference for DeleteFramework Operation</seealso>
        public virtual DeleteFrameworkResponse DeleteFramework(DeleteFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteFrameworkResponseUnmarshaller.Instance;

            return Invoke<DeleteFrameworkResponse>(request, options);
        }
#else
        internal virtual DeleteFrameworkResponse DeleteFramework(DeleteFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteFrameworkResponseUnmarshaller.Instance;

            return Invoke<DeleteFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a custom framework that you no longer need. You can delete only custom frameworks.
        /// Managed frameworks are read-only. Before you delete a framework, you must disable
        /// it in every project where it is enabled. Otherwise, you receive a <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// A framework in <c>PENDING</c> status must be empty (no control groups or controls)
        /// before you delete it. Otherwise, you receive a <c>ConflictException</c>. When you
        /// delete an <c>ACTIVE</c> (published) framework, AWS Assurance also deletes its control
        /// groups and controls.
        /// </para>
        ///  
        /// <para>
        /// In every project, AWS Assurance also deletes your data for this framework version:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Assessments and their results
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Annotations
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Tasks, task history, and comments
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Decisions that mark a control or requirement as not applicable, and their justifications
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Consider this data permanently deleted as soon as the operation succeeds. Your evidence
        /// remains available, but it is no longer linked to the framework's controls.
        /// </para>
        ///  
        /// <para>
        /// To keep an assessment report, export it before you disable the framework. First, call
        /// <c>StartAssessmentReportExport</c>. Then wait until <c>GetAssessmentReportExport</c>
        /// reports <c>COMPLETED</c>. Finally, get the report with <c>GetAssessmentReportContent</c>.
        /// </para>
        ///  
        /// <para>
        /// The deletion can continue after the operation returns and might take some time. For
        /// example, the deletion might take longer while an assessment that uses the framework
        /// is still running. Until the deletion completes, creating a framework with the same
        /// name and version returns a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteFramework">REST API Reference for DeleteFramework Operation</seealso>
        public virtual Task<DeleteFrameworkResponse> DeleteFrameworkAsync(DeleteFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an invitation or unlinks a connected account for an environment. Call this
        /// operation from the environment owner account. This operation is idempotent—deleting
        /// an already-removed invitation or connection has no effect.
        /// 
        ///  
        /// <para>
        /// Withdraws a pending invitation or removes an active connection, in any state. After
        /// you remove the connection, AWS Assurance no longer evaluates that account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvitation service method.</param>
        /// <returns>The response from the DeleteInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteInvitation">REST API Reference for DeleteInvitation Operation</seealso>
        public virtual DeleteInvitationResponse DeleteInvitation(DeleteInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvitationResponseUnmarshaller.Instance;

            return Invoke<DeleteInvitationResponse>(request, options);
        }
#else
        internal virtual DeleteInvitationResponse DeleteInvitation(DeleteInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvitationResponseUnmarshaller.Instance;

            return Invoke<DeleteInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an invitation or unlinks a connected account for an environment. Call this
        /// operation from the environment owner account. This operation is idempotent—deleting
        /// an already-removed invitation or connection has no effect.
        /// 
        ///  
        /// <para>
        /// Withdraws a pending invitation or removes an active connection, in any state. After
        /// you remove the connection, AWS Assurance no longer evaluates that account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteInvitation">REST API Reference for DeleteInvitation Operation</seealso>
        public virtual Task<DeleteInvitationResponse> DeleteInvitationAsync(DeleteInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a permission set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePermissionSet service method.</param>
        /// <returns>The response from the DeletePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeletePermissionSet">REST API Reference for DeletePermissionSet Operation</seealso>
        public virtual DeletePermissionSetResponse DeletePermissionSet(DeletePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePermissionSetResponseUnmarshaller.Instance;

            return Invoke<DeletePermissionSetResponse>(request, options);
        }
#else
        internal virtual DeletePermissionSetResponse DeletePermissionSet(DeletePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePermissionSetResponseUnmarshaller.Instance;

            return Invoke<DeletePermissionSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a permission set.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeletePermissionSet">REST API Reference for DeletePermissionSet Operation</seealso>
        public virtual Task<DeletePermissionSetResponse> DeletePermissionSetAsync(DeletePermissionSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePermissionSetResponseUnmarshaller.Instance;

            return InvokeAsync<DeletePermissionSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProject service method.</param>
        /// <returns>The response from the DeleteProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteProject">REST API Reference for DeleteProject Operation</seealso>
        public virtual DeleteProjectResponse DeleteProject(DeleteProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProjectResponseUnmarshaller.Instance;

            return Invoke<DeleteProjectResponse>(request, options);
        }
#else
        internal virtual DeleteProjectResponse DeleteProject(DeleteProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProjectResponseUnmarshaller.Instance;

            return Invoke<DeleteProjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeleteProject">REST API Reference for DeleteProject Operation</seealso>
        public virtual Task<DeleteProjectResponse> DeleteProjectAsync(DeleteProjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProjectResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the delegated administrator for AWS Assurance from your organization. The
        /// account that was the delegated administrator can no longer manage organization-scoped
        /// environments. The management account keeps ownership of any resources that the delegated
        /// administrator created.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeregisterOrganizationDelegatedAdmin service method.</param>
        /// <returns>The response from the DeregisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeregisterOrganizationDelegatedAdmin">REST API Reference for DeregisterOrganizationDelegatedAdmin Operation</seealso>
        public virtual DeregisterOrganizationDelegatedAdminResponse DeregisterOrganizationDelegatedAdmin(DeregisterOrganizationDelegatedAdminRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeregisterOrganizationDelegatedAdminRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeregisterOrganizationDelegatedAdminResponseUnmarshaller.Instance;

            return Invoke<DeregisterOrganizationDelegatedAdminResponse>(request, options);
        }
#else
        internal virtual DeregisterOrganizationDelegatedAdminResponse DeregisterOrganizationDelegatedAdmin(DeregisterOrganizationDelegatedAdminRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeregisterOrganizationDelegatedAdminRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeregisterOrganizationDelegatedAdminResponseUnmarshaller.Instance;

            return Invoke<DeregisterOrganizationDelegatedAdminResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes the delegated administrator for AWS Assurance from your organization. The
        /// account that was the delegated administrator can no longer manage organization-scoped
        /// environments. The management account keeps ownership of any resources that the delegated
        /// administrator created.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeregisterOrganizationDelegatedAdmin service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeregisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DeregisterOrganizationDelegatedAdmin">REST API Reference for DeregisterOrganizationDelegatedAdmin Operation</seealso>
        public virtual Task<DeregisterOrganizationDelegatedAdminResponse> DeregisterOrganizationDelegatedAdminAsync(DeregisterOrganizationDelegatedAdminRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeregisterOrganizationDelegatedAdminRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeregisterOrganizationDelegatedAdminResponseUnmarshaller.Instance;

            return InvokeAsync<DeregisterOrganizationDelegatedAdminResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables a previously enabled framework for a specific project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableFramework service method.</param>
        /// <returns>The response from the DisableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DisableFramework">REST API Reference for DisableFramework Operation</seealso>
        public virtual DisableFrameworkResponse DisableFramework(DisableFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableFrameworkResponseUnmarshaller.Instance;

            return Invoke<DisableFrameworkResponse>(request, options);
        }
#else
        internal virtual DisableFrameworkResponse DisableFramework(DisableFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableFrameworkResponseUnmarshaller.Instance;

            return Invoke<DisableFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables a previously enabled framework for a specific project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/DisableFramework">REST API Reference for DisableFramework Operation</seealso>
        public virtual Task<DisableFrameworkResponse> DisableFrameworkAsync(DisableFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<DisableFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables a compliance framework for a project in a governance environment. AWS Assurance
        /// then assesses the project's resources against the framework's controls.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableFramework service method.</param>
        /// <returns>The response from the EnableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/EnableFramework">REST API Reference for EnableFramework Operation</seealso>
        public virtual EnableFrameworkResponse EnableFramework(EnableFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableFrameworkResponseUnmarshaller.Instance;

            return Invoke<EnableFrameworkResponse>(request, options);
        }
#else
        internal virtual EnableFrameworkResponse EnableFramework(EnableFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableFrameworkResponseUnmarshaller.Instance;

            return Invoke<EnableFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables a compliance framework for a project in a governance environment. AWS Assurance
        /// then assesses the project's resources against the framework's controls.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/EnableFramework">REST API Reference for EnableFramework Operation</seealso>
        public virtual Task<EnableFrameworkResponse> EnableFrameworkAsync(EnableFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<EnableFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the annotation for a specific piece of evidence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAnnotation service method.</param>
        /// <returns>The response from the GetAnnotation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAnnotation">REST API Reference for GetAnnotation Operation</seealso>
        public virtual GetAnnotationResponse GetAnnotation(GetAnnotationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAnnotationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAnnotationResponseUnmarshaller.Instance;

            return Invoke<GetAnnotationResponse>(request, options);
        }
#else
        internal virtual GetAnnotationResponse GetAnnotation(GetAnnotationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAnnotationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAnnotationResponseUnmarshaller.Instance;

            return Invoke<GetAnnotationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the annotation for a specific piece of evidence.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAnnotation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAnnotation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAnnotation">REST API Reference for GetAnnotation Operation</seealso>
        public virtual Task<GetAnnotationResponse> GetAnnotationAsync(GetAnnotationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAnnotationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAnnotationResponseUnmarshaller.Instance;

            return InvokeAsync<GetAnnotationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessment service method.</param>
        /// <returns>The response from the GetAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessment">REST API Reference for GetAssessment Operation</seealso>
        public virtual GetAssessmentResponse GetAssessment(GetAssessmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentResponseUnmarshaller.Instance;

            return Invoke<GetAssessmentResponse>(request, options);
        }
#else
        internal virtual GetAssessmentResponse GetAssessment(GetAssessmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentResponseUnmarshaller.Instance;

            return Invoke<GetAssessmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a single assessment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessment">REST API Reference for GetAssessment Operation</seealso>
        public virtual Task<GetAssessmentResponse> GetAssessmentAsync(GetAssessmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentResponseUnmarshaller.Instance;

            return InvokeAsync<GetAssessmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an assessment report. The export must have the status <c>COMPLETED</c>.
        /// 
        ///  
        /// <para>
        /// A completed report stays available for at least 12 hours after the export starts.
        /// If the report is no longer available, start a new export.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportContent service method.</param>
        /// <returns>The response from the GetAssessmentReportContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportContent">REST API Reference for GetAssessmentReportContent Operation</seealso>
        public virtual GetAssessmentReportContentResponse GetAssessmentReportContent(GetAssessmentReportContentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentReportContentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentReportContentResponseUnmarshaller.Instance;

            return Invoke<GetAssessmentReportContentResponse>(request, options);
        }
#else
        internal virtual GetAssessmentReportContentResponse GetAssessmentReportContent(GetAssessmentReportContentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentReportContentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentReportContentResponseUnmarshaller.Instance;

            return Invoke<GetAssessmentReportContentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an assessment report. The export must have the status <c>COMPLETED</c>.
        /// 
        ///  
        /// <para>
        /// A completed report stays available for at least 12 hours after the export starts.
        /// If the report is no longer available, start a new export.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportContent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAssessmentReportContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportContent">REST API Reference for GetAssessmentReportContent Operation</seealso>
        public virtual Task<GetAssessmentReportContentResponse> GetAssessmentReportContentAsync(GetAssessmentReportContentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentReportContentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentReportContentResponseUnmarshaller.Instance;

            return InvokeAsync<GetAssessmentReportContentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the status of an assessment report export.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportExport service method.</param>
        /// <returns>The response from the GetAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportExport">REST API Reference for GetAssessmentReportExport Operation</seealso>
        public virtual GetAssessmentReportExportResponse GetAssessmentReportExport(GetAssessmentReportExportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentReportExportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentReportExportResponseUnmarshaller.Instance;

            return Invoke<GetAssessmentReportExportResponse>(request, options);
        }
#else
        internal virtual GetAssessmentReportExportResponse GetAssessmentReportExport(GetAssessmentReportExportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentReportExportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentReportExportResponseUnmarshaller.Instance;

            return Invoke<GetAssessmentReportExportResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the status of an assessment report export.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAssessmentReportExport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetAssessmentReportExport">REST API Reference for GetAssessmentReportExport Operation</seealso>
        public virtual Task<GetAssessmentReportExportResponse> GetAssessmentReportExportAsync(GetAssessmentReportExportRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAssessmentReportExportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAssessmentReportExportResponseUnmarshaller.Instance;

            return InvokeAsync<GetAssessmentReportExportResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets messages for a chat session in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChatMessages service method.</param>
        /// <returns>The response from the GetChatMessages service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetChatMessages">REST API Reference for GetChatMessages Operation</seealso>
        public virtual GetChatMessagesResponse GetChatMessages(GetChatMessagesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChatMessagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChatMessagesResponseUnmarshaller.Instance;

            return Invoke<GetChatMessagesResponse>(request, options);
        }
#else
        internal virtual GetChatMessagesResponse GetChatMessages(GetChatMessagesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChatMessagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChatMessagesResponseUnmarshaller.Instance;

            return Invoke<GetChatMessagesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets messages for a chat session in chronological order.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChatMessages service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetChatMessages service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetChatMessages">REST API Reference for GetChatMessages Operation</seealso>
        public virtual Task<GetChatMessagesResponse> GetChatMessagesAsync(GetChatMessagesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChatMessagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChatMessagesResponseUnmarshaller.Instance;

            return InvokeAsync<GetChatMessagesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetComment service method.</param>
        /// <returns>The response from the GetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetComment">REST API Reference for GetComment Operation</seealso>
        public virtual GetCommentResponse GetComment(GetCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCommentResponseUnmarshaller.Instance;

            return Invoke<GetCommentResponse>(request, options);
        }
#else
        internal virtual GetCommentResponse GetComment(GetCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCommentResponseUnmarshaller.Instance;

            return Invoke<GetCommentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a specific comment by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetComment">REST API Reference for GetComment Operation</seealso>
        public virtual Task<GetCommentResponse> GetCommentAsync(GetCommentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCommentResponseUnmarshaller.Instance;

            return InvokeAsync<GetCommentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single leaf control within a framework version, including its title, description,
        /// and requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControl service method.</param>
        /// <returns>The response from the GetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControl">REST API Reference for GetControl Operation</seealso>
        public virtual GetControlResponse GetControl(GetControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlResponseUnmarshaller.Instance;

            return Invoke<GetControlResponse>(request, options);
        }
#else
        internal virtual GetControlResponse GetControl(GetControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlResponseUnmarshaller.Instance;

            return Invoke<GetControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a single leaf control within a framework version, including its title, description,
        /// and requirements.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControl">REST API Reference for GetControl Operation</seealso>
        public virtual Task<GetControlResponse> GetControlAsync(GetControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlResponseUnmarshaller.Instance;

            return InvokeAsync<GetControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single control group's own attributes (title, description, status) within
        /// a framework version. Use ListControls with the group's controlId to retrieve the leaf
        /// controls within it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlGroup service method.</param>
        /// <returns>The response from the GetControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlGroup">REST API Reference for GetControlGroup Operation</seealso>
        public virtual GetControlGroupResponse GetControlGroup(GetControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlGroupResponseUnmarshaller.Instance;

            return Invoke<GetControlGroupResponse>(request, options);
        }
#else
        internal virtual GetControlGroupResponse GetControlGroup(GetControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlGroupResponseUnmarshaller.Instance;

            return Invoke<GetControlGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a single control group's own attributes (title, description, status) within
        /// a framework version. Use ListControls with the group's controlId to retrieve the leaf
        /// controls within it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlGroup">REST API Reference for GetControlGroup Operation</seealso>
        public virtual Task<GetControlGroupResponse> GetControlGroupAsync(GetControlGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlGroupResponseUnmarshaller.Instance;

            return InvokeAsync<GetControlGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the effective compliance status of a control in a project. The status combines
        /// the most recent assessment of the control with the not-applicable decisions that you
        /// declare on the control or its requirements. The framework version must be enabled
        /// in the project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlStatus service method.</param>
        /// <returns>The response from the GetControlStatus service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlStatus">REST API Reference for GetControlStatus Operation</seealso>
        public virtual GetControlStatusResponse GetControlStatus(GetControlStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlStatusResponseUnmarshaller.Instance;

            return Invoke<GetControlStatusResponse>(request, options);
        }
#else
        internal virtual GetControlStatusResponse GetControlStatus(GetControlStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlStatusResponseUnmarshaller.Instance;

            return Invoke<GetControlStatusResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the effective compliance status of a control in a project. The status combines
        /// the most recent assessment of the control with the not-applicable decisions that you
        /// declare on the control or its requirements. The framework version must be enabled
        /// in the project.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetControlStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetControlStatus service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetControlStatus">REST API Reference for GetControlStatus Operation</seealso>
        public virtual Task<GetControlStatusResponse> GetControlStatusAsync(GetControlStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetControlStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetControlStatusResponseUnmarshaller.Instance;

            return InvokeAsync<GetControlStatusResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a governance environment by ARN or domain. Provide exactly one of <c>environmentArn</c>
        /// or <c>domain</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <returns>The response from the GetEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        public virtual GetEnvironmentResponse GetEnvironment(GetEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return Invoke<GetEnvironmentResponse>(request, options);
        }
#else
        internal virtual GetEnvironmentResponse GetEnvironment(GetEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return Invoke<GetEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a governance environment by ARN or domain. Provide exactly one of <c>environmentArn</c>
        /// or <c>domain</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEnvironment">REST API Reference for GetEnvironment Operation</seealso>
        public virtual Task<GetEnvironmentResponse> GetEnvironmentAsync(GetEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves metadata for an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidence service method.</param>
        /// <returns>The response from the GetEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidence">REST API Reference for GetEvidence Operation</seealso>
        public virtual GetEvidenceResponse GetEvidence(GetEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEvidenceResponseUnmarshaller.Instance;

            return Invoke<GetEvidenceResponse>(request, options);
        }
#else
        internal virtual GetEvidenceResponse GetEvidence(GetEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEvidenceResponseUnmarshaller.Instance;

            return Invoke<GetEvidenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves metadata for an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidence">REST API Reference for GetEvidence Operation</seealso>
        public virtual Task<GetEvidenceResponse> GetEvidenceAsync(GetEvidenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEvidenceResponseUnmarshaller.Instance;

            return InvokeAsync<GetEvidenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the content of an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidenceContent service method.</param>
        /// <returns>The response from the GetEvidenceContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.IntegrityException">
        /// The evidence item failed integrity verification. The evidence content might have been
        /// modified or the version might no longer be available. Verify the evidence item and
        /// try your request again.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidenceContent">REST API Reference for GetEvidenceContent Operation</seealso>
        public virtual GetEvidenceContentResponse GetEvidenceContent(GetEvidenceContentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEvidenceContentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEvidenceContentResponseUnmarshaller.Instance;

            return Invoke<GetEvidenceContentResponse>(request, options);
        }
#else
        internal virtual GetEvidenceContentResponse GetEvidenceContent(GetEvidenceContentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEvidenceContentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEvidenceContentResponseUnmarshaller.Instance;

            return Invoke<GetEvidenceContentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the content of an evidence item.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEvidenceContent service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEvidenceContent service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.IntegrityException">
        /// The evidence item failed integrity verification. The evidence content might have been
        /// modified or the version might no longer be available. Verify the evidence item and
        /// try your request again.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetEvidenceContent">REST API Reference for GetEvidenceContent Operation</seealso>
        public virtual Task<GetEvidenceContentResponse> GetEvidenceContentAsync(GetEvidenceContentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEvidenceContentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEvidenceContentResponseUnmarshaller.Instance;

            return InvokeAsync<GetEvidenceContentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a framework resource by type and key fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFramework service method.</param>
        /// <returns>The response from the GetFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetFramework">REST API Reference for GetFramework Operation</seealso>
        public virtual GetFrameworkResponse GetFramework(GetFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFrameworkResponseUnmarshaller.Instance;

            return Invoke<GetFrameworkResponse>(request, options);
        }
#else
        internal virtual GetFrameworkResponse GetFramework(GetFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFrameworkResponseUnmarshaller.Instance;

            return Invoke<GetFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a framework resource by type and key fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetFramework">REST API Reference for GetFramework Operation</seealso>
        public virtual Task<GetFrameworkResponse> GetFrameworkAsync(GetFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<GetFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a single invitation, identified by <c>environmentArn</c> and <c>inviteeAccountId</c>.
        /// You can call this operation from the account that owns the environment or from the
        /// invited account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvitation service method.</param>
        /// <returns>The response from the GetInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetInvitation">REST API Reference for GetInvitation Operation</seealso>
        public virtual GetInvitationResponse GetInvitation(GetInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvitationResponseUnmarshaller.Instance;

            return Invoke<GetInvitationResponse>(request, options);
        }
#else
        internal virtual GetInvitationResponse GetInvitation(GetInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvitationResponseUnmarshaller.Instance;

            return Invoke<GetInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a single invitation, identified by <c>environmentArn</c> and <c>inviteeAccountId</c>.
        /// You can call this operation from the account that owns the environment or from the
        /// invited account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetInvitation">REST API Reference for GetInvitation Operation</seealso>
        public virtual Task<GetInvitationResponse> GetInvitationAsync(GetInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<GetInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a permission set by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPermissionSet service method.</param>
        /// <returns>The response from the GetPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetPermissionSet">REST API Reference for GetPermissionSet Operation</seealso>
        public virtual GetPermissionSetResponse GetPermissionSet(GetPermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPermissionSetResponseUnmarshaller.Instance;

            return Invoke<GetPermissionSetResponse>(request, options);
        }
#else
        internal virtual GetPermissionSetResponse GetPermissionSet(GetPermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPermissionSetResponseUnmarshaller.Instance;

            return Invoke<GetPermissionSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a permission set by ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetPermissionSet">REST API Reference for GetPermissionSet Operation</seealso>
        public virtual Task<GetPermissionSetResponse> GetPermissionSetAsync(GetPermissionSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPermissionSetResponseUnmarshaller.Instance;

            return InvokeAsync<GetPermissionSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProject service method.</param>
        /// <returns>The response from the GetProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetProject">REST API Reference for GetProject Operation</seealso>
        public virtual GetProjectResponse GetProject(GetProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProjectResponseUnmarshaller.Instance;

            return Invoke<GetProjectResponse>(request, options);
        }
#else
        internal virtual GetProjectResponse GetProject(GetProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProjectResponseUnmarshaller.Instance;

            return Invoke<GetProjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a project and all its associated resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetProject">REST API Reference for GetProject Operation</seealso>
        public virtual Task<GetProjectResponse> GetProjectAsync(GetProjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProjectResponseUnmarshaller.Instance;

            return InvokeAsync<GetProjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the status of a query that <c>StartResourceActivitiesQuery</c> started, and one
        /// page of its results. To get the next page, pass the <c>nextToken</c> value from the
        /// response in your next request.
        /// 
        ///  
        /// <para>
        /// Call this operation until <c>status</c> is <c>COMPLETE</c>, <c>FAILED</c>, or <c>EXPIRED</c>.
        /// The response includes results and a pagination token only when <c>status</c> is <c>COMPLETE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceActivitiesQueryResults service method.</param>
        /// <returns>The response from the GetResourceActivitiesQueryResults service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetResourceActivitiesQueryResults">REST API Reference for GetResourceActivitiesQueryResults Operation</seealso>
        public virtual GetResourceActivitiesQueryResultsResponse GetResourceActivitiesQueryResults(GetResourceActivitiesQueryResultsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceActivitiesQueryResultsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceActivitiesQueryResultsResponseUnmarshaller.Instance;

            return Invoke<GetResourceActivitiesQueryResultsResponse>(request, options);
        }
#else
        internal virtual GetResourceActivitiesQueryResultsResponse GetResourceActivitiesQueryResults(GetResourceActivitiesQueryResultsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceActivitiesQueryResultsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceActivitiesQueryResultsResponseUnmarshaller.Instance;

            return Invoke<GetResourceActivitiesQueryResultsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the status of a query that <c>StartResourceActivitiesQuery</c> started, and one
        /// page of its results. To get the next page, pass the <c>nextToken</c> value from the
        /// response in your next request.
        /// 
        ///  
        /// <para>
        /// Call this operation until <c>status</c> is <c>COMPLETE</c>, <c>FAILED</c>, or <c>EXPIRED</c>.
        /// The response includes results and a pagination token only when <c>status</c> is <c>COMPLETE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourceActivitiesQueryResults service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourceActivitiesQueryResults service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetResourceActivitiesQueryResults">REST API Reference for GetResourceActivitiesQueryResults Operation</seealso>
        public virtual Task<GetResourceActivitiesQueryResultsResponse> GetResourceActivitiesQueryResultsAsync(GetResourceActivitiesQueryResultsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourceActivitiesQueryResultsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourceActivitiesQueryResultsResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourceActivitiesQueryResultsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a specific task by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <returns>The response from the GetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        public virtual GetTaskResponse GetTask(GetTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTaskResponseUnmarshaller.Instance;

            return Invoke<GetTaskResponse>(request, options);
        }
#else
        internal virtual GetTaskResponse GetTask(GetTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTaskResponseUnmarshaller.Instance;

            return Invoke<GetTaskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a specific task by its identifying fields.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/GetTask">REST API Reference for GetTask Operation</seealso>
        public virtual Task<GetTaskResponse> GetTaskAsync(GetTaskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTaskResponseUnmarshaller.Instance;

            return InvokeAsync<GetTaskResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the annotations on one assessment, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentAnnotations service method.</param>
        /// <returns>The response from the ListAssessmentAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentAnnotations">REST API Reference for ListAssessmentAnnotations Operation</seealso>
        public virtual ListAssessmentAnnotationsResponse ListAssessmentAnnotations(ListAssessmentAnnotationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentAnnotationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentAnnotationsResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentAnnotationsResponse>(request, options);
        }
#else
        internal virtual ListAssessmentAnnotationsResponse ListAssessmentAnnotations(ListAssessmentAnnotationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentAnnotationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentAnnotationsResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentAnnotationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the annotations on one assessment, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentAnnotations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessmentAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentAnnotations">REST API Reference for ListAssessmentAnnotations Operation</seealso>
        public virtual Task<ListAssessmentAnnotationsResponse> ListAssessmentAnnotationsAsync(ListAssessmentAnnotationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentAnnotationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentAnnotationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssessmentAnnotationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists assessment journal records, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentJournalRecords service method.</param>
        /// <returns>The response from the ListAssessmentJournalRecords service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentJournalRecords">REST API Reference for ListAssessmentJournalRecords Operation</seealso>
        public virtual ListAssessmentJournalRecordsResponse ListAssessmentJournalRecords(ListAssessmentJournalRecordsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentJournalRecordsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentJournalRecordsResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentJournalRecordsResponse>(request, options);
        }
#else
        internal virtual ListAssessmentJournalRecordsResponse ListAssessmentJournalRecords(ListAssessmentJournalRecordsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentJournalRecordsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentJournalRecordsResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentJournalRecordsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists assessment journal records, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentJournalRecords service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessmentJournalRecords service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentJournalRecords">REST API Reference for ListAssessmentJournalRecords Operation</seealso>
        public virtual Task<ListAssessmentJournalRecordsResponse> ListAssessmentJournalRecordsAsync(ListAssessmentJournalRecordsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentJournalRecordsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentJournalRecordsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssessmentJournalRecordsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the compliance score of a framework in a project over a time range. You can
        /// narrow the score to one control, one resource, or one control on one resource. You
        /// can also get one score per control for a resource.
        /// 
        ///  
        /// <para>
        /// The operation returns either the current score or a history of scores, depending on
        /// whether you specify a time range.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Current score. If you don't specify <c>startTime</c> or <c>endTime</c>, and you use
        /// the default <c>LAST</c> statistic, the operation returns the most recent score as
        /// a single data point. Its <c>timestamp</c> is the time of the assessment that produced
        /// the score. This option isn't available when you get one score per control.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// History. If you specify <c>startTime</c>, <c>endTime</c>, or both, or you specify
        /// the <c>MAX</c>, <c>MIN</c>, or <c>AVG</c> statistic, the operation divides the time
        /// range into buckets of one hour or one day (set by <c>period</c>). It returns one data
        /// point for each bucket that has a score, newest first. Buckets with no score are left
        /// out, so match each data point to its bucket by <c>timestamp</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Specify times in UTC. The time range includes <c>startTime</c> and excludes <c>endTime</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentOutcomes service method.</param>
        /// <returns>The response from the ListAssessmentOutcomes service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentOutcomes">REST API Reference for ListAssessmentOutcomes Operation</seealso>
        public virtual ListAssessmentOutcomesResponse ListAssessmentOutcomes(ListAssessmentOutcomesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentOutcomesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentOutcomesResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentOutcomesResponse>(request, options);
        }
#else
        internal virtual ListAssessmentOutcomesResponse ListAssessmentOutcomes(ListAssessmentOutcomesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentOutcomesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentOutcomesResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentOutcomesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the compliance score of a framework in a project over a time range. You can
        /// narrow the score to one control, one resource, or one control on one resource. You
        /// can also get one score per control for a resource.
        /// 
        ///  
        /// <para>
        /// The operation returns either the current score or a history of scores, depending on
        /// whether you specify a time range.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Current score. If you don't specify <c>startTime</c> or <c>endTime</c>, and you use
        /// the default <c>LAST</c> statistic, the operation returns the most recent score as
        /// a single data point. Its <c>timestamp</c> is the time of the assessment that produced
        /// the score. This option isn't available when you get one score per control.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// History. If you specify <c>startTime</c>, <c>endTime</c>, or both, or you specify
        /// the <c>MAX</c>, <c>MIN</c>, or <c>AVG</c> statistic, the operation divides the time
        /// range into buckets of one hour or one day (set by <c>period</c>). It returns one data
        /// point for each bucket that has a score, newest first. Buckets with no score are left
        /// out, so match each data point to its bucket by <c>timestamp</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Specify times in UTC. The time range includes <c>startTime</c> and excludes <c>endTime</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessmentOutcomes service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessmentOutcomes service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessmentOutcomes">REST API Reference for ListAssessmentOutcomes Operation</seealso>
        public virtual Task<ListAssessmentOutcomesResponse> ListAssessmentOutcomesAsync(ListAssessmentOutcomesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentOutcomesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentOutcomesResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssessmentOutcomesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists assessments, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessments service method.</param>
        /// <returns>The response from the ListAssessments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessments">REST API Reference for ListAssessments Operation</seealso>
        public virtual ListAssessmentsResponse ListAssessments(ListAssessmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentsResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentsResponse>(request, options);
        }
#else
        internal virtual ListAssessmentsResponse ListAssessments(ListAssessmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentsResponseUnmarshaller.Instance;

            return Invoke<ListAssessmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists assessments, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAssessments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAssessments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListAssessments">REST API Reference for ListAssessments Operation</seealso>
        public virtual Task<ListAssessmentsResponse> ListAssessmentsAsync(ListAssessmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAssessmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAssessmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAssessmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists chat sessions for you in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChatSessions service method.</param>
        /// <returns>The response from the ListChatSessions service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListChatSessions">REST API Reference for ListChatSessions Operation</seealso>
        public virtual ListChatSessionsResponse ListChatSessions(ListChatSessionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChatSessionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChatSessionsResponseUnmarshaller.Instance;

            return Invoke<ListChatSessionsResponse>(request, options);
        }
#else
        internal virtual ListChatSessionsResponse ListChatSessions(ListChatSessionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChatSessionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChatSessionsResponseUnmarshaller.Instance;

            return Invoke<ListChatSessionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists chat sessions for you in a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListChatSessions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListChatSessions service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListChatSessions">REST API Reference for ListChatSessions Operation</seealso>
        public virtual Task<ListChatSessionsResponse> ListChatSessionsAsync(ListChatSessionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListChatSessionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListChatSessionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListChatSessionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the comments on a specific control, optionally narrowed to a task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListComments service method.</param>
        /// <returns>The response from the ListComments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListComments">REST API Reference for ListComments Operation</seealso>
        public virtual ListCommentsResponse ListComments(ListCommentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCommentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCommentsResponseUnmarshaller.Instance;

            return Invoke<ListCommentsResponse>(request, options);
        }
#else
        internal virtual ListCommentsResponse ListComments(ListCommentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCommentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCommentsResponseUnmarshaller.Instance;

            return Invoke<ListCommentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the comments on a specific control, optionally narrowed to a task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListComments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListComments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListComments">REST API Reference for ListComments Operation</seealso>
        public virtual Task<ListCommentsResponse> ListCommentsAsync(ListCommentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCommentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCommentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCommentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the items that a connection can access, one level at a time, to help you find
        /// a document without knowing its URL. The list contains only items that the connection
        /// is authorized to access. If more results are available, the response includes <c>nextToken</c>.
        /// To get the next page, call this operation again with that token.
        /// 
        ///  
        /// <para>
        /// To list the top level, omit <c>parentId</c>. To list the contents of an item, such
        /// as a repository, site, library, or folder, specify its <c>id</c>. You can't list the
        /// contents of a <c>FILE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectionItems service method.</param>
        /// <returns>The response from the ListConnectionItems service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListConnectionItems">REST API Reference for ListConnectionItems Operation</seealso>
        public virtual ListConnectionItemsResponse ListConnectionItems(ListConnectionItemsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectionItemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectionItemsResponseUnmarshaller.Instance;

            return Invoke<ListConnectionItemsResponse>(request, options);
        }
#else
        internal virtual ListConnectionItemsResponse ListConnectionItems(ListConnectionItemsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectionItemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectionItemsResponseUnmarshaller.Instance;

            return Invoke<ListConnectionItemsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the items that a connection can access, one level at a time, to help you find
        /// a document without knowing its URL. The list contains only items that the connection
        /// is authorized to access. If more results are available, the response includes <c>nextToken</c>.
        /// To get the next page, call this operation again with that token.
        /// 
        ///  
        /// <para>
        /// To list the top level, omit <c>parentId</c>. To list the contents of an item, such
        /// as a repository, site, library, or folder, specify its <c>id</c>. You can't list the
        /// contents of a <c>FILE</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectionItems service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConnectionItems service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListConnectionItems">REST API Reference for ListConnectionItems Operation</seealso>
        public virtual Task<ListConnectionItemsResponse> ListConnectionItemsAsync(ListConnectionItemsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectionItemsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectionItemsResponseUnmarshaller.Instance;

            return InvokeAsync<ListConnectionItemsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the control groups in a framework version. Each entry is a summary without the
        /// group's child controls. To get the controls in a group, call <c>ListControls</c> with
        /// the group's <c>controlId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlGroups service method.</param>
        /// <returns>The response from the ListControlGroups service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlGroups">REST API Reference for ListControlGroups Operation</seealso>
        public virtual ListControlGroupsResponse ListControlGroups(ListControlGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlGroupsResponseUnmarshaller.Instance;

            return Invoke<ListControlGroupsResponse>(request, options);
        }
#else
        internal virtual ListControlGroupsResponse ListControlGroups(ListControlGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlGroupsResponseUnmarshaller.Instance;

            return Invoke<ListControlGroupsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the control groups in a framework version. Each entry is a summary without the
        /// group's child controls. To get the controls in a group, call <c>ListControls</c> with
        /// the group's <c>controlId</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListControlGroups service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlGroups">REST API Reference for ListControlGroups Operation</seealso>
        public virtual Task<ListControlGroupsResponse> ListControlGroupsAsync(ListControlGroupsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlGroupsResponseUnmarshaller.Instance;

            return InvokeAsync<ListControlGroupsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the resources that are in scope for the automated evaluation of a control. If
        /// no resource types apply to the control, the list is empty.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlResources service method.</param>
        /// <returns>The response from the ListControlResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlResources">REST API Reference for ListControlResources Operation</seealso>
        public virtual ListControlResourcesResponse ListControlResources(ListControlResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlResourcesResponseUnmarshaller.Instance;

            return Invoke<ListControlResourcesResponse>(request, options);
        }
#else
        internal virtual ListControlResourcesResponse ListControlResources(ListControlResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlResourcesResponseUnmarshaller.Instance;

            return Invoke<ListControlResourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the resources that are in scope for the automated evaluation of a control. If
        /// no resource types apply to the control, the list is empty.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControlResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListControlResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControlResources">REST API Reference for ListControlResources Operation</seealso>
        public virtual Task<ListControlResourcesResponse> ListControlResourcesAsync(ListControlResourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlResourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListControlResourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the leaf controls within a single control group in a framework version. Supports
        /// pagination through maxResults and nextToken.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControls service method.</param>
        /// <returns>The response from the ListControls service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControls">REST API Reference for ListControls Operation</seealso>
        public virtual ListControlsResponse ListControls(ListControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlsResponseUnmarshaller.Instance;

            return Invoke<ListControlsResponse>(request, options);
        }
#else
        internal virtual ListControlsResponse ListControls(ListControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlsResponseUnmarshaller.Instance;

            return Invoke<ListControlsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the leaf controls within a single control group in a framework version. Supports
        /// pagination through maxResults and nextToken.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListControls service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListControls service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListControls">REST API Reference for ListControls Operation</seealso>
        public virtual Task<ListControlsResponse> ListControlsAsync(ListControlsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListControlsResponseUnmarshaller.Instance;

            return InvokeAsync<ListControlsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the resources that are in scope for an environment or project. Results are paginated.
        /// If more results are available, use the <c>nextToken</c> value returned in the response
        /// to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDiscoveredResources service method.</param>
        /// <returns>The response from the ListDiscoveredResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListDiscoveredResources">REST API Reference for ListDiscoveredResources Operation</seealso>
        public virtual ListDiscoveredResourcesResponse ListDiscoveredResources(ListDiscoveredResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDiscoveredResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDiscoveredResourcesResponseUnmarshaller.Instance;

            return Invoke<ListDiscoveredResourcesResponse>(request, options);
        }
#else
        internal virtual ListDiscoveredResourcesResponse ListDiscoveredResources(ListDiscoveredResourcesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDiscoveredResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDiscoveredResourcesResponseUnmarshaller.Instance;

            return Invoke<ListDiscoveredResourcesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the resources that are in scope for an environment or project. Results are paginated.
        /// If more results are available, use the <c>nextToken</c> value returned in the response
        /// to retrieve the next page.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDiscoveredResources service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDiscoveredResources service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListDiscoveredResources">REST API Reference for ListDiscoveredResources Operation</seealso>
        public virtual Task<ListDiscoveredResourcesResponse> ListDiscoveredResourcesAsync(ListDiscoveredResourcesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDiscoveredResourcesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDiscoveredResourcesResponseUnmarshaller.Instance;

            return InvokeAsync<ListDiscoveredResourcesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the frameworks enabled in a governance environment, optionally narrowed by <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnabledFrameworks service method.</param>
        /// <returns>The response from the ListEnabledFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnabledFrameworks">REST API Reference for ListEnabledFrameworks Operation</seealso>
        public virtual ListEnabledFrameworksResponse ListEnabledFrameworks(ListEnabledFrameworksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnabledFrameworksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnabledFrameworksResponseUnmarshaller.Instance;

            return Invoke<ListEnabledFrameworksResponse>(request, options);
        }
#else
        internal virtual ListEnabledFrameworksResponse ListEnabledFrameworks(ListEnabledFrameworksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnabledFrameworksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnabledFrameworksResponseUnmarshaller.Instance;

            return Invoke<ListEnabledFrameworksResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the frameworks enabled in a governance environment, optionally narrowed by <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnabledFrameworks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnabledFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnabledFrameworks">REST API Reference for ListEnabledFrameworks Operation</seealso>
        public virtual Task<ListEnabledFrameworksResponse> ListEnabledFrameworksAsync(ListEnabledFrameworksRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnabledFrameworksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnabledFrameworksResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnabledFrameworksResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the connections for a governance environment. To return only some connections,
        /// specify <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironmentConnections service method.</param>
        /// <returns>The response from the ListEnvironmentConnections service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironmentConnections">REST API Reference for ListEnvironmentConnections Operation</seealso>
        public virtual ListEnvironmentConnectionsResponse ListEnvironmentConnections(ListEnvironmentConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentConnectionsResponse>(request, options);
        }
#else
        internal virtual ListEnvironmentConnectionsResponse ListEnvironmentConnections(ListEnvironmentConnectionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentConnectionsResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentConnectionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the connections for a governance environment. To return only some connections,
        /// specify <c>filters</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironmentConnections service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironmentConnections service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironmentConnections">REST API Reference for ListEnvironmentConnections Operation</seealso>
        public virtual Task<ListEnvironmentConnectionsResponse> ListEnvironmentConnectionsAsync(ListEnvironmentConnectionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentConnectionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentConnectionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnvironmentConnectionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists your governance environments. If more results are available, the response includes
        /// a <c>nextToken</c> value. To get the next page, pass that value in your next request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <returns>The response from the ListEnvironments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        public virtual ListEnvironmentsResponse ListEnvironments(ListEnvironmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentsResponse>(request, options);
        }
#else
        internal virtual ListEnvironmentsResponse ListEnvironments(ListEnvironmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return Invoke<ListEnvironmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists your governance environments. If more results are available, the response includes
        /// a <c>nextToken</c> value. To get the next page, pass that value in your next request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnvironments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnvironments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEnvironments">REST API Reference for ListEnvironments Operation</seealso>
        public virtual Task<ListEnvironmentsResponse> ListEnvironmentsAsync(ListEnvironmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnvironmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnvironmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnvironmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists evidence items (paginated).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidence service method.</param>
        /// <returns>The response from the ListEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidence">REST API Reference for ListEvidence Operation</seealso>
        public virtual ListEvidenceResponse ListEvidence(ListEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEvidenceResponseUnmarshaller.Instance;

            return Invoke<ListEvidenceResponse>(request, options);
        }
#else
        internal virtual ListEvidenceResponse ListEvidence(ListEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEvidenceResponseUnmarshaller.Instance;

            return Invoke<ListEvidenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists evidence items (paginated).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidence">REST API Reference for ListEvidence Operation</seealso>
        public virtual Task<ListEvidenceResponse> ListEvidenceAsync(ListEvidenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEvidenceResponseUnmarshaller.Instance;

            return InvokeAsync<ListEvidenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the annotations on one version of a piece of evidence within a project, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidenceAnnotations service method.</param>
        /// <returns>The response from the ListEvidenceAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidenceAnnotations">REST API Reference for ListEvidenceAnnotations Operation</seealso>
        public virtual ListEvidenceAnnotationsResponse ListEvidenceAnnotations(ListEvidenceAnnotationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEvidenceAnnotationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEvidenceAnnotationsResponseUnmarshaller.Instance;

            return Invoke<ListEvidenceAnnotationsResponse>(request, options);
        }
#else
        internal virtual ListEvidenceAnnotationsResponse ListEvidenceAnnotations(ListEvidenceAnnotationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEvidenceAnnotationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEvidenceAnnotationsResponseUnmarshaller.Instance;

            return Invoke<ListEvidenceAnnotationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the annotations on one version of a piece of evidence within a project, paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEvidenceAnnotations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEvidenceAnnotations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListEvidenceAnnotations">REST API Reference for ListEvidenceAnnotations Operation</seealso>
        public virtual Task<ListEvidenceAnnotationsResponse> ListEvidenceAnnotationsAsync(ListEvidenceAnnotationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEvidenceAnnotationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEvidenceAnnotationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListEvidenceAnnotationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists frameworks by type, with optional pagination. When <c>type</c> is omitted, the
        /// operation returns both MANAGED and CUSTOM frameworks.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFrameworks service method.</param>
        /// <returns>The response from the ListFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListFrameworks">REST API Reference for ListFrameworks Operation</seealso>
        public virtual ListFrameworksResponse ListFrameworks(ListFrameworksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFrameworksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFrameworksResponseUnmarshaller.Instance;

            return Invoke<ListFrameworksResponse>(request, options);
        }
#else
        internal virtual ListFrameworksResponse ListFrameworks(ListFrameworksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFrameworksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFrameworksResponseUnmarshaller.Instance;

            return Invoke<ListFrameworksResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists frameworks by type, with optional pagination. When <c>type</c> is omitted, the
        /// operation returns both MANAGED and CUSTOM frameworks.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFrameworks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFrameworks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListFrameworks">REST API Reference for ListFrameworks Operation</seealso>
        public virtual Task<ListFrameworksResponse> ListFrameworksAsync(ListFrameworksRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFrameworksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFrameworksResponseUnmarshaller.Instance;

            return InvokeAsync<ListFrameworksResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the invitations addressed to your account, across all environments. This operation
        /// returns only the invitations sent to you. You can optionally filter by status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInboundInvitations service method.</param>
        /// <returns>The response from the ListInboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListInboundInvitations">REST API Reference for ListInboundInvitations Operation</seealso>
        public virtual ListInboundInvitationsResponse ListInboundInvitations(ListInboundInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInboundInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInboundInvitationsResponseUnmarshaller.Instance;

            return Invoke<ListInboundInvitationsResponse>(request, options);
        }
#else
        internal virtual ListInboundInvitationsResponse ListInboundInvitations(ListInboundInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInboundInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInboundInvitationsResponseUnmarshaller.Instance;

            return Invoke<ListInboundInvitationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the invitations addressed to your account, across all environments. This operation
        /// returns only the invitations sent to you. You can optionally filter by status.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInboundInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListInboundInvitations">REST API Reference for ListInboundInvitations Operation</seealso>
        public virtual Task<ListInboundInvitationsResponse> ListInboundInvitationsAsync(ListInboundInvitationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInboundInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInboundInvitationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListInboundInvitationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the invitations that you extended from an environment you own. Supports pagination
        /// and an optional status filter.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOutboundInvitations service method.</param>
        /// <returns>The response from the ListOutboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListOutboundInvitations">REST API Reference for ListOutboundInvitations Operation</seealso>
        public virtual ListOutboundInvitationsResponse ListOutboundInvitations(ListOutboundInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOutboundInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOutboundInvitationsResponseUnmarshaller.Instance;

            return Invoke<ListOutboundInvitationsResponse>(request, options);
        }
#else
        internal virtual ListOutboundInvitationsResponse ListOutboundInvitations(ListOutboundInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOutboundInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOutboundInvitationsResponseUnmarshaller.Instance;

            return Invoke<ListOutboundInvitationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the invitations that you extended from an environment you own. Supports pagination
        /// and an optional status filter.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOutboundInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOutboundInvitations service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListOutboundInvitations">REST API Reference for ListOutboundInvitations Operation</seealso>
        public virtual Task<ListOutboundInvitationsResponse> ListOutboundInvitationsAsync(ListOutboundInvitationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOutboundInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOutboundInvitationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListOutboundInvitationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists permission set assignments for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSetAssignments service method.</param>
        /// <returns>The response from the ListPermissionSetAssignments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSetAssignments">REST API Reference for ListPermissionSetAssignments Operation</seealso>
        public virtual ListPermissionSetAssignmentsResponse ListPermissionSetAssignments(ListPermissionSetAssignmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionSetAssignmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionSetAssignmentsResponseUnmarshaller.Instance;

            return Invoke<ListPermissionSetAssignmentsResponse>(request, options);
        }
#else
        internal virtual ListPermissionSetAssignmentsResponse ListPermissionSetAssignments(ListPermissionSetAssignmentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionSetAssignmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionSetAssignmentsResponseUnmarshaller.Instance;

            return Invoke<ListPermissionSetAssignmentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists permission set assignments for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSetAssignments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPermissionSetAssignments service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSetAssignments">REST API Reference for ListPermissionSetAssignments Operation</seealso>
        public virtual Task<ListPermissionSetAssignmentsResponse> ListPermissionSetAssignmentsAsync(ListPermissionSetAssignmentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionSetAssignmentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionSetAssignmentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPermissionSetAssignmentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists permission sets for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSets service method.</param>
        /// <returns>The response from the ListPermissionSets service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSets">REST API Reference for ListPermissionSets Operation</seealso>
        public virtual ListPermissionSetsResponse ListPermissionSets(ListPermissionSetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionSetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionSetsResponseUnmarshaller.Instance;

            return Invoke<ListPermissionSetsResponse>(request, options);
        }
#else
        internal virtual ListPermissionSetsResponse ListPermissionSets(ListPermissionSetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionSetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionSetsResponseUnmarshaller.Instance;

            return Invoke<ListPermissionSetsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists permission sets for an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissionSets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPermissionSets service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListPermissionSets">REST API Reference for ListPermissionSets Operation</seealso>
        public virtual Task<ListPermissionSetsResponse> ListPermissionSetsAsync(ListPermissionSetsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionSetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionSetsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPermissionSetsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all projects within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProjects service method.</param>
        /// <returns>The response from the ListProjects service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListProjects">REST API Reference for ListProjects Operation</seealso>
        public virtual ListProjectsResponse ListProjects(ListProjectsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProjectsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProjectsResponseUnmarshaller.Instance;

            return Invoke<ListProjectsResponse>(request, options);
        }
#else
        internal virtual ListProjectsResponse ListProjects(ListProjectsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProjectsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProjectsResponseUnmarshaller.Instance;

            return Invoke<ListProjectsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists all projects within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProjects service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProjects service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListProjects">REST API Reference for ListProjects Operation</seealso>
        public virtual Task<ListProjectsResponse> ListProjectsAsync(ListProjectsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProjectsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProjectsResponseUnmarshaller.Instance;

            return InvokeAsync<ListProjectsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Lists tags for a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists task history across assessments for a given task, ordered by most recent first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTaskHistory service method.</param>
        /// <returns>The response from the ListTaskHistory service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTaskHistory">REST API Reference for ListTaskHistory Operation</seealso>
        public virtual ListTaskHistoryResponse ListTaskHistory(ListTaskHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTaskHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTaskHistoryResponseUnmarshaller.Instance;

            return Invoke<ListTaskHistoryResponse>(request, options);
        }
#else
        internal virtual ListTaskHistoryResponse ListTaskHistory(ListTaskHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTaskHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTaskHistoryResponseUnmarshaller.Instance;

            return Invoke<ListTaskHistoryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists task history across assessments for a given task, ordered by most recent first.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTaskHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTaskHistory service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTaskHistory">REST API Reference for ListTaskHistory Operation</seealso>
        public virtual Task<ListTaskHistoryResponse> ListTaskHistoryAsync(ListTaskHistoryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTaskHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTaskHistoryResponseUnmarshaller.Instance;

            return InvokeAsync<ListTaskHistoryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all tasks within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <returns>The response from the ListTasks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        public virtual ListTasksResponse ListTasks(ListTasksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTasksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTasksResponseUnmarshaller.Instance;

            return Invoke<ListTasksResponse>(request, options);
        }
#else
        internal virtual ListTasksResponse ListTasks(ListTasksRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTasksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTasksResponseUnmarshaller.Instance;

            return Invoke<ListTasksResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists all tasks within a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTasks service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTasks service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/ListTasks">REST API Reference for ListTasks Operation</seealso>
        public virtual Task<ListTasksResponse> ListTasksAsync(ListTasksRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTasksRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTasksResponseUnmarshaller.Instance;

            return InvokeAsync<ListTasksResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Publishes a custom framework, transitioning its status from PENDING to ACTIVE. You
        /// can enable only ACTIVE frameworks on an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishFramework service method.</param>
        /// <returns>The response from the PublishFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PublishFramework">REST API Reference for PublishFramework Operation</seealso>
        public virtual PublishFrameworkResponse PublishFramework(PublishFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PublishFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PublishFrameworkResponseUnmarshaller.Instance;

            return Invoke<PublishFrameworkResponse>(request, options);
        }
#else
        internal virtual PublishFrameworkResponse PublishFramework(PublishFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PublishFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PublishFrameworkResponseUnmarshaller.Instance;

            return Invoke<PublishFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Publishes a custom framework, transitioning its status from PENDING to ACTIVE. You
        /// can enable only ACTIVE frameworks on an environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PublishFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PublishFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PublishFramework">REST API Reference for PublishFramework Operation</seealso>
        public virtual Task<PublishFrameworkResponse> PublishFrameworkAsync(PublishFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PublishFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PublishFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<PublishFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Marks a control, or one of its requirements, as not applicable to a project, or makes
        /// it applicable again. The decision applies only to the specified project and framework
        /// version, which must be enabled in the project.
        /// 
        ///  <note> 
        /// <para>
        /// Marking a control or requirement not applicable cancels its open remediation tasks.
        /// Making it applicable again doesn't reopen them.
        /// </para>
        ///  </note> 
        /// <para>
        /// If another request changes the same control at the same time, you receive a <c>ConflictException</c>.
        /// Call <c>GetControlStatus</c> before you retry.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutControlStatusOverride service method.</param>
        /// <returns>The response from the PutControlStatusOverride service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutControlStatusOverride">REST API Reference for PutControlStatusOverride Operation</seealso>
        public virtual PutControlStatusOverrideResponse PutControlStatusOverride(PutControlStatusOverrideRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutControlStatusOverrideRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutControlStatusOverrideResponseUnmarshaller.Instance;

            return Invoke<PutControlStatusOverrideResponse>(request, options);
        }
#else
        internal virtual PutControlStatusOverrideResponse PutControlStatusOverride(PutControlStatusOverrideRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutControlStatusOverrideRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutControlStatusOverrideResponseUnmarshaller.Instance;

            return Invoke<PutControlStatusOverrideResponse>(request, options);
        }
#endif

        /// <summary>
        /// Marks a control, or one of its requirements, as not applicable to a project, or makes
        /// it applicable again. The decision applies only to the specified project and framework
        /// version, which must be enabled in the project.
        /// 
        ///  <note> 
        /// <para>
        /// Marking a control or requirement not applicable cancels its open remediation tasks.
        /// Making it applicable again doesn't reopen them.
        /// </para>
        ///  </note> 
        /// <para>
        /// If another request changes the same control at the same time, you receive a <c>ConflictException</c>.
        /// Call <c>GetControlStatus</c> before you retry.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutControlStatusOverride service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutControlStatusOverride service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutControlStatusOverride">REST API Reference for PutControlStatusOverride Operation</seealso>
        public virtual Task<PutControlStatusOverrideResponse> PutControlStatusOverrideAsync(PutControlStatusOverrideRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutControlStatusOverrideRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutControlStatusOverrideResponseUnmarshaller.Instance;

            return InvokeAsync<PutControlStatusOverrideResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds evidence to support a compliance assessment. To add a new version of existing
        /// evidence, specify <c>evidenceId</c>.
        /// 
        ///  
        /// <para>
        /// Provide either the file content in <c>content</c> or a link to the document in <c>reference</c>,
        /// but not both.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvidence service method.</param>
        /// <returns>The response from the PutEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutEvidence">REST API Reference for PutEvidence Operation</seealso>
        public virtual PutEvidenceResponse PutEvidence(PutEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEvidenceResponseUnmarshaller.Instance;

            return Invoke<PutEvidenceResponse>(request, options);
        }
#else
        internal virtual PutEvidenceResponse PutEvidence(PutEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEvidenceResponseUnmarshaller.Instance;

            return Invoke<PutEvidenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds evidence to support a compliance assessment. To add a new version of existing
        /// evidence, specify <c>evidenceId</c>.
        /// 
        ///  
        /// <para>
        /// Provide either the file content in <c>content</c> or a link to the document in <c>reference</c>,
        /// but not both.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/PutEvidence">REST API Reference for PutEvidence Operation</seealso>
        public virtual Task<PutEvidenceResponse> PutEvidenceAsync(PutEvidenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutEvidenceResponseUnmarshaller.Instance;

            return InvokeAsync<PutEvidenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Registers a member account of your organization as the delegated administrator for
        /// AWS Assurance. The delegated administrator can then manage organization-scoped environments
        /// together with the management account.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RegisterOrganizationDelegatedAdmin service method.</param>
        /// <returns>The response from the RegisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RegisterOrganizationDelegatedAdmin">REST API Reference for RegisterOrganizationDelegatedAdmin Operation</seealso>
        public virtual RegisterOrganizationDelegatedAdminResponse RegisterOrganizationDelegatedAdmin(RegisterOrganizationDelegatedAdminRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RegisterOrganizationDelegatedAdminRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RegisterOrganizationDelegatedAdminResponseUnmarshaller.Instance;

            return Invoke<RegisterOrganizationDelegatedAdminResponse>(request, options);
        }
#else
        internal virtual RegisterOrganizationDelegatedAdminResponse RegisterOrganizationDelegatedAdmin(RegisterOrganizationDelegatedAdminRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RegisterOrganizationDelegatedAdminRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RegisterOrganizationDelegatedAdminResponseUnmarshaller.Instance;

            return Invoke<RegisterOrganizationDelegatedAdminResponse>(request, options);
        }
#endif

        /// <summary>
        /// Registers a member account of your organization as the delegated administrator for
        /// AWS Assurance. The delegated administrator can then manage organization-scoped environments
        /// together with the management account.
        /// 
        ///  
        /// <para>
        /// Only the management account of the organization can call this operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RegisterOrganizationDelegatedAdmin service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RegisterOrganizationDelegatedAdmin service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RegisterOrganizationDelegatedAdmin">REST API Reference for RegisterOrganizationDelegatedAdmin Operation</seealso>
        public virtual Task<RegisterOrganizationDelegatedAdminResponse> RegisterOrganizationDelegatedAdminAsync(RegisterOrganizationDelegatedAdminRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RegisterOrganizationDelegatedAdminRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RegisterOrganizationDelegatedAdminResponseUnmarshaller.Instance;

            return InvokeAsync<RegisterOrganizationDelegatedAdminResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Rejects (declines) a pending invitation. Call this operation from the invited account.
        /// This operation is idempotent—re-rejecting an already REJECTED invitation has no effect.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectInvitation service method.</param>
        /// <returns>The response from the RejectInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RejectInvitation">REST API Reference for RejectInvitation Operation</seealso>
        public virtual RejectInvitationResponse RejectInvitation(RejectInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectInvitationResponseUnmarshaller.Instance;

            return Invoke<RejectInvitationResponse>(request, options);
        }
#else
        internal virtual RejectInvitationResponse RejectInvitation(RejectInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectInvitationResponseUnmarshaller.Instance;

            return Invoke<RejectInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Rejects (declines) a pending invitation. Call this operation from the invited account.
        /// This operation is idempotent—re-rejecting an already REJECTED invitation has no effect.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectInvitation service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RejectInvitation">REST API Reference for RejectInvitation Operation</seealso>
        public virtual Task<RejectInvitationResponse> RejectInvitationAsync(RejectInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<RejectInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Revokes a permission set assignment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokePermissionSet service method.</param>
        /// <returns>The response from the RevokePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RevokePermissionSet">REST API Reference for RevokePermissionSet Operation</seealso>
        public virtual RevokePermissionSetResponse RevokePermissionSet(RevokePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokePermissionSetResponseUnmarshaller.Instance;

            return Invoke<RevokePermissionSetResponse>(request, options);
        }
#else
        internal virtual RevokePermissionSetResponse RevokePermissionSet(RevokePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokePermissionSetResponseUnmarshaller.Instance;

            return Invoke<RevokePermissionSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Revokes a permission set assignment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RevokePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/RevokePermissionSet">REST API Reference for RevokePermissionSet Operation</seealso>
        public virtual Task<RevokePermissionSetResponse> RevokePermissionSetAsync(RevokePermissionSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokePermissionSetResponseUnmarshaller.Instance;

            return InvokeAsync<RevokePermissionSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Begins a new assessment for a control or framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessment service method.</param>
        /// <returns>The response from the StartAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessment">REST API Reference for StartAssessment Operation</seealso>
        public virtual StartAssessmentResponse StartAssessment(StartAssessmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAssessmentResponseUnmarshaller.Instance;

            return Invoke<StartAssessmentResponse>(request, options);
        }
#else
        internal virtual StartAssessmentResponse StartAssessment(StartAssessmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAssessmentResponseUnmarshaller.Instance;

            return Invoke<StartAssessmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Begins a new assessment for a control or framework.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAssessment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessment">REST API Reference for StartAssessment Operation</seealso>
        public virtual Task<StartAssessmentResponse> StartAssessmentAsync(StartAssessmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAssessmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAssessmentResponseUnmarshaller.Instance;

            return InvokeAsync<StartAssessmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts preparing an assessment report for a framework in a project. To check progress,
        /// call <c>GetAssessmentReportExport</c> until the export status is <c>COMPLETED</c>.
        /// Then call <c>GetAssessmentReportContent</c> to get the report.
        /// 
        ///  
        /// <para>
        /// If an export for the same scope is already in progress, this operation returns the
        /// identifier of that export instead of starting a new one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessmentReportExport service method.</param>
        /// <returns>The response from the StartAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessmentReportExport">REST API Reference for StartAssessmentReportExport Operation</seealso>
        public virtual StartAssessmentReportExportResponse StartAssessmentReportExport(StartAssessmentReportExportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAssessmentReportExportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAssessmentReportExportResponseUnmarshaller.Instance;

            return Invoke<StartAssessmentReportExportResponse>(request, options);
        }
#else
        internal virtual StartAssessmentReportExportResponse StartAssessmentReportExport(StartAssessmentReportExportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAssessmentReportExportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAssessmentReportExportResponseUnmarshaller.Instance;

            return Invoke<StartAssessmentReportExportResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts preparing an assessment report for a framework in a project. To check progress,
        /// call <c>GetAssessmentReportExport</c> until the export status is <c>COMPLETED</c>.
        /// Then call <c>GetAssessmentReportContent</c> to get the report.
        /// 
        ///  
        /// <para>
        /// If an export for the same scope is already in progress, this operation returns the
        /// identifier of that export instead of starting a new one.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartAssessmentReportExport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartAssessmentReportExport service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartAssessmentReportExport">REST API Reference for StartAssessmentReportExport Operation</seealso>
        public virtual Task<StartAssessmentReportExportResponse> StartAssessmentReportExportAsync(StartAssessmentReportExportRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartAssessmentReportExportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartAssessmentReportExportResponseUnmarshaller.Instance;

            return InvokeAsync<StartAssessmentReportExportResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts a query of the AWS API calls that an artificial intelligence (AI) agent on
        /// Amazon Bedrock AgentCore Runtime made. Use the results to audit which resources the
        /// agent touched in your account. Returns a query ID. To check the status of the query
        /// and get its results, call <c>GetResourceActivitiesQueryResults</c>.
        /// 
        ///  
        /// <para>
        /// The agent runtime that you query must be in your AWS account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceActivitiesQuery service method.</param>
        /// <returns>The response from the StartResourceActivitiesQuery service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartResourceActivitiesQuery">REST API Reference for StartResourceActivitiesQuery Operation</seealso>
        public virtual StartResourceActivitiesQueryResponse StartResourceActivitiesQuery(StartResourceActivitiesQueryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceActivitiesQueryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceActivitiesQueryResponseUnmarshaller.Instance;

            return Invoke<StartResourceActivitiesQueryResponse>(request, options);
        }
#else
        internal virtual StartResourceActivitiesQueryResponse StartResourceActivitiesQuery(StartResourceActivitiesQueryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceActivitiesQueryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceActivitiesQueryResponseUnmarshaller.Instance;

            return Invoke<StartResourceActivitiesQueryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts a query of the AWS API calls that an artificial intelligence (AI) agent on
        /// Amazon Bedrock AgentCore Runtime made. Use the results to audit which resources the
        /// agent touched in your account. Returns a query ID. To check the status of the query
        /// and get its results, call <c>GetResourceActivitiesQueryResults</c>.
        /// 
        ///  
        /// <para>
        /// The agent runtime that you query must be in your AWS account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartResourceActivitiesQuery service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartResourceActivitiesQuery service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/StartResourceActivitiesQuery">REST API Reference for StartResourceActivitiesQuery Operation</seealso>
        public virtual Task<StartResourceActivitiesQueryResponse> StartResourceActivitiesQueryAsync(StartResourceActivitiesQueryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartResourceActivitiesQueryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartResourceActivitiesQueryResponseUnmarshaller.Instance;

            return InvokeAsync<StartResourceActivitiesQueryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds or overwrites tags on a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// <returns>The response from the UntagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// <returns>The response from the UntagResource service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Modifies the content of an existing comment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateComment service method.</param>
        /// <returns>The response from the UpdateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateComment">REST API Reference for UpdateComment Operation</seealso>
        public virtual UpdateCommentResponse UpdateComment(UpdateCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCommentResponseUnmarshaller.Instance;

            return Invoke<UpdateCommentResponse>(request, options);
        }
#else
        internal virtual UpdateCommentResponse UpdateComment(UpdateCommentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCommentResponseUnmarshaller.Instance;

            return Invoke<UpdateCommentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Modifies the content of an existing comment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateComment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateComment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateComment">REST API Reference for UpdateComment Operation</seealso>
        public virtual Task<UpdateCommentResponse> UpdateCommentAsync(UpdateCommentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCommentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCommentResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateCommentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a custom control. Supply only the fields you want to change; the operation
        /// leaves omitted fields unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControl service method.</param>
        /// <returns>The response from the UpdateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControl">REST API Reference for UpdateControl Operation</seealso>
        public virtual UpdateControlResponse UpdateControl(UpdateControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateControlResponseUnmarshaller.Instance;

            return Invoke<UpdateControlResponse>(request, options);
        }
#else
        internal virtual UpdateControlResponse UpdateControl(UpdateControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateControlResponseUnmarshaller.Instance;

            return Invoke<UpdateControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a custom control. Supply only the fields you want to change; the operation
        /// leaves omitted fields unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateControl service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControl">REST API Reference for UpdateControl Operation</seealso>
        public virtual Task<UpdateControlResponse> UpdateControlAsync(UpdateControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateControlResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a control group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControlGroup service method.</param>
        /// <returns>The response from the UpdateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControlGroup">REST API Reference for UpdateControlGroup Operation</seealso>
        public virtual UpdateControlGroupResponse UpdateControlGroup(UpdateControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateControlGroupResponseUnmarshaller.Instance;

            return Invoke<UpdateControlGroupResponse>(request, options);
        }
#else
        internal virtual UpdateControlGroupResponse UpdateControlGroup(UpdateControlGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateControlGroupResponseUnmarshaller.Instance;

            return Invoke<UpdateControlGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a control group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateControlGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateControlGroup service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateControlGroup">REST API Reference for UpdateControlGroup Operation</seealso>
        public virtual Task<UpdateControlGroupResponse> UpdateControlGroupAsync(UpdateControlGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateControlGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateControlGroupResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateControlGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        public virtual UpdateEnvironmentResponse UpdateEnvironment(UpdateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<UpdateEnvironmentResponse>(request, options);
        }
#else
        internal virtual UpdateEnvironmentResponse UpdateEnvironment(UpdateEnvironmentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return Invoke<UpdateEnvironmentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a governance environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEnvironment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateEnvironment service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEnvironment">REST API Reference for UpdateEnvironment Operation</seealso>
        public virtual Task<UpdateEnvironmentResponse> UpdateEnvironmentAsync(UpdateEnvironmentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEnvironmentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEnvironmentResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateEnvironmentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates evidence metadata and manages control links (add or remove) and re-analysis
        /// without creating a new evidence version.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEvidence service method.</param>
        /// <returns>The response from the UpdateEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEvidence">REST API Reference for UpdateEvidence Operation</seealso>
        public virtual UpdateEvidenceResponse UpdateEvidence(UpdateEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEvidenceResponseUnmarshaller.Instance;

            return Invoke<UpdateEvidenceResponse>(request, options);
        }
#else
        internal virtual UpdateEvidenceResponse UpdateEvidence(UpdateEvidenceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEvidenceResponseUnmarshaller.Instance;

            return Invoke<UpdateEvidenceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates evidence metadata and manages control links (add or remove) and re-analysis
        /// without creating a new evidence version.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateEvidence service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateEvidence service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateEvidence">REST API Reference for UpdateEvidence Operation</seealso>
        public virtual Task<UpdateEvidenceResponse> UpdateEvidenceAsync(UpdateEvidenceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateEvidenceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateEvidenceResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateEvidenceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the title or description of a custom framework. You cannot change its name
        /// or version. You can update only custom frameworks; managed frameworks are read-only.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFramework service method.</param>
        /// <returns>The response from the UpdateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateFramework">REST API Reference for UpdateFramework Operation</seealso>
        public virtual UpdateFrameworkResponse UpdateFramework(UpdateFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFrameworkResponseUnmarshaller.Instance;

            return Invoke<UpdateFrameworkResponse>(request, options);
        }
#else
        internal virtual UpdateFrameworkResponse UpdateFramework(UpdateFrameworkRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFrameworkResponseUnmarshaller.Instance;

            return Invoke<UpdateFrameworkResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the title or description of a custom framework. You cannot change its name
        /// or version. You can update only custom frameworks; managed frameworks are read-only.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFramework service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateFramework service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateFramework">REST API Reference for UpdateFramework Operation</seealso>
        public virtual Task<UpdateFrameworkResponse> UpdateFrameworkAsync(UpdateFrameworkRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFrameworkRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFrameworkResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateFrameworkResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing permission set. Omitted fields are left unchanged. Returns no
        /// content; retrieve the updated attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePermissionSet service method.</param>
        /// <returns>The response from the UpdatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdatePermissionSet">REST API Reference for UpdatePermissionSet Operation</seealso>
        public virtual UpdatePermissionSetResponse UpdatePermissionSet(UpdatePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePermissionSetResponseUnmarshaller.Instance;

            return Invoke<UpdatePermissionSetResponse>(request, options);
        }
#else
        internal virtual UpdatePermissionSetResponse UpdatePermissionSet(UpdatePermissionSetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePermissionSetResponseUnmarshaller.Instance;

            return Invoke<UpdatePermissionSetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing permission set. Omitted fields are left unchanged. Returns no
        /// content; retrieve the updated attributes with GetPermissionSet.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdatePermissionSet service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdatePermissionSet service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdatePermissionSet">REST API Reference for UpdatePermissionSet Operation</seealso>
        public virtual Task<UpdatePermissionSetResponse> UpdatePermissionSetAsync(UpdatePermissionSetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdatePermissionSetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdatePermissionSetResponseUnmarshaller.Instance;

            return InvokeAsync<UpdatePermissionSetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing project. Omit any field to leave it unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProject service method.</param>
        /// <returns>The response from the UpdateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateProject">REST API Reference for UpdateProject Operation</seealso>
        public virtual UpdateProjectResponse UpdateProject(UpdateProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProjectResponseUnmarshaller.Instance;

            return Invoke<UpdateProjectResponse>(request, options);
        }
#else
        internal virtual UpdateProjectResponse UpdateProject(UpdateProjectRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProjectResponseUnmarshaller.Instance;

            return Invoke<UpdateProjectResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing project. Omit any field to leave it unchanged.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProject service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProject service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateProject">REST API Reference for UpdateProject Operation</seealso>
        public virtual Task<UpdateProjectResponse> UpdateProjectAsync(UpdateProjectRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProjectRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProjectResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProjectResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates an existing task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTask service method.</param>
        /// <returns>The response from the UpdateTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateTask">REST API Reference for UpdateTask Operation</seealso>
        public virtual UpdateTaskResponse UpdateTask(UpdateTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTaskResponseUnmarshaller.Instance;

            return Invoke<UpdateTaskResponse>(request, options);
        }
#else
        internal virtual UpdateTaskResponse UpdateTask(UpdateTaskRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTaskResponseUnmarshaller.Instance;

            return Invoke<UpdateTaskResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates an existing task.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTask service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTask service method, as returned by Assurance.</returns>
        /// <exception cref="Amazon.Assurance.Model.AccessDeniedException">
        /// You do not have sufficient access to perform this action. This error occurs when the
        /// request is unauthenticated, or is authenticated but lacks permission to invoke the
        /// operation.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ConflictException">
        /// A conflict occurred (for example, resource already exists).
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.InternalServerException">
        /// An internal server error occurred.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ResourceNotFoundException">
        /// The requested resource was not found.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ThrottlingException">
        /// The request was throttled.
        /// </exception>
        /// <exception cref="Amazon.Assurance.Model.ValidationException">
        /// The request failed validation.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/assurance-2022-07-26/UpdateTask">REST API Reference for UpdateTask Operation</seealso>
        public virtual Task<UpdateTaskResponse> UpdateTaskAsync(UpdateTaskRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTaskRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTaskResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateTaskResponse>(request, options, cancellationToken);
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
