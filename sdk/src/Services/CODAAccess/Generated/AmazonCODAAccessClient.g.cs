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
using Amazon.CODAAccess.Model;
using Amazon.CODAAccess.Model.Internal.MarshallTransformations;
using Amazon.CODAAccess.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.CODAAccess
{
    /// <summary>
    /// <para>Implementation for accessing CODAAccess</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Amazon Web Services IAM CODA Access provides access to the IAM role that a capability
    /// grant has in its linked account. An operator is a principal that an access group's
    /// resource policy allows to call IssueGrantContext. The operator specifies an access
    /// group and a capability grant. If the access group's resource policy allows the operator,
    /// the grant is associated with the access group, the grant is <c>ACTIVE</c>, and its
    /// delegation is <c>ACCEPTED</c>, IAM CODA returns a grant context, which the operator
    /// presents to the STS AssumeRole operation to obtain credentials. No grant context is
    /// issued for a <c>DELEGATION_ONLY</c> grant, which has no role. Capability providers
    /// call the IssueGrantContext operation of IAM CODA Capability instead. To manage capabilities,
    /// delegations, and access groups, use the IAM CODA API.
    /// </summary>
    public partial class AmazonCODAAccessClient : AmazonServiceClient, IAmazonCODAAccess
    {
        private static IServiceMetadata serviceMetadata = new AmazonCODAAccessMetadata();
        /// <summary>
        /// Constructs AmazonCODAAccessClient with the credentials loaded from the application's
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
        public AmazonCODAAccessClient() : base(new AmazonCODAAccessConfig()) { }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with the credentials loaded from the application's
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
        public AmazonCODAAccessClient(RegionEndpoint region) : base(new AmazonCODAAccessConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonCODAAccessClient Configuration Object</param>
        public AmazonCODAAccessClient(AmazonCODAAccessConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonCODAAccessClient(AWSCredentials credentials)
            : this(credentials, new AmazonCODAAccessConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCODAAccessClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonCODAAccessConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Credentials and an
        /// AmazonCODAAccessClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonCODAAccessClient Configuration Object</param>
        public AmazonCODAAccessClient(AWSCredentials credentials, AmazonCODAAccessConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonCODAAccessClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCODAAccessConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCODAAccessClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCODAAccessConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCODAAccessClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonCODAAccessClient Configuration Object</param>
        public AmazonCODAAccessClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonCODAAccessConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonCODAAccessClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCODAAccessConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCODAAccessClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCODAAccessConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCODAAccessClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCODAAccessClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonCODAAccessClient Configuration Object</param>
        public AmazonCODAAccessClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonCODAAccessConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCODAAccessEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCODAAccessAuthSchemeHandler());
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
        /// Returns a grant context for a capability grant. To assume the grant's role, call the
        /// STS AssumeRole operation with the grant context's <c>RoleArn</c> as the role to assume
        /// and its <c>ProvidedContext</c> as an entry in <c>ProvidedContexts</c>. You must have
        /// permission for <c>sts:AssumeRole</c> and <c>sts:SetContext</c> on the role.
        /// 
        ///  
        /// <para>
        /// The access group's resource policy must allow you, and the grant must be associated
        /// with the access group. The grant must be <c>ACTIVE</c> and of type <c>DELEGATION_AND_ACCESS</c>,
        /// and its delegation must be <c>ACCEPTED</c> and not about to expire. Otherwise, or
        /// if the access group or the grant does not exist or is not in your account, the operation
        /// fails with <c>AccessDeniedException</c>. The session context mapping of your account
        /// must set <c>Operator</c> and <c>OperatorEntity</c>, and both must resolve for the
        /// calling principal; otherwise, the operation fails with <c>ValidationException</c>.
        /// </para>
        ///  
        /// <para>
        /// The grant context is valid only for the calling principal and only for the role in
        /// its <c>RoleArn</c>. The session that you obtain lasts up to 1 hour and ends no later
        /// than the delegation's <c>ExpiresAt</c>. IAM CODA does not issue credentials, and a
        /// grant context does not guarantee that the role's trust policy allows you to assume
        /// the role. Each call returns a new grant context, and an unused grant context expires.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueGrantContext service method.</param>
        /// <returns>The response from the IssueGrantContext service method, as returned by CODAAccess.</returns>
        /// <exception cref="Amazon.CODAAccess.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-access-2026-10-07/IssueGrantContext">REST API Reference for IssueGrantContext Operation</seealso>
        public virtual IssueGrantContextResponse IssueGrantContext(IssueGrantContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueGrantContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueGrantContextResponseUnmarshaller.Instance;

            return Invoke<IssueGrantContextResponse>(request, options);
        }
#else
        internal virtual IssueGrantContextResponse IssueGrantContext(IssueGrantContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueGrantContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueGrantContextResponseUnmarshaller.Instance;

            return Invoke<IssueGrantContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a grant context for a capability grant. To assume the grant's role, call the
        /// STS AssumeRole operation with the grant context's <c>RoleArn</c> as the role to assume
        /// and its <c>ProvidedContext</c> as an entry in <c>ProvidedContexts</c>. You must have
        /// permission for <c>sts:AssumeRole</c> and <c>sts:SetContext</c> on the role.
        /// 
        ///  
        /// <para>
        /// The access group's resource policy must allow you, and the grant must be associated
        /// with the access group. The grant must be <c>ACTIVE</c> and of type <c>DELEGATION_AND_ACCESS</c>,
        /// and its delegation must be <c>ACCEPTED</c> and not about to expire. Otherwise, or
        /// if the access group or the grant does not exist or is not in your account, the operation
        /// fails with <c>AccessDeniedException</c>. The session context mapping of your account
        /// must set <c>Operator</c> and <c>OperatorEntity</c>, and both must resolve for the
        /// calling principal; otherwise, the operation fails with <c>ValidationException</c>.
        /// </para>
        ///  
        /// <para>
        /// The grant context is valid only for the calling principal and only for the role in
        /// its <c>RoleArn</c>. The session that you obtain lasts up to 1 hour and ends no later
        /// than the delegation's <c>ExpiresAt</c>. IAM CODA does not issue credentials, and a
        /// grant context does not guarantee that the role's trust policy allows you to assume
        /// the role. Each call returns a new grant context, and an unused grant context expires.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueGrantContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the IssueGrantContext service method, as returned by CODAAccess.</returns>
        /// <exception cref="Amazon.CODAAccess.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODAAccess.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-access-2026-10-07/IssueGrantContext">REST API Reference for IssueGrantContext Operation</seealso>
        public virtual Task<IssueGrantContextResponse> IssueGrantContextAsync(IssueGrantContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueGrantContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueGrantContextResponseUnmarshaller.Instance;

            return InvokeAsync<IssueGrantContextResponse>(request, options, cancellationToken);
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
