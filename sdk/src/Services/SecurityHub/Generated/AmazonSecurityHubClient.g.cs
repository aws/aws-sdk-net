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
using Amazon.SecurityHub.Model;
using Amazon.SecurityHub.Model.Internal.MarshallTransformations;
using Amazon.SecurityHub.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.SecurityHub
{
    /// <summary>
    /// <para>Implementation for accessing SecurityHub</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Security Hub CSPM provides you with a comprehensive view of your security state in
    /// Amazon Web Services and helps you assess your Amazon Web Services environment against
    /// security industry standards and best practices.
    /// 
    ///  
    /// <para>
    /// Security Hub CSPM collects security data across Amazon Web Services accounts, Amazon
    /// Web Services services, and supported third-party products and helps you analyze your
    /// security trends and identify the highest priority security issues.
    /// </para>
    ///  
    /// <para>
    /// To help you manage the security state of your organization, Security Hub CSPM supports
    /// multiple security standards. These include the Amazon Web Services Foundational Security
    /// Best Practices (FSBP) standard developed by Amazon Web Services, and external compliance
    /// frameworks such as the Center for Internet Security (CIS), the Payment Card Industry
    /// Data Security Standard (PCI DSS), and the National Institute of Standards and Technology
    /// (NIST). Each standard includes several security controls, each of which represents
    /// a security best practice. Security Hub CSPM runs checks against security controls
    /// and generates control findings to help you assess your compliance against security
    /// best practices.
    /// </para>
    ///  
    /// <para>
    /// In addition to generating control findings, Security Hub CSPM also receives findings
    /// from other Amazon Web Services services, such as Amazon GuardDuty and Amazon Inspector,
    /// and supported third-party products. This gives you a single pane of glass into a variety
    /// of security-related issues. You can also send Security Hub CSPM findings to other
    /// Amazon Web Services services and supported third-party products.
    /// </para>
    ///  
    /// <para>
    /// Security Hub CSPM offers automation features that help you triage and remediate security
    /// issues. For example, you can use automation rules to automatically update critical
    /// findings when a security check fails. You can also leverage the integration with Amazon
    /// EventBridge to trigger automatic responses to specific findings.
    /// </para>
    ///  
    /// <para>
    /// This guide, the <i>Security Hub CSPM API Reference</i>, provides information about
    /// the Security Hub CSPM API. This includes supported resources, HTTP methods, parameters,
    /// and schemas. If you're new to Security Hub CSPM, you might find it helpful to also
    /// review the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/what-is-securityhub.html">
    /// <i>Security Hub CSPM User Guide</i> </a>. The user guide explains key concepts and
    /// provides procedures that demonstrate how to use Security Hub CSPM features. It also
    /// provides information about topics such as integrating Security Hub CSPM with other
    /// Amazon Web Services services.
    /// </para>
    ///  
    /// <para>
    /// In addition to interacting with Security Hub CSPM by making calls to the Security
    /// Hub CSPM API, you can use a current version of an Amazon Web Services command line
    /// tool or SDK. Amazon Web Services provides tools and SDKs that consist of libraries
    /// and sample code for various languages and platforms, such as PowerShell, Java, Go,
    /// Python, C++, and .NET. These tools and SDKs provide convenient, programmatic access
    /// to Security Hub CSPM and other Amazon Web Services services . They also handle tasks
    /// such as signing requests, managing errors, and retrying requests automatically. For
    /// information about installing and using the Amazon Web Services tools and SDKs, see
    /// <a href="http://aws.amazon.com/developer/tools/">Tools to Build on Amazon Web Services</a>.
    /// </para>
    ///  
    /// <para>
    /// With the exception of operations that are related to central configuration, Security
    /// Hub CSPM API requests are executed only in the Amazon Web Services Region that is
    /// currently active or in the specific Amazon Web Services Region that you specify in
    /// your request. Any configuration or settings change that results from the operation
    /// is applied only to that Region. To make the same change in other Regions, call the
    /// same API operation in each Region in which you want to apply the change. When you
    /// use central configuration, API requests for enabling Security Hub CSPM, standards,
    /// and controls are executed in the home Region and all linked Regions. For a list of
    /// central configuration operations, see the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/central-configuration-intro.html#central-configuration-concepts">Central
    /// configuration terms and concepts</a> section of the <i>Security Hub CSPM User Guide</i>.
    /// </para>
    ///  
    /// <para>
    /// The following throttling limits apply to Security Hub CSPM API operations.
    /// </para>
    ///  <ul> <li> 
    /// <para>
    ///  <c>BatchEnableStandards</c> - <c>RateLimit</c> of 1 request per second. <c>BurstLimit</c>
    /// of 1 request per second.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>GetFindings</c> - <c>RateLimit</c> of 3 requests per second. <c>BurstLimit</c>
    /// of 6 requests per second.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>BatchImportFindings</c> - <c>RateLimit</c> of 10 requests per second. <c>BurstLimit</c>
    /// of 30 requests per second.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>BatchUpdateFindings</c> - <c>RateLimit</c> of 10 requests per second. <c>BurstLimit</c>
    /// of 30 requests per second.
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>UpdateStandardsControl</c> - <c>RateLimit</c> of 1 request per second. <c>BurstLimit</c>
    /// of 5 requests per second.
    /// </para>
    ///  </li> <li> 
    /// <para>
    /// All other operations - <c>RateLimit</c> of 10 requests per second. <c>BurstLimit</c>
    /// of 30 requests per second.
    /// </para>
    ///  </li> </ul>
    /// </summary>
    public partial class AmazonSecurityHubClient : AmazonServiceClient, IAmazonSecurityHub
    {
        private static IServiceMetadata serviceMetadata = new AmazonSecurityHubMetadata();
        private ISecurityHubPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public ISecurityHubPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new SecurityHubPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonSecurityHubClient with the credentials loaded from the application's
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
        public AmazonSecurityHubClient() : base(new AmazonSecurityHubConfig()) { }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with the credentials loaded from the application's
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
        public AmazonSecurityHubClient(RegionEndpoint region) : base(new AmazonSecurityHubConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonSecurityHubClient Configuration Object</param>
        public AmazonSecurityHubClient(AmazonSecurityHubConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonSecurityHubClient(AWSCredentials credentials)
            : this(credentials, new AmazonSecurityHubConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonSecurityHubClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonSecurityHubConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Credentials and an
        /// AmazonSecurityHubClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonSecurityHubClient Configuration Object</param>
        public AmazonSecurityHubClient(AWSCredentials credentials, AmazonSecurityHubConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonSecurityHubClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonSecurityHubConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonSecurityHubClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonSecurityHubConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonSecurityHubClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonSecurityHubClient Configuration Object</param>
        public AmazonSecurityHubClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonSecurityHubConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonSecurityHubClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonSecurityHubConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonSecurityHubClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonSecurityHubConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityHubClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonSecurityHubClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonSecurityHubClient Configuration Object</param>
        public AmazonSecurityHubClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonSecurityHubConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonSecurityHubEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonSecurityHubAuthSchemeHandler());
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
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Accepts the invitation to be a member account and be monitored by the Security Hub
        /// CSPM administrator account that the invitation was sent from.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used by member accounts that are not added through Organizations.
        /// </para>
        ///  
        /// <para>
        /// When the member account accepts the invitation, permission is granted to the administrator
        /// account to view findings generated in the member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAdministratorInvitation service method.</param>
        /// <returns>The response from the AcceptAdministratorInvitation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/AcceptAdministratorInvitation">REST API Reference for AcceptAdministratorInvitation Operation</seealso>
        public virtual AcceptAdministratorInvitationResponse AcceptAdministratorInvitation(AcceptAdministratorInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAdministratorInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAdministratorInvitationResponseUnmarshaller.Instance;

            return Invoke<AcceptAdministratorInvitationResponse>(request, options);
        }
#else
        internal virtual AcceptAdministratorInvitationResponse AcceptAdministratorInvitation(AcceptAdministratorInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAdministratorInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAdministratorInvitationResponseUnmarshaller.Instance;

            return Invoke<AcceptAdministratorInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Accepts the invitation to be a member account and be monitored by the Security Hub
        /// CSPM administrator account that the invitation was sent from.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used by member accounts that are not added through Organizations.
        /// </para>
        ///  
        /// <para>
        /// When the member account accepts the invitation, permission is granted to the administrator
        /// account to view findings generated in the member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptAdministratorInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptAdministratorInvitation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/AcceptAdministratorInvitation">REST API Reference for AcceptAdministratorInvitation Operation</seealso>
        public virtual Task<AcceptAdministratorInvitationResponse> AcceptAdministratorInvitationAsync(AcceptAdministratorInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptAdministratorInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptAdministratorInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptAdministratorInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This method is deprecated. Instead, use <c>AcceptAdministratorInvitation</c>.
        /// 
        ///  
        /// <para>
        /// The Security Hub CSPM console continues to use <c>AcceptInvitation</c>. It will eventually
        /// change to use <c>AcceptAdministratorInvitation</c>. Any IAM policies that specifically
        /// control access to this function must continue to use <c>AcceptInvitation</c>. You
        /// should also add <c>AcceptAdministratorInvitation</c> to your policies to ensure that
        /// the correct permissions are in place after the console begins to use <c>AcceptAdministratorInvitation</c>.
        /// </para>
        ///  
        /// <para>
        /// Accepts the invitation to be a member account and be monitored by the Security Hub
        /// CSPM administrator account that the invitation was sent from.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used by member accounts that are not added through Organizations.
        /// </para>
        ///  
        /// <para>
        /// When the member account accepts the invitation, permission is granted to the administrator
        /// account to view findings generated in the member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptInvitation service method.</param>
        /// <returns>The response from the AcceptInvitation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/AcceptInvitation">REST API Reference for AcceptInvitation Operation</seealso>
        [Obsolete("This API has been deprecated, use AcceptAdministratorInvitation API instead.")]
        public virtual AcceptInvitationResponse AcceptInvitation(AcceptInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptInvitationResponseUnmarshaller.Instance;

            return Invoke<AcceptInvitationResponse>(request, options);
        }
#else
        [Obsolete("This API has been deprecated, use AcceptAdministratorInvitation API instead.")]
        internal virtual AcceptInvitationResponse AcceptInvitation(AcceptInvitationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptInvitationResponseUnmarshaller.Instance;

            return Invoke<AcceptInvitationResponse>(request, options);
        }
#endif

        /// <summary>
        /// This method is deprecated. Instead, use <c>AcceptAdministratorInvitation</c>.
        /// 
        ///  
        /// <para>
        /// The Security Hub CSPM console continues to use <c>AcceptInvitation</c>. It will eventually
        /// change to use <c>AcceptAdministratorInvitation</c>. Any IAM policies that specifically
        /// control access to this function must continue to use <c>AcceptInvitation</c>. You
        /// should also add <c>AcceptAdministratorInvitation</c> to your policies to ensure that
        /// the correct permissions are in place after the console begins to use <c>AcceptAdministratorInvitation</c>.
        /// </para>
        ///  
        /// <para>
        /// Accepts the invitation to be a member account and be monitored by the Security Hub
        /// CSPM administrator account that the invitation was sent from.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used by member accounts that are not added through Organizations.
        /// </para>
        ///  
        /// <para>
        /// When the member account accepts the invitation, permission is granted to the administrator
        /// account to view findings generated in the member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptInvitation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptInvitation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/AcceptInvitation">REST API Reference for AcceptInvitation Operation</seealso>
        [Obsolete("This API has been deprecated, use AcceptAdministratorInvitation API instead.")]
        public virtual Task<AcceptInvitationResponse> AcceptInvitationAsync(AcceptInvitationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptInvitationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptInvitationResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptInvitationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes one or more automation rules.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDeleteAutomationRules service method.</param>
        /// <returns>The response from the BatchDeleteAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchDeleteAutomationRules">REST API Reference for BatchDeleteAutomationRules Operation</seealso>
        public virtual BatchDeleteAutomationRulesResponse BatchDeleteAutomationRules(BatchDeleteAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDeleteAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDeleteAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<BatchDeleteAutomationRulesResponse>(request, options);
        }
#else
        internal virtual BatchDeleteAutomationRulesResponse BatchDeleteAutomationRules(BatchDeleteAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDeleteAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDeleteAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<BatchDeleteAutomationRulesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes one or more automation rules.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDeleteAutomationRules service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchDeleteAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchDeleteAutomationRules">REST API Reference for BatchDeleteAutomationRules Operation</seealso>
        public virtual Task<BatchDeleteAutomationRulesResponse> BatchDeleteAutomationRulesAsync(BatchDeleteAutomationRulesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDeleteAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDeleteAutomationRulesResponseUnmarshaller.Instance;

            return InvokeAsync<BatchDeleteAutomationRulesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables the standards specified by the provided <c>StandardsSubscriptionArns</c>.
        /// 
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-standards.html">Security
        /// Standards</a> section of the <i>Security Hub CSPM User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDisableStandards service method.</param>
        /// <returns>The response from the BatchDisableStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchDisableStandards">REST API Reference for BatchDisableStandards Operation</seealso>
        public virtual BatchDisableStandardsResponse BatchDisableStandards(BatchDisableStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDisableStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDisableStandardsResponseUnmarshaller.Instance;

            return Invoke<BatchDisableStandardsResponse>(request, options);
        }
#else
        internal virtual BatchDisableStandardsResponse BatchDisableStandards(BatchDisableStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDisableStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDisableStandardsResponseUnmarshaller.Instance;

            return Invoke<BatchDisableStandardsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables the standards specified by the provided <c>StandardsSubscriptionArns</c>.
        /// 
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-standards.html">Security
        /// Standards</a> section of the <i>Security Hub CSPM User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchDisableStandards service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchDisableStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchDisableStandards">REST API Reference for BatchDisableStandards Operation</seealso>
        public virtual Task<BatchDisableStandardsResponse> BatchDisableStandardsAsync(BatchDisableStandardsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchDisableStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchDisableStandardsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchDisableStandardsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables the standards specified by the provided <c>StandardsArn</c>. To obtain the
        /// ARN for a standard, use the <c>DescribeStandards</c> operation.
        /// 
        ///  
        /// <para>
        /// For more information, see the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-standards.html">Security
        /// Standards</a> section of the <i>Security Hub CSPM User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchEnableStandards service method.</param>
        /// <returns>The response from the BatchEnableStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchEnableStandards">REST API Reference for BatchEnableStandards Operation</seealso>
        public virtual BatchEnableStandardsResponse BatchEnableStandards(BatchEnableStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchEnableStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchEnableStandardsResponseUnmarshaller.Instance;

            return Invoke<BatchEnableStandardsResponse>(request, options);
        }
#else
        internal virtual BatchEnableStandardsResponse BatchEnableStandards(BatchEnableStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchEnableStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchEnableStandardsResponseUnmarshaller.Instance;

            return Invoke<BatchEnableStandardsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables the standards specified by the provided <c>StandardsArn</c>. To obtain the
        /// ARN for a standard, use the <c>DescribeStandards</c> operation.
        /// 
        ///  
        /// <para>
        /// For more information, see the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-standards.html">Security
        /// Standards</a> section of the <i>Security Hub CSPM User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchEnableStandards service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchEnableStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchEnableStandards">REST API Reference for BatchEnableStandards Operation</seealso>
        public virtual Task<BatchEnableStandardsResponse> BatchEnableStandardsAsync(BatchEnableStandardsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchEnableStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchEnableStandardsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchEnableStandardsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a list of details for automation rules based on rule Amazon Resource Names
        /// (ARNs).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetAutomationRules service method.</param>
        /// <returns>The response from the BatchGetAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetAutomationRules">REST API Reference for BatchGetAutomationRules Operation</seealso>
        public virtual BatchGetAutomationRulesResponse BatchGetAutomationRules(BatchGetAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<BatchGetAutomationRulesResponse>(request, options);
        }
#else
        internal virtual BatchGetAutomationRulesResponse BatchGetAutomationRules(BatchGetAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<BatchGetAutomationRulesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a list of details for automation rules based on rule Amazon Resource Names
        /// (ARNs).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetAutomationRules service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetAutomationRules">REST API Reference for BatchGetAutomationRules Operation</seealso>
        public virtual Task<BatchGetAutomationRulesResponse> BatchGetAutomationRulesAsync(BatchGetAutomationRulesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetAutomationRulesResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetAutomationRulesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns associations between an Security Hub CSPM configuration and a batch of target
        /// accounts, organizational units, or the root. Only the Security Hub CSPM delegated
        /// administrator can invoke this operation from the home Region. A configuration can
        /// refer to a configuration policy or to a self-managed configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetConfigurationPolicyAssociations service method.</param>
        /// <returns>The response from the BatchGetConfigurationPolicyAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetConfigurationPolicyAssociations">REST API Reference for BatchGetConfigurationPolicyAssociations Operation</seealso>
        public virtual BatchGetConfigurationPolicyAssociationsResponse BatchGetConfigurationPolicyAssociations(BatchGetConfigurationPolicyAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetConfigurationPolicyAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetConfigurationPolicyAssociationsResponseUnmarshaller.Instance;

            return Invoke<BatchGetConfigurationPolicyAssociationsResponse>(request, options);
        }
#else
        internal virtual BatchGetConfigurationPolicyAssociationsResponse BatchGetConfigurationPolicyAssociations(BatchGetConfigurationPolicyAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetConfigurationPolicyAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetConfigurationPolicyAssociationsResponseUnmarshaller.Instance;

            return Invoke<BatchGetConfigurationPolicyAssociationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns associations between an Security Hub CSPM configuration and a batch of target
        /// accounts, organizational units, or the root. Only the Security Hub CSPM delegated
        /// administrator can invoke this operation from the home Region. A configuration can
        /// refer to a configuration policy or to a self-managed configuration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetConfigurationPolicyAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetConfigurationPolicyAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetConfigurationPolicyAssociations">REST API Reference for BatchGetConfigurationPolicyAssociations Operation</seealso>
        public virtual Task<BatchGetConfigurationPolicyAssociationsResponse> BatchGetConfigurationPolicyAssociationsAsync(BatchGetConfigurationPolicyAssociationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetConfigurationPolicyAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetConfigurationPolicyAssociationsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetConfigurationPolicyAssociationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Provides details about a batch of security controls for the current Amazon Web Services
        /// account and Amazon Web Services Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetSecurityControls service method.</param>
        /// <returns>The response from the BatchGetSecurityControls service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetSecurityControls">REST API Reference for BatchGetSecurityControls Operation</seealso>
        public virtual BatchGetSecurityControlsResponse BatchGetSecurityControls(BatchGetSecurityControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetSecurityControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetSecurityControlsResponseUnmarshaller.Instance;

            return Invoke<BatchGetSecurityControlsResponse>(request, options);
        }
#else
        internal virtual BatchGetSecurityControlsResponse BatchGetSecurityControls(BatchGetSecurityControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetSecurityControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetSecurityControlsResponseUnmarshaller.Instance;

            return Invoke<BatchGetSecurityControlsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Provides details about a batch of security controls for the current Amazon Web Services
        /// account and Amazon Web Services Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetSecurityControls service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetSecurityControls service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetSecurityControls">REST API Reference for BatchGetSecurityControls Operation</seealso>
        public virtual Task<BatchGetSecurityControlsResponse> BatchGetSecurityControlsAsync(BatchGetSecurityControlsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetSecurityControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetSecurityControlsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetSecurityControlsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// For a batch of security controls and standards, identifies whether each control is
        /// currently enabled or disabled in a standard. 
        /// 
        ///  
        /// <para>
        ///  Calls to this operation return a <c>RESOURCE_NOT_FOUND_EXCEPTION</c> error when the
        /// standard subscription for the association has a <c>NOT_READY_FOR_UPDATES</c> value
        /// for <c>StandardsControlsUpdatable</c>. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetStandardsControlAssociations service method.</param>
        /// <returns>The response from the BatchGetStandardsControlAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetStandardsControlAssociations">REST API Reference for BatchGetStandardsControlAssociations Operation</seealso>
        public virtual BatchGetStandardsControlAssociationsResponse BatchGetStandardsControlAssociations(BatchGetStandardsControlAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetStandardsControlAssociationsResponseUnmarshaller.Instance;

            return Invoke<BatchGetStandardsControlAssociationsResponse>(request, options);
        }
#else
        internal virtual BatchGetStandardsControlAssociationsResponse BatchGetStandardsControlAssociations(BatchGetStandardsControlAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetStandardsControlAssociationsResponseUnmarshaller.Instance;

            return Invoke<BatchGetStandardsControlAssociationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// For a batch of security controls and standards, identifies whether each control is
        /// currently enabled or disabled in a standard. 
        /// 
        ///  
        /// <para>
        ///  Calls to this operation return a <c>RESOURCE_NOT_FOUND_EXCEPTION</c> error when the
        /// standard subscription for the association has a <c>NOT_READY_FOR_UPDATES</c> value
        /// for <c>StandardsControlsUpdatable</c>. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchGetStandardsControlAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchGetStandardsControlAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchGetStandardsControlAssociations">REST API Reference for BatchGetStandardsControlAssociations Operation</seealso>
        public virtual Task<BatchGetStandardsControlAssociationsResponse> BatchGetStandardsControlAssociationsAsync(BatchGetStandardsControlAssociationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchGetStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchGetStandardsControlAssociationsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchGetStandardsControlAssociationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Imports security findings generated by a finding provider into Security Hub CSPM.
        /// This action is requested by the finding provider to import its findings into Security
        /// Hub CSPM.
        /// 
        ///  
        /// <para>
        ///  <c>BatchImportFindings</c> must be called by one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The Amazon Web Services account that is associated with a finding if you are using
        /// the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-custom-providers.html#securityhub-custom-providers-bfi-reqs">default
        /// product ARN</a> or are a partner sending findings from within a customer's Amazon
        /// Web Services account. In these cases, the identifier of the account that you are calling
        /// <c>BatchImportFindings</c> from needs to be the same as the <c>AwsAccountId</c> attribute
        /// for the finding.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An Amazon Web Services account that Security Hub CSPM has allow-listed for an official
        /// partner integration. In this case, you can call <c>BatchImportFindings</c> from the
        /// allow-listed account and send findings from different customer accounts in the same
        /// batch.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The maximum allowed size for a finding is 240 Kb. An error is returned for any finding
        /// larger than 240 Kb.
        /// </para>
        ///  
        /// <para>
        /// After a finding is created, <c>BatchImportFindings</c> cannot be used to update the
        /// following finding fields and objects, which Security Hub CSPM customers use to manage
        /// their investigation workflow.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Note</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UserDefinedFields</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>VerificationState</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Workflow</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Finding providers also should not use <c>BatchImportFindings</c> to update the following
        /// attributes.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Confidence</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Criticality</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RelatedFindings</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Severity</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Types</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Instead, finding providers use <c>FindingProviderFields</c> to provide values for
        /// these attributes.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchImportFindings service method.</param>
        /// <returns>The response from the BatchImportFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchImportFindings">REST API Reference for BatchImportFindings Operation</seealso>
        public virtual BatchImportFindingsResponse BatchImportFindings(BatchImportFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchImportFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchImportFindingsResponseUnmarshaller.Instance;

            return Invoke<BatchImportFindingsResponse>(request, options);
        }
#else
        internal virtual BatchImportFindingsResponse BatchImportFindings(BatchImportFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchImportFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchImportFindingsResponseUnmarshaller.Instance;

            return Invoke<BatchImportFindingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Imports security findings generated by a finding provider into Security Hub CSPM.
        /// This action is requested by the finding provider to import its findings into Security
        /// Hub CSPM.
        /// 
        ///  
        /// <para>
        ///  <c>BatchImportFindings</c> must be called by one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The Amazon Web Services account that is associated with a finding if you are using
        /// the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-custom-providers.html#securityhub-custom-providers-bfi-reqs">default
        /// product ARN</a> or are a partner sending findings from within a customer's Amazon
        /// Web Services account. In these cases, the identifier of the account that you are calling
        /// <c>BatchImportFindings</c> from needs to be the same as the <c>AwsAccountId</c> attribute
        /// for the finding.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An Amazon Web Services account that Security Hub CSPM has allow-listed for an official
        /// partner integration. In this case, you can call <c>BatchImportFindings</c> from the
        /// allow-listed account and send findings from different customer accounts in the same
        /// batch.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The maximum allowed size for a finding is 240 Kb. An error is returned for any finding
        /// larger than 240 Kb.
        /// </para>
        ///  
        /// <para>
        /// After a finding is created, <c>BatchImportFindings</c> cannot be used to update the
        /// following finding fields and objects, which Security Hub CSPM customers use to manage
        /// their investigation workflow.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Note</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UserDefinedFields</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>VerificationState</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Workflow</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Finding providers also should not use <c>BatchImportFindings</c> to update the following
        /// attributes.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Confidence</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Criticality</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RelatedFindings</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Severity</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Types</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Instead, finding providers use <c>FindingProviderFields</c> to provide values for
        /// these attributes.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchImportFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchImportFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchImportFindings">REST API Reference for BatchImportFindings Operation</seealso>
        public virtual Task<BatchImportFindingsResponse> BatchImportFindingsAsync(BatchImportFindingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchImportFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchImportFindingsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchImportFindingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates one or more automation rules based on rule Amazon Resource Names (ARNs) and
        /// input parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateAutomationRules service method.</param>
        /// <returns>The response from the BatchUpdateAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateAutomationRules">REST API Reference for BatchUpdateAutomationRules Operation</seealso>
        public virtual BatchUpdateAutomationRulesResponse BatchUpdateAutomationRules(BatchUpdateAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateAutomationRulesResponse>(request, options);
        }
#else
        internal virtual BatchUpdateAutomationRulesResponse BatchUpdateAutomationRules(BatchUpdateAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateAutomationRulesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates one or more automation rules based on rule Amazon Resource Names (ARNs) and
        /// input parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateAutomationRules service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchUpdateAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateAutomationRules">REST API Reference for BatchUpdateAutomationRules Operation</seealso>
        public virtual Task<BatchUpdateAutomationRulesResponse> BatchUpdateAutomationRulesAsync(BatchUpdateAutomationRulesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateAutomationRulesResponseUnmarshaller.Instance;

            return InvokeAsync<BatchUpdateAutomationRulesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Used by Security Hub CSPM customers to update information about their investigation
        /// into one or more findings. Requested by administrator accounts or member accounts.
        /// Administrator accounts can update findings for their account and their member accounts.
        /// A member account can update findings only for their own account. Administrator and
        /// member accounts can use this operation to update the following fields and objects
        /// for one or more findings: 
        /// 
        ///  <ul> <li> 
        /// <para>
        ///  <c>Confidence</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Criticality</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Note</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RelatedFindings</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Severity</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Types</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UserDefinedFields</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>VerificationState</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Workflow</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  If you use this operation to update a finding, your updates don’t affect the value
        /// for the <c>UpdatedAt</c> field of the finding. Also note that it can take several
        /// minutes for Security Hub CSPM to process your request and update each finding specified
        /// in the request. 
        /// </para>
        ///  
        /// <para>
        ///  You can configure IAM policies to restrict access to fields and field values. For
        /// example, you might not want member accounts to be able to suppress findings or change
        /// the finding severity. For more information see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/finding-update-batchupdatefindings.html#batchupdatefindings-configure-access">Configuring
        /// access to BatchUpdateFindings</a> in the <i>Security Hub CSPM User Guide</i>. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateFindings service method.</param>
        /// <returns>The response from the BatchUpdateFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateFindings">REST API Reference for BatchUpdateFindings Operation</seealso>
        public virtual BatchUpdateFindingsResponse BatchUpdateFindings(BatchUpdateFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateFindingsResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateFindingsResponse>(request, options);
        }
#else
        internal virtual BatchUpdateFindingsResponse BatchUpdateFindings(BatchUpdateFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateFindingsResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateFindingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Used by Security Hub CSPM customers to update information about their investigation
        /// into one or more findings. Requested by administrator accounts or member accounts.
        /// Administrator accounts can update findings for their account and their member accounts.
        /// A member account can update findings only for their own account. Administrator and
        /// member accounts can use this operation to update the following fields and objects
        /// for one or more findings: 
        /// 
        ///  <ul> <li> 
        /// <para>
        ///  <c>Confidence</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Criticality</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Note</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RelatedFindings</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Severity</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Types</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UserDefinedFields</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>VerificationState</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Workflow</c> 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  If you use this operation to update a finding, your updates don’t affect the value
        /// for the <c>UpdatedAt</c> field of the finding. Also note that it can take several
        /// minutes for Security Hub CSPM to process your request and update each finding specified
        /// in the request. 
        /// </para>
        ///  
        /// <para>
        ///  You can configure IAM policies to restrict access to fields and field values. For
        /// example, you might not want member accounts to be able to suppress findings or change
        /// the finding severity. For more information see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/finding-update-batchupdatefindings.html#batchupdatefindings-configure-access">Configuring
        /// access to BatchUpdateFindings</a> in the <i>Security Hub CSPM User Guide</i>. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchUpdateFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateFindings">REST API Reference for BatchUpdateFindings Operation</seealso>
        public virtual Task<BatchUpdateFindingsResponse> BatchUpdateFindingsAsync(BatchUpdateFindingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateFindingsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchUpdateFindingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates information about a customer's investigation into a finding. Delegated administrator
        /// accounts can update findings for their account and their member accounts. Member accounts
        /// can update findings for their own account.
        /// 
        ///  
        /// <para>
        ///  <c>BatchUpdateFindings</c> and <c>BatchUpdateFindingsV2</c> both use <c>securityhub:BatchUpdateFindings</c>
        /// in the <c>Action</c> element of an IAM policy statement. You must have permission
        /// to perform the <c>securityhub:BatchUpdateFindings</c> action. You can configure IAM
        /// policies to restrict access to specific finding fields or field values by using the
        /// <c>securityhub:OCSFSyntaxPath/&lt;fieldName&gt;</c> condition key, where <c>&lt;fieldName&gt;</c>
        /// is one of the following supported fields: <c>SeverityId</c>, <c>StatusId</c>, or <c>Comment</c>.
        /// </para>
        ///  
        /// <para>
        /// To prevent a user from updating a specific field, use a <c>Null</c> condition with
        /// <c>securityhub:OCSFSyntaxPath/&lt;fieldName&gt;</c> set to <c>"false"</c>. To prevent
        /// a user from setting a field to a specific value, use a <c>StringEquals</c> condition
        /// with <c>securityhub:OCSFSyntaxPath/&lt;fieldName&gt;</c> set to the disallowed value
        /// or list of values.
        /// </para>
        ///  
        /// <para>
        /// Updates from <c>BatchUpdateFindingsV2</c> don't affect the value of <c>finding_info.modified_time</c>,
        /// <c>finding_info.modified_time_dt</c>, <c>time</c>, or <c>time_dt</c> for a finding.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateFindingsV2 service method.</param>
        /// <returns>The response from the BatchUpdateFindingsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateFindingsV2">REST API Reference for BatchUpdateFindingsV2 Operation</seealso>
        public virtual BatchUpdateFindingsV2Response BatchUpdateFindingsV2(BatchUpdateFindingsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateFindingsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateFindingsV2ResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateFindingsV2Response>(request, options);
        }
#else
        internal virtual BatchUpdateFindingsV2Response BatchUpdateFindingsV2(BatchUpdateFindingsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateFindingsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateFindingsV2ResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateFindingsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Updates information about a customer's investigation into a finding. Delegated administrator
        /// accounts can update findings for their account and their member accounts. Member accounts
        /// can update findings for their own account.
        /// 
        ///  
        /// <para>
        ///  <c>BatchUpdateFindings</c> and <c>BatchUpdateFindingsV2</c> both use <c>securityhub:BatchUpdateFindings</c>
        /// in the <c>Action</c> element of an IAM policy statement. You must have permission
        /// to perform the <c>securityhub:BatchUpdateFindings</c> action. You can configure IAM
        /// policies to restrict access to specific finding fields or field values by using the
        /// <c>securityhub:OCSFSyntaxPath/&lt;fieldName&gt;</c> condition key, where <c>&lt;fieldName&gt;</c>
        /// is one of the following supported fields: <c>SeverityId</c>, <c>StatusId</c>, or <c>Comment</c>.
        /// </para>
        ///  
        /// <para>
        /// To prevent a user from updating a specific field, use a <c>Null</c> condition with
        /// <c>securityhub:OCSFSyntaxPath/&lt;fieldName&gt;</c> set to <c>"false"</c>. To prevent
        /// a user from setting a field to a specific value, use a <c>StringEquals</c> condition
        /// with <c>securityhub:OCSFSyntaxPath/&lt;fieldName&gt;</c> set to the disallowed value
        /// or list of values.
        /// </para>
        ///  
        /// <para>
        /// Updates from <c>BatchUpdateFindingsV2</c> don't affect the value of <c>finding_info.modified_time</c>,
        /// <c>finding_info.modified_time_dt</c>, <c>time</c>, or <c>time_dt</c> for a finding.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateFindingsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchUpdateFindingsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateFindingsV2">REST API Reference for BatchUpdateFindingsV2 Operation</seealso>
        public virtual Task<BatchUpdateFindingsV2Response> BatchUpdateFindingsV2Async(BatchUpdateFindingsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateFindingsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateFindingsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<BatchUpdateFindingsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// For a batch of security controls and standards, this operation updates the enablement
        /// status of a control in a standard.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateStandardsControlAssociations service method.</param>
        /// <returns>The response from the BatchUpdateStandardsControlAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateStandardsControlAssociations">REST API Reference for BatchUpdateStandardsControlAssociations Operation</seealso>
        public virtual BatchUpdateStandardsControlAssociationsResponse BatchUpdateStandardsControlAssociations(BatchUpdateStandardsControlAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateStandardsControlAssociationsResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateStandardsControlAssociationsResponse>(request, options);
        }
#else
        internal virtual BatchUpdateStandardsControlAssociationsResponse BatchUpdateStandardsControlAssociations(BatchUpdateStandardsControlAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateStandardsControlAssociationsResponseUnmarshaller.Instance;

            return Invoke<BatchUpdateStandardsControlAssociationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// For a batch of security controls and standards, this operation updates the enablement
        /// status of a control in a standard.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchUpdateStandardsControlAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchUpdateStandardsControlAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/BatchUpdateStandardsControlAssociations">REST API Reference for BatchUpdateStandardsControlAssociations Operation</seealso>
        public virtual Task<BatchUpdateStandardsControlAssociationsResponse> BatchUpdateStandardsControlAssociationsAsync(BatchUpdateStandardsControlAssociationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchUpdateStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchUpdateStandardsControlAssociationsResponseUnmarshaller.Instance;

            return InvokeAsync<BatchUpdateStandardsControlAssociationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a findings export job that is in progress. Security Hub transitions a running
        /// job to the <c>CANCELLED</c> state and returns the <c>ExportJobId</c> and its new <c>Status</c>.
        /// Canceling a job that is already in the <c>CANCELLED</c> state succeeds and returns
        /// the same result, so you can safely retry a cancel request.
        /// 
        ///  
        /// <para>
        /// You can't cancel an export job that has already reached a terminal <c>SUCCEEDED</c>
        /// or <c>FAILED</c> state; in that case, this operation returns a <c>ConflictException</c>.
        /// If no export job matches the <c>ExportJobId</c> that you provide, this operation returns
        /// a <c>ResourceNotFoundException</c>.
        /// </para>
        ///  
        /// <para>
        /// The <c>Status</c> value returned by this operation reflects the cancellation immediately,
        /// even though the job can take a short time to stop completely.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelExportJobV2 service method.</param>
        /// <returns>The response from the CancelExportJobV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CancelExportJobV2">REST API Reference for CancelExportJobV2 Operation</seealso>
        public virtual CancelExportJobV2Response CancelExportJobV2(CancelExportJobV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelExportJobV2ResponseUnmarshaller.Instance;

            return Invoke<CancelExportJobV2Response>(request, options);
        }
#else
        internal virtual CancelExportJobV2Response CancelExportJobV2(CancelExportJobV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelExportJobV2ResponseUnmarshaller.Instance;

            return Invoke<CancelExportJobV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Cancels a findings export job that is in progress. Security Hub transitions a running
        /// job to the <c>CANCELLED</c> state and returns the <c>ExportJobId</c> and its new <c>Status</c>.
        /// Canceling a job that is already in the <c>CANCELLED</c> state succeeds and returns
        /// the same result, so you can safely retry a cancel request.
        /// 
        ///  
        /// <para>
        /// You can't cancel an export job that has already reached a terminal <c>SUCCEEDED</c>
        /// or <c>FAILED</c> state; in that case, this operation returns a <c>ConflictException</c>.
        /// If no export job matches the <c>ExportJobId</c> that you provide, this operation returns
        /// a <c>ResourceNotFoundException</c>.
        /// </para>
        ///  
        /// <para>
        /// The <c>Status</c> value returned by this operation reflects the cancellation immediately,
        /// even though the job can take a short time to stop completely.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelExportJobV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelExportJobV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CancelExportJobV2">REST API Reference for CancelExportJobV2 Operation</seealso>
        public virtual Task<CancelExportJobV2Response> CancelExportJobV2Async(CancelExportJobV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelExportJobV2ResponseUnmarshaller.Instance;

            return InvokeAsync<CancelExportJobV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a custom action target in Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can use custom actions on findings and insights in Security Hub CSPM to trigger
        /// target actions in Amazon CloudWatch Events.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateActionTarget service method.</param>
        /// <returns>The response from the CreateActionTarget service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateActionTarget">REST API Reference for CreateActionTarget Operation</seealso>
        public virtual CreateActionTargetResponse CreateActionTarget(CreateActionTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateActionTargetResponseUnmarshaller.Instance;

            return Invoke<CreateActionTargetResponse>(request, options);
        }
#else
        internal virtual CreateActionTargetResponse CreateActionTarget(CreateActionTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateActionTargetResponseUnmarshaller.Instance;

            return Invoke<CreateActionTargetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a custom action target in Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can use custom actions on findings and insights in Security Hub CSPM to trigger
        /// target actions in Amazon CloudWatch Events.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateActionTarget service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateActionTarget service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateActionTarget">REST API Reference for CreateActionTarget Operation</seealso>
        public virtual Task<CreateActionTargetResponse> CreateActionTargetAsync(CreateActionTargetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateActionTargetResponseUnmarshaller.Instance;

            return InvokeAsync<CreateActionTargetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables aggregation across Amazon Web Services Regions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAggregatorV2 service method.</param>
        /// <returns>The response from the CreateAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateAggregatorV2">REST API Reference for CreateAggregatorV2 Operation</seealso>
        public virtual CreateAggregatorV2Response CreateAggregatorV2(CreateAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<CreateAggregatorV2Response>(request, options);
        }
#else
        internal virtual CreateAggregatorV2Response CreateAggregatorV2(CreateAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<CreateAggregatorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Enables aggregation across Amazon Web Services Regions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAggregatorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateAggregatorV2">REST API Reference for CreateAggregatorV2 Operation</seealso>
        public virtual Task<CreateAggregatorV2Response> CreateAggregatorV2Async(CreateAggregatorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAggregatorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAggregatorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an automation rule based on input parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAutomationRule service method.</param>
        /// <returns>The response from the CreateAutomationRule service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateAutomationRule">REST API Reference for CreateAutomationRule Operation</seealso>
        public virtual CreateAutomationRuleResponse CreateAutomationRule(CreateAutomationRuleRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAutomationRuleRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAutomationRuleResponseUnmarshaller.Instance;

            return Invoke<CreateAutomationRuleResponse>(request, options);
        }
#else
        internal virtual CreateAutomationRuleResponse CreateAutomationRule(CreateAutomationRuleRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAutomationRuleRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAutomationRuleResponseUnmarshaller.Instance;

            return Invoke<CreateAutomationRuleResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an automation rule based on input parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAutomationRule service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAutomationRule service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateAutomationRule">REST API Reference for CreateAutomationRule Operation</seealso>
        public virtual Task<CreateAutomationRuleResponse> CreateAutomationRuleAsync(CreateAutomationRuleRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAutomationRuleRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAutomationRuleResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAutomationRuleResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a V2 automation rule.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAutomationRuleV2 service method.</param>
        /// <returns>The response from the CreateAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateAutomationRuleV2">REST API Reference for CreateAutomationRuleV2 Operation</seealso>
        public virtual CreateAutomationRuleV2Response CreateAutomationRuleV2(CreateAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<CreateAutomationRuleV2Response>(request, options);
        }
#else
        internal virtual CreateAutomationRuleV2Response CreateAutomationRuleV2(CreateAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<CreateAutomationRuleV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Creates a V2 automation rule.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAutomationRuleV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateAutomationRuleV2">REST API Reference for CreateAutomationRuleV2 Operation</seealso>
        public virtual Task<CreateAutomationRuleV2Response> CreateAutomationRuleV2Async(CreateAutomationRuleV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAutomationRuleV2ResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAutomationRuleV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a configuration policy with the defined configuration. Only the Security
        /// Hub CSPM delegated administrator can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConfigurationPolicy service method.</param>
        /// <returns>The response from the CreateConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateConfigurationPolicy">REST API Reference for CreateConfigurationPolicy Operation</seealso>
        public virtual CreateConfigurationPolicyResponse CreateConfigurationPolicy(CreateConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<CreateConfigurationPolicyResponse>(request, options);
        }
#else
        internal virtual CreateConfigurationPolicyResponse CreateConfigurationPolicy(CreateConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<CreateConfigurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a configuration policy with the defined configuration. Only the Security
        /// Hub CSPM delegated administrator can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConfigurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateConfigurationPolicy">REST API Reference for CreateConfigurationPolicy Operation</seealso>
        public virtual Task<CreateConfigurationPolicyResponse> CreateConfigurationPolicyAsync(CreateConfigurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConfigurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<CreateConfigurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a connector to a third-party cloud provider in Security Hub CSPM. A connector
        /// establishes a connection between Security Hub CSPM and a third-party cloud provider,
        /// enabling Security Hub CSPM to ingest security findings and resource data from the
        /// connected environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnector service method.</param>
        /// <returns>The response from the CreateConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateConnector">REST API Reference for CreateConnector Operation</seealso>
        public virtual CreateConnectorResponse CreateConnector(CreateConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectorResponseUnmarshaller.Instance;

            return Invoke<CreateConnectorResponse>(request, options);
        }
#else
        internal virtual CreateConnectorResponse CreateConnector(CreateConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectorResponseUnmarshaller.Instance;

            return Invoke<CreateConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a connector to a third-party cloud provider in Security Hub CSPM. A connector
        /// establishes a connection between Security Hub CSPM and a third-party cloud provider,
        /// enabling Security Hub CSPM to ingest security findings and resource data from the
        /// connected environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateConnector">REST API Reference for CreateConnector Operation</seealso>
        public virtual Task<CreateConnectorResponse> CreateConnectorAsync(CreateConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<CreateConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to create a connectorV2 based on input parameters.
        /// 
        ///  
        /// <para>
        /// To create an Azure connector, the Security Hub Essentials plan must be enabled for
        /// your account. Otherwise, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnectorV2 service method.</param>
        /// <returns>The response from the CreateConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateConnectorV2">REST API Reference for CreateConnectorV2 Operation</seealso>
        public virtual CreateConnectorV2Response CreateConnectorV2(CreateConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<CreateConnectorV2Response>(request, options);
        }
#else
        internal virtual CreateConnectorV2Response CreateConnectorV2(CreateConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<CreateConnectorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to create a connectorV2 based on input parameters.
        /// 
        ///  
        /// <para>
        /// To create an Azure connector, the Security Hub Essentials plan must be enabled for
        /// your account. Otherwise, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateConnectorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateConnectorV2">REST API Reference for CreateConnectorV2 Operation</seealso>
        public virtual Task<CreateConnectorV2Response> CreateConnectorV2Async(CreateConnectorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateConnectorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<CreateConnectorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Used to enable cross-Region aggregation. This operation can be invoked from the home
        /// Region only.
        /// </para>
        ///  
        /// <para>
        /// For information about how cross-Region aggregation works, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/finding-aggregation.html">Understanding
        /// cross-Region aggregation in Security Hub CSPM</a> in the <i>Security Hub CSPM User
        /// Guide</i>. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateFindingAggregator service method.</param>
        /// <returns>The response from the CreateFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateFindingAggregator">REST API Reference for CreateFindingAggregator Operation</seealso>
        public virtual CreateFindingAggregatorResponse CreateFindingAggregator(CreateFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<CreateFindingAggregatorResponse>(request, options);
        }
#else
        internal virtual CreateFindingAggregatorResponse CreateFindingAggregator(CreateFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<CreateFindingAggregatorResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Used to enable cross-Region aggregation. This operation can be invoked from the home
        /// Region only.
        /// </para>
        ///  
        /// <para>
        /// For information about how cross-Region aggregation works, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/finding-aggregation.html">Understanding
        /// cross-Region aggregation in Security Hub CSPM</a> in the <i>Security Hub CSPM User
        /// Guide</i>. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateFindingAggregator service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateFindingAggregator">REST API Reference for CreateFindingAggregator Operation</seealso>
        public virtual Task<CreateFindingAggregatorResponse> CreateFindingAggregatorAsync(CreateFindingAggregatorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateFindingAggregatorResponseUnmarshaller.Instance;

            return InvokeAsync<CreateFindingAggregatorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a custom insight in Security Hub CSPM. An insight is a consolidation of findings
        /// that relate to a security issue that requires attention or remediation.
        /// 
        ///  
        /// <para>
        /// To group the related findings in the insight, use the <c>GroupByAttribute</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInsight service method.</param>
        /// <returns>The response from the CreateInsight service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateInsight">REST API Reference for CreateInsight Operation</seealso>
        public virtual CreateInsightResponse CreateInsight(CreateInsightRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInsightResponseUnmarshaller.Instance;

            return Invoke<CreateInsightResponse>(request, options);
        }
#else
        internal virtual CreateInsightResponse CreateInsight(CreateInsightRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInsightResponseUnmarshaller.Instance;

            return Invoke<CreateInsightResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a custom insight in Security Hub CSPM. An insight is a consolidation of findings
        /// that relate to a security issue that requires attention or remediation.
        /// 
        ///  
        /// <para>
        /// To group the related findings in the insight, use the <c>GroupByAttribute</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateInsight service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateInsight service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateInsight">REST API Reference for CreateInsight Operation</seealso>
        public virtual Task<CreateInsightResponse> CreateInsightAsync(CreateInsightRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateInsightResponseUnmarshaller.Instance;

            return InvokeAsync<CreateInsightResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a member association in Security Hub CSPM between the specified accounts and
        /// the account used to make the request, which is the administrator account. If you are
        /// integrated with Organizations, then the administrator account is designated by the
        /// organization management account.
        /// 
        ///  
        /// <para>
        ///  <c>CreateMembers</c> is always used to add accounts that are not organization members.
        /// </para>
        ///  
        /// <para>
        /// For accounts that are managed using Organizations, <c>CreateMembers</c> is only used
        /// in the following cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Security Hub CSPM is not configured to automatically add new organization accounts.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The account was disassociated or deleted in Security Hub CSPM.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This action can only be used by an account that has Security Hub CSPM enabled. To
        /// enable Security Hub CSPM, you can use the <c>EnableSecurityHub</c> operation.
        /// </para>
        ///  
        /// <para>
        /// For accounts that are not organization members, you create the account association
        /// and then send an invitation to the member account. To send the invitation, you use
        /// the <c>InviteMembers</c> operation. If the account owner accepts the invitation, the
        /// account becomes a member account in Security Hub CSPM.
        /// </para>
        ///  
        /// <para>
        /// Accounts that are managed using Organizations don't receive an invitation. They automatically
        /// become a member account in Security Hub CSPM.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the organization account does not have Security Hub CSPM enabled, then Security
        /// Hub CSPM and the default standards are automatically enabled. Note that Security Hub
        /// CSPM cannot be enabled automatically for the organization management account. The
        /// organization management account must enable Security Hub CSPM before the administrator
        /// account enables it as a member account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For organization accounts that already have Security Hub CSPM enabled, Security Hub
        /// CSPM does not make any other changes to those accounts. It does not change their enabled
        /// standards or controls.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// A permissions policy is added that permits the administrator account to view the findings
        /// generated in the member account.
        /// </para>
        ///  
        /// <para>
        /// To remove the association between the administrator and member accounts, use the <c>DisassociateFromMasterAccount</c>
        /// or <c>DisassociateMembers</c> operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateMembers service method.</param>
        /// <returns>The response from the CreateMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateMembers">REST API Reference for CreateMembers Operation</seealso>
        public virtual CreateMembersResponse CreateMembers(CreateMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateMembersResponseUnmarshaller.Instance;

            return Invoke<CreateMembersResponse>(request, options);
        }
#else
        internal virtual CreateMembersResponse CreateMembers(CreateMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateMembersResponseUnmarshaller.Instance;

            return Invoke<CreateMembersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a member association in Security Hub CSPM between the specified accounts and
        /// the account used to make the request, which is the administrator account. If you are
        /// integrated with Organizations, then the administrator account is designated by the
        /// organization management account.
        /// 
        ///  
        /// <para>
        ///  <c>CreateMembers</c> is always used to add accounts that are not organization members.
        /// </para>
        ///  
        /// <para>
        /// For accounts that are managed using Organizations, <c>CreateMembers</c> is only used
        /// in the following cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Security Hub CSPM is not configured to automatically add new organization accounts.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The account was disassociated or deleted in Security Hub CSPM.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This action can only be used by an account that has Security Hub CSPM enabled. To
        /// enable Security Hub CSPM, you can use the <c>EnableSecurityHub</c> operation.
        /// </para>
        ///  
        /// <para>
        /// For accounts that are not organization members, you create the account association
        /// and then send an invitation to the member account. To send the invitation, you use
        /// the <c>InviteMembers</c> operation. If the account owner accepts the invitation, the
        /// account becomes a member account in Security Hub CSPM.
        /// </para>
        ///  
        /// <para>
        /// Accounts that are managed using Organizations don't receive an invitation. They automatically
        /// become a member account in Security Hub CSPM.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the organization account does not have Security Hub CSPM enabled, then Security
        /// Hub CSPM and the default standards are automatically enabled. Note that Security Hub
        /// CSPM cannot be enabled automatically for the organization management account. The
        /// organization management account must enable Security Hub CSPM before the administrator
        /// account enables it as a member account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For organization accounts that already have Security Hub CSPM enabled, Security Hub
        /// CSPM does not make any other changes to those accounts. It does not change their enabled
        /// standards or controls.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// A permissions policy is added that permits the administrator account to view the findings
        /// generated in the member account.
        /// </para>
        ///  
        /// <para>
        /// To remove the association between the administrator and member accounts, use the <c>DisassociateFromMasterAccount</c>
        /// or <c>DisassociateMembers</c> operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateMembers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateMembers">REST API Reference for CreateMembers Operation</seealso>
        public virtual Task<CreateMembersResponse> CreateMembersAsync(CreateMembersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateMembersResponseUnmarshaller.Instance;

            return InvokeAsync<CreateMembersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a provider deployment. A provider deployment is a configuration that you can
        /// deploy to the accounts in your organization. It deploys one capability of an Extended
        /// plan product.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. For
        /// more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
        /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProviderDeployment service method.</param>
        /// <returns>The response from the CreateProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateProviderDeployment">REST API Reference for CreateProviderDeployment Operation</seealso>
        public virtual CreateProviderDeploymentResponse CreateProviderDeployment(CreateProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<CreateProviderDeploymentResponse>(request, options);
        }
#else
        internal virtual CreateProviderDeploymentResponse CreateProviderDeployment(CreateProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<CreateProviderDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a provider deployment. A provider deployment is a configuration that you can
        /// deploy to the accounts in your organization. It deploys one capability of an Extended
        /// plan product.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. For
        /// more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
        /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProviderDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateProviderDeployment">REST API Reference for CreateProviderDeployment Operation</seealso>
        public virtual Task<CreateProviderDeploymentResponse> CreateProviderDeploymentAsync(CreateProviderDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProviderDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProviderDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a provider tenant for an Extended plan product. A provider tenant registers
        /// your organization with the provider of the product. Security Hub sends the tenant
        /// data to the provider, and the provider provisions your tenant.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. Your
        /// organization can have only one tenant for each product. For more information, see
        /// <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
        /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProviderTenant service method.</param>
        /// <returns>The response from the CreateProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateProviderTenant">REST API Reference for CreateProviderTenant Operation</seealso>
        public virtual CreateProviderTenantResponse CreateProviderTenant(CreateProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProviderTenantResponseUnmarshaller.Instance;

            return Invoke<CreateProviderTenantResponse>(request, options);
        }
#else
        internal virtual CreateProviderTenantResponse CreateProviderTenant(CreateProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProviderTenantResponseUnmarshaller.Instance;

            return Invoke<CreateProviderTenantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a provider tenant for an Extended plan product. A provider tenant registers
        /// your organization with the provider of the product. Security Hub sends the tenant
        /// data to the provider, and the provider provisions your tenant.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. Your
        /// organization can have only one tenant for each product. For more information, see
        /// <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
        /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateProviderTenant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateProviderTenant">REST API Reference for CreateProviderTenant Operation</seealso>
        public virtual Task<CreateProviderTenantResponse> CreateProviderTenantAsync(CreateProviderTenantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateProviderTenantResponseUnmarshaller.Instance;

            return InvokeAsync<CreateProviderTenantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to create a ticket in the chosen ITSM based on finding information
        /// for the provided finding metadata UID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTicketV2 service method.</param>
        /// <returns>The response from the CreateTicketV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateTicketV2">REST API Reference for CreateTicketV2 Operation</seealso>
        public virtual CreateTicketV2Response CreateTicketV2(CreateTicketV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTicketV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTicketV2ResponseUnmarshaller.Instance;

            return Invoke<CreateTicketV2Response>(request, options);
        }
#else
        internal virtual CreateTicketV2Response CreateTicketV2(CreateTicketV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTicketV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTicketV2ResponseUnmarshaller.Instance;

            return Invoke<CreateTicketV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to create a ticket in the chosen ITSM based on finding information
        /// for the provided finding metadata UID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTicketV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTicketV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/CreateTicketV2">REST API Reference for CreateTicketV2 Operation</seealso>
        public virtual Task<CreateTicketV2Response> CreateTicketV2Async(CreateTicketV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTicketV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTicketV2ResponseUnmarshaller.Instance;

            return InvokeAsync<CreateTicketV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Declines invitations to become a Security Hub CSPM member account.
        /// </para>
        ///  
        /// <para>
        /// A prospective member account uses this operation to decline an invitation to become
        /// a member.
        /// </para>
        ///  
        /// <para>
        /// Only member accounts that aren't part of an Amazon Web Services organization should
        /// use this operation. Organization accounts don't receive invitations.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeclineInvitations service method.</param>
        /// <returns>The response from the DeclineInvitations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeclineInvitations">REST API Reference for DeclineInvitations Operation</seealso>
        public virtual DeclineInvitationsResponse DeclineInvitations(DeclineInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeclineInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeclineInvitationsResponseUnmarshaller.Instance;

            return Invoke<DeclineInvitationsResponse>(request, options);
        }
#else
        internal virtual DeclineInvitationsResponse DeclineInvitations(DeclineInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeclineInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeclineInvitationsResponseUnmarshaller.Instance;

            return Invoke<DeclineInvitationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Declines invitations to become a Security Hub CSPM member account.
        /// </para>
        ///  
        /// <para>
        /// A prospective member account uses this operation to decline an invitation to become
        /// a member.
        /// </para>
        ///  
        /// <para>
        /// Only member accounts that aren't part of an Amazon Web Services organization should
        /// use this operation. Organization accounts don't receive invitations.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeclineInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeclineInvitations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeclineInvitations">REST API Reference for DeclineInvitations Operation</seealso>
        public virtual Task<DeclineInvitationsResponse> DeclineInvitationsAsync(DeclineInvitationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeclineInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeclineInvitationsResponseUnmarshaller.Instance;

            return InvokeAsync<DeclineInvitationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a custom action target from Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// Deleting a custom action target does not affect any findings or insights that were
        /// already sent to Amazon CloudWatch Events using the custom action.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteActionTarget service method.</param>
        /// <returns>The response from the DeleteActionTarget service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteActionTarget">REST API Reference for DeleteActionTarget Operation</seealso>
        public virtual DeleteActionTargetResponse DeleteActionTarget(DeleteActionTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteActionTargetResponseUnmarshaller.Instance;

            return Invoke<DeleteActionTargetResponse>(request, options);
        }
#else
        internal virtual DeleteActionTargetResponse DeleteActionTarget(DeleteActionTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteActionTargetResponseUnmarshaller.Instance;

            return Invoke<DeleteActionTargetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a custom action target from Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// Deleting a custom action target does not affect any findings or insights that were
        /// already sent to Amazon CloudWatch Events using the custom action.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteActionTarget service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteActionTarget service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteActionTarget">REST API Reference for DeleteActionTarget Operation</seealso>
        public virtual Task<DeleteActionTargetResponse> DeleteActionTargetAsync(DeleteActionTargetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteActionTargetResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteActionTargetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the Aggregator V2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAggregatorV2 service method.</param>
        /// <returns>The response from the DeleteAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteAggregatorV2">REST API Reference for DeleteAggregatorV2 Operation</seealso>
        public virtual DeleteAggregatorV2Response DeleteAggregatorV2(DeleteAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<DeleteAggregatorV2Response>(request, options);
        }
#else
        internal virtual DeleteAggregatorV2Response DeleteAggregatorV2(DeleteAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<DeleteAggregatorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the Aggregator V2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAggregatorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteAggregatorV2">REST API Reference for DeleteAggregatorV2 Operation</seealso>
        public virtual Task<DeleteAggregatorV2Response> DeleteAggregatorV2Async(DeleteAggregatorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAggregatorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAggregatorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a V2 automation rule.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAutomationRuleV2 service method.</param>
        /// <returns>The response from the DeleteAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteAutomationRuleV2">REST API Reference for DeleteAutomationRuleV2 Operation</seealso>
        public virtual DeleteAutomationRuleV2Response DeleteAutomationRuleV2(DeleteAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<DeleteAutomationRuleV2Response>(request, options);
        }
#else
        internal virtual DeleteAutomationRuleV2Response DeleteAutomationRuleV2(DeleteAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<DeleteAutomationRuleV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a V2 automation rule.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAutomationRuleV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteAutomationRuleV2">REST API Reference for DeleteAutomationRuleV2 Operation</seealso>
        public virtual Task<DeleteAutomationRuleV2Response> DeleteAutomationRuleV2Async(DeleteAutomationRuleV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAutomationRuleV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAutomationRuleV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a configuration policy. Only the Security Hub CSPM delegated administrator
        /// can invoke this operation from the home Region. For the deletion to succeed, you must
        /// first disassociate a configuration policy from target accounts, organizational units,
        /// or the root by invoking the <c>StartConfigurationPolicyDisassociation</c> operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConfigurationPolicy service method.</param>
        /// <returns>The response from the DeleteConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteConfigurationPolicy">REST API Reference for DeleteConfigurationPolicy Operation</seealso>
        public virtual DeleteConfigurationPolicyResponse DeleteConfigurationPolicy(DeleteConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteConfigurationPolicyResponse>(request, options);
        }
#else
        internal virtual DeleteConfigurationPolicyResponse DeleteConfigurationPolicy(DeleteConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteConfigurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a configuration policy. Only the Security Hub CSPM delegated administrator
        /// can invoke this operation from the home Region. For the deletion to succeed, you must
        /// first disassociate a configuration policy from target accounts, organizational units,
        /// or the root by invoking the <c>StartConfigurationPolicyDisassociation</c> operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConfigurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteConfigurationPolicy">REST API Reference for DeleteConfigurationPolicy Operation</seealso>
        public virtual Task<DeleteConfigurationPolicyResponse> DeleteConfigurationPolicyAsync(DeleteConfigurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConfigurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteConfigurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a CSPM connector. When you delete a connector, Security Hub CSPM stops ingesting
        /// findings and resource data from the connected cloud provider environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnector service method.</param>
        /// <returns>The response from the DeleteConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteConnector">REST API Reference for DeleteConnector Operation</seealso>
        public virtual DeleteConnectorResponse DeleteConnector(DeleteConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectorResponseUnmarshaller.Instance;

            return Invoke<DeleteConnectorResponse>(request, options);
        }
#else
        internal virtual DeleteConnectorResponse DeleteConnector(DeleteConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectorResponseUnmarshaller.Instance;

            return Invoke<DeleteConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a CSPM connector. When you delete a connector, Security Hub CSPM stops ingesting
        /// findings and resource data from the connected cloud provider environment.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteConnector">REST API Reference for DeleteConnector Operation</seealso>
        public virtual Task<DeleteConnectorResponse> DeleteConnectorAsync(DeleteConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to delete a connectorV2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnectorV2 service method.</param>
        /// <returns>The response from the DeleteConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteConnectorV2">REST API Reference for DeleteConnectorV2 Operation</seealso>
        public virtual DeleteConnectorV2Response DeleteConnectorV2(DeleteConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<DeleteConnectorV2Response>(request, options);
        }
#else
        internal virtual DeleteConnectorV2Response DeleteConnectorV2(DeleteConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<DeleteConnectorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to delete a connectorV2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteConnectorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteConnectorV2">REST API Reference for DeleteConnectorV2 Operation</seealso>
        public virtual Task<DeleteConnectorV2Response> DeleteConnectorV2Async(DeleteConnectorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteConnectorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteConnectorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Deletes a finding aggregator. When you delete the finding aggregator, you stop cross-Region
        /// aggregation. Finding replication stops occurring from the linked Regions to the home
        /// Region.
        /// </para>
        ///  
        /// <para>
        /// When you stop cross-Region aggregation, findings that were already replicated and
        /// sent to the home Region are still visible from the home Region. However, new findings
        /// and finding updates are no longer replicated and sent to the home Region. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteFindingAggregator service method.</param>
        /// <returns>The response from the DeleteFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteFindingAggregator">REST API Reference for DeleteFindingAggregator Operation</seealso>
        public virtual DeleteFindingAggregatorResponse DeleteFindingAggregator(DeleteFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<DeleteFindingAggregatorResponse>(request, options);
        }
#else
        internal virtual DeleteFindingAggregatorResponse DeleteFindingAggregator(DeleteFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<DeleteFindingAggregatorResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Deletes a finding aggregator. When you delete the finding aggregator, you stop cross-Region
        /// aggregation. Finding replication stops occurring from the linked Regions to the home
        /// Region.
        /// </para>
        ///  
        /// <para>
        /// When you stop cross-Region aggregation, findings that were already replicated and
        /// sent to the home Region are still visible from the home Region. However, new findings
        /// and finding updates are no longer replicated and sent to the home Region. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteFindingAggregator service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteFindingAggregator">REST API Reference for DeleteFindingAggregator Operation</seealso>
        public virtual Task<DeleteFindingAggregatorResponse> DeleteFindingAggregatorAsync(DeleteFindingAggregatorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteFindingAggregatorResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteFindingAggregatorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the insight specified by the <c>InsightArn</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInsight service method.</param>
        /// <returns>The response from the DeleteInsight service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteInsight">REST API Reference for DeleteInsight Operation</seealso>
        public virtual DeleteInsightResponse DeleteInsight(DeleteInsightRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInsightResponseUnmarshaller.Instance;

            return Invoke<DeleteInsightResponse>(request, options);
        }
#else
        internal virtual DeleteInsightResponse DeleteInsight(DeleteInsightRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInsightResponseUnmarshaller.Instance;

            return Invoke<DeleteInsightResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the insight specified by the <c>InsightArn</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInsight service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInsight service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteInsight">REST API Reference for DeleteInsight Operation</seealso>
        public virtual Task<DeleteInsightResponse> DeleteInsightAsync(DeleteInsightRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInsightResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteInsightResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Deletes invitations to become a Security Hub CSPM member account.
        /// </para>
        ///  
        /// <para>
        /// A Security Hub CSPM administrator account can use this operation to delete invitations
        /// sent to one or more prospective member accounts.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used to delete invitations that are sent to prospective member
        /// accounts that aren't part of an Amazon Web Services organization. Organization accounts
        /// don't receive invitations.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvitations service method.</param>
        /// <returns>The response from the DeleteInvitations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteInvitations">REST API Reference for DeleteInvitations Operation</seealso>
        public virtual DeleteInvitationsResponse DeleteInvitations(DeleteInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvitationsResponseUnmarshaller.Instance;

            return Invoke<DeleteInvitationsResponse>(request, options);
        }
#else
        internal virtual DeleteInvitationsResponse DeleteInvitations(DeleteInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvitationsResponseUnmarshaller.Instance;

            return Invoke<DeleteInvitationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Deletes invitations to become a Security Hub CSPM member account.
        /// </para>
        ///  
        /// <para>
        /// A Security Hub CSPM administrator account can use this operation to delete invitations
        /// sent to one or more prospective member accounts.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used to delete invitations that are sent to prospective member
        /// accounts that aren't part of an Amazon Web Services organization. Organization accounts
        /// don't receive invitations.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteInvitations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteInvitations">REST API Reference for DeleteInvitations Operation</seealso>
        public virtual Task<DeleteInvitationsResponse> DeleteInvitationsAsync(DeleteInvitationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteInvitationsResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteInvitationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified member accounts from Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can invoke this API only to delete accounts that became members through invitation.
        /// You can't invoke this API to delete accounts that belong to an Organizations organization.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteMembers service method.</param>
        /// <returns>The response from the DeleteMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteMembers">REST API Reference for DeleteMembers Operation</seealso>
        public virtual DeleteMembersResponse DeleteMembers(DeleteMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteMembersResponseUnmarshaller.Instance;

            return Invoke<DeleteMembersResponse>(request, options);
        }
#else
        internal virtual DeleteMembersResponse DeleteMembers(DeleteMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteMembersResponseUnmarshaller.Instance;

            return Invoke<DeleteMembersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified member accounts from Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can invoke this API only to delete accounts that became members through invitation.
        /// You can't invoke this API to delete accounts that belong to an Organizations organization.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteMembers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteMembers">REST API Reference for DeleteMembers Operation</seealso>
        public virtual Task<DeleteMembersResponse> DeleteMembersAsync(DeleteMembersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteMembersResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteMembersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a provider deployment and the resources that it deployed to the accounts in
        /// your organization. The deletion runs asynchronously. To check the progress, call <c>GetProviderDeployment</c>.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can't delete a deployment if its status is <c>DEPLOYING</c> or <c>DELETING</c>. If
        /// you started the deployment before, you also can't delete it if its status is <c>CAPABILITY_PROVISIONING_IN_PROGRESS</c>.
        /// For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-delete.html#securityhub-v2-extended-plan-deployment-delete-deployment">Deleting
        /// a deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProviderDeployment service method.</param>
        /// <returns>The response from the DeleteProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteProviderDeployment">REST API Reference for DeleteProviderDeployment Operation</seealso>
        public virtual DeleteProviderDeploymentResponse DeleteProviderDeployment(DeleteProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<DeleteProviderDeploymentResponse>(request, options);
        }
#else
        internal virtual DeleteProviderDeploymentResponse DeleteProviderDeployment(DeleteProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<DeleteProviderDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a provider deployment and the resources that it deployed to the accounts in
        /// your organization. The deletion runs asynchronously. To check the progress, call <c>GetProviderDeployment</c>.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can't delete a deployment if its status is <c>DEPLOYING</c> or <c>DELETING</c>. If
        /// you started the deployment before, you also can't delete it if its status is <c>CAPABILITY_PROVISIONING_IN_PROGRESS</c>.
        /// For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-delete.html#securityhub-v2-extended-plan-deployment-delete-deployment">Deleting
        /// a deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProviderDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteProviderDeployment">REST API Reference for DeleteProviderDeployment Operation</seealso>
        public virtual Task<DeleteProviderDeploymentResponse> DeleteProviderDeploymentAsync(DeleteProviderDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProviderDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProviderDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a provider tenant. Security Hub tells the provider to remove your sign-up.
        /// Delete all provider deployments of the tenant before you delete the tenant.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can't delete a tenant if its status is <c>PROVIDER_PROVISIONING_IN_PROGRESS</c>. For
        /// more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-delete.html#securityhub-v2-extended-plan-deployment-delete-tenant">Deleting
        /// a tenant</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProviderTenant service method.</param>
        /// <returns>The response from the DeleteProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteProviderTenant">REST API Reference for DeleteProviderTenant Operation</seealso>
        public virtual DeleteProviderTenantResponse DeleteProviderTenant(DeleteProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProviderTenantResponseUnmarshaller.Instance;

            return Invoke<DeleteProviderTenantResponse>(request, options);
        }
#else
        internal virtual DeleteProviderTenantResponse DeleteProviderTenant(DeleteProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProviderTenantResponseUnmarshaller.Instance;

            return Invoke<DeleteProviderTenantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a provider tenant. Security Hub tells the provider to remove your sign-up.
        /// Delete all provider deployments of the tenant before you delete the tenant.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can't delete a tenant if its status is <c>PROVIDER_PROVISIONING_IN_PROGRESS</c>. For
        /// more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-delete.html#securityhub-v2-extended-plan-deployment-delete-tenant">Deleting
        /// a tenant</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteProviderTenant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DeleteProviderTenant">REST API Reference for DeleteProviderTenant Operation</seealso>
        public virtual Task<DeleteProviderTenantResponse> DeleteProviderTenantAsync(DeleteProviderTenantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteProviderTenantResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteProviderTenantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the custom action targets in Security Hub CSPM in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeActionTargets service method.</param>
        /// <returns>The response from the DescribeActionTargets service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeActionTargets">REST API Reference for DescribeActionTargets Operation</seealso>
        public virtual DescribeActionTargetsResponse DescribeActionTargets(DescribeActionTargetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeActionTargetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeActionTargetsResponseUnmarshaller.Instance;

            return Invoke<DescribeActionTargetsResponse>(request, options);
        }
#else
        internal virtual DescribeActionTargetsResponse DescribeActionTargets(DescribeActionTargetsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeActionTargetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeActionTargetsResponseUnmarshaller.Instance;

            return Invoke<DescribeActionTargetsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the custom action targets in Security Hub CSPM in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeActionTargets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeActionTargets service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeActionTargets">REST API Reference for DescribeActionTargets Operation</seealso>
        public virtual Task<DescribeActionTargetsResponse> DescribeActionTargetsAsync(DescribeActionTargetsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeActionTargetsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeActionTargetsResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeActionTargetsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns details about the Hub resource in your account, including the <c>HubArn</c>
        /// and the time when you enabled Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeHub service method.</param>
        /// <returns>The response from the DescribeHub service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeHub">REST API Reference for DescribeHub Operation</seealso>
        public virtual DescribeHubResponse DescribeHub(DescribeHubRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeHubResponseUnmarshaller.Instance;

            return Invoke<DescribeHubResponse>(request, options);
        }
#else
        internal virtual DescribeHubResponse DescribeHub(DescribeHubRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeHubResponseUnmarshaller.Instance;

            return Invoke<DescribeHubResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns details about the Hub resource in your account, including the <c>HubArn</c>
        /// and the time when you enabled Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeHub service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeHub service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeHub">REST API Reference for DescribeHub Operation</seealso>
        public virtual Task<DescribeHubResponse> DescribeHubAsync(DescribeHubRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeHubResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeHubResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns information about the way your organization is configured in Security Hub
        /// CSPM. Only the Security Hub CSPM administrator account can invoke this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeOrganizationConfiguration service method.</param>
        /// <returns>The response from the DescribeOrganizationConfiguration service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeOrganizationConfiguration">REST API Reference for DescribeOrganizationConfiguration Operation</seealso>
        public virtual DescribeOrganizationConfigurationResponse DescribeOrganizationConfiguration(DescribeOrganizationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeOrganizationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeOrganizationConfigurationResponseUnmarshaller.Instance;

            return Invoke<DescribeOrganizationConfigurationResponse>(request, options);
        }
#else
        internal virtual DescribeOrganizationConfigurationResponse DescribeOrganizationConfiguration(DescribeOrganizationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeOrganizationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeOrganizationConfigurationResponseUnmarshaller.Instance;

            return Invoke<DescribeOrganizationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns information about the way your organization is configured in Security Hub
        /// CSPM. Only the Security Hub CSPM administrator account can invoke this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeOrganizationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeOrganizationConfiguration service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeOrganizationConfiguration">REST API Reference for DescribeOrganizationConfiguration Operation</seealso>
        public virtual Task<DescribeOrganizationConfigurationResponse> DescribeOrganizationConfigurationAsync(DescribeOrganizationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeOrganizationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeOrganizationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeOrganizationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns information about product integrations in Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can optionally provide an integration ARN. If you provide an integration ARN,
        /// then the results only include that integration.
        /// </para>
        ///  
        /// <para>
        /// If you don't provide an integration ARN, then the results include all of the available
        /// product integrations. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeProducts service method.</param>
        /// <returns>The response from the DescribeProducts service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeProducts">REST API Reference for DescribeProducts Operation</seealso>
        public virtual DescribeProductsResponse DescribeProducts(DescribeProductsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeProductsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeProductsResponseUnmarshaller.Instance;

            return Invoke<DescribeProductsResponse>(request, options);
        }
#else
        internal virtual DescribeProductsResponse DescribeProducts(DescribeProductsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeProductsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeProductsResponseUnmarshaller.Instance;

            return Invoke<DescribeProductsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns information about product integrations in Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can optionally provide an integration ARN. If you provide an integration ARN,
        /// then the results only include that integration.
        /// </para>
        ///  
        /// <para>
        /// If you don't provide an integration ARN, then the results include all of the available
        /// product integrations. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeProducts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeProducts service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeProducts">REST API Reference for DescribeProducts Operation</seealso>
        public virtual Task<DescribeProductsResponse> DescribeProductsAsync(DescribeProductsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeProductsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeProductsResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeProductsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets information about the product integration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeProductsV2 service method.</param>
        /// <returns>The response from the DescribeProductsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeProductsV2">REST API Reference for DescribeProductsV2 Operation</seealso>
        public virtual DescribeProductsV2Response DescribeProductsV2(DescribeProductsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeProductsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeProductsV2ResponseUnmarshaller.Instance;

            return Invoke<DescribeProductsV2Response>(request, options);
        }
#else
        internal virtual DescribeProductsV2Response DescribeProductsV2(DescribeProductsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeProductsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeProductsV2ResponseUnmarshaller.Instance;

            return Invoke<DescribeProductsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Gets information about the product integration.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeProductsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeProductsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeProductsV2">REST API Reference for DescribeProductsV2 Operation</seealso>
        public virtual Task<DescribeProductsV2Response> DescribeProductsV2Async(DescribeProductsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeProductsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeProductsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeProductsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns details about the service resource in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeSecurityHubV2 service method.</param>
        /// <returns>The response from the DescribeSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeSecurityHubV2">REST API Reference for DescribeSecurityHubV2 Operation</seealso>
        public virtual DescribeSecurityHubV2Response DescribeSecurityHubV2(DescribeSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<DescribeSecurityHubV2Response>(request, options);
        }
#else
        internal virtual DescribeSecurityHubV2Response DescribeSecurityHubV2(DescribeSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<DescribeSecurityHubV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns details about the service resource in your account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeSecurityHubV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeSecurityHubV2">REST API Reference for DescribeSecurityHubV2 Operation</seealso>
        public virtual Task<DescribeSecurityHubV2Response> DescribeSecurityHubV2Async(DescribeSecurityHubV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeSecurityHubV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeSecurityHubV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the available standards in Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// For each standard, the results include the standard ARN, the name, and a description.
        /// 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeStandards service method.</param>
        /// <returns>The response from the DescribeStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeStandards">REST API Reference for DescribeStandards Operation</seealso>
        public virtual DescribeStandardsResponse DescribeStandards(DescribeStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeStandardsResponseUnmarshaller.Instance;

            return Invoke<DescribeStandardsResponse>(request, options);
        }
#else
        internal virtual DescribeStandardsResponse DescribeStandards(DescribeStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeStandardsResponseUnmarshaller.Instance;

            return Invoke<DescribeStandardsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the available standards in Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// For each standard, the results include the standard ARN, the name, and a description.
        /// 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeStandards service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeStandards">REST API Reference for DescribeStandards Operation</seealso>
        public virtual Task<DescribeStandardsResponse> DescribeStandardsAsync(DescribeStandardsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeStandardsResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeStandardsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of security standards controls.
        /// 
        ///  
        /// <para>
        /// For each control, the results include information about whether it is currently enabled,
        /// the severity, and a link to remediation information.
        /// </para>
        ///  
        /// <para>
        /// This operation returns an empty list for standard subscriptions where <c>StandardsControlsUpdatable</c>
        /// has value <c>NOT_READY_FOR_UPDATES</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeStandardsControls service method.</param>
        /// <returns>The response from the DescribeStandardsControls service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeStandardsControls">REST API Reference for DescribeStandardsControls Operation</seealso>
        public virtual DescribeStandardsControlsResponse DescribeStandardsControls(DescribeStandardsControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeStandardsControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeStandardsControlsResponseUnmarshaller.Instance;

            return Invoke<DescribeStandardsControlsResponse>(request, options);
        }
#else
        internal virtual DescribeStandardsControlsResponse DescribeStandardsControls(DescribeStandardsControlsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeStandardsControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeStandardsControlsResponseUnmarshaller.Instance;

            return Invoke<DescribeStandardsControlsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of security standards controls.
        /// 
        ///  
        /// <para>
        /// For each control, the results include information about whether it is currently enabled,
        /// the severity, and a link to remediation information.
        /// </para>
        ///  
        /// <para>
        /// This operation returns an empty list for standard subscriptions where <c>StandardsControlsUpdatable</c>
        /// has value <c>NOT_READY_FOR_UPDATES</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeStandardsControls service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeStandardsControls service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DescribeStandardsControls">REST API Reference for DescribeStandardsControls Operation</seealso>
        public virtual Task<DescribeStandardsControlsResponse> DescribeStandardsControlsAsync(DescribeStandardsControlsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeStandardsControlsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeStandardsControlsResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeStandardsControlsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables the integration of the specified product with Security Hub CSPM. After the
        /// integration is disabled, findings from that product are no longer sent to Security
        /// Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableImportFindingsForProduct service method.</param>
        /// <returns>The response from the DisableImportFindingsForProduct service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableImportFindingsForProduct">REST API Reference for DisableImportFindingsForProduct Operation</seealso>
        public virtual DisableImportFindingsForProductResponse DisableImportFindingsForProduct(DisableImportFindingsForProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableImportFindingsForProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableImportFindingsForProductResponseUnmarshaller.Instance;

            return Invoke<DisableImportFindingsForProductResponse>(request, options);
        }
#else
        internal virtual DisableImportFindingsForProductResponse DisableImportFindingsForProduct(DisableImportFindingsForProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableImportFindingsForProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableImportFindingsForProductResponseUnmarshaller.Instance;

            return Invoke<DisableImportFindingsForProductResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables the integration of the specified product with Security Hub CSPM. After the
        /// integration is disabled, findings from that product are no longer sent to Security
        /// Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableImportFindingsForProduct service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableImportFindingsForProduct service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableImportFindingsForProduct">REST API Reference for DisableImportFindingsForProduct Operation</seealso>
        public virtual Task<DisableImportFindingsForProductResponse> DisableImportFindingsForProductAsync(DisableImportFindingsForProductRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableImportFindingsForProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableImportFindingsForProductResponseUnmarshaller.Instance;

            return InvokeAsync<DisableImportFindingsForProductResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables a Security Hub CSPM administrator account. Can only be called by the organization
        /// management account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableOrganizationAdminAccount service method.</param>
        /// <returns>The response from the DisableOrganizationAdminAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableOrganizationAdminAccount">REST API Reference for DisableOrganizationAdminAccount Operation</seealso>
        public virtual DisableOrganizationAdminAccountResponse DisableOrganizationAdminAccount(DisableOrganizationAdminAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableOrganizationAdminAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableOrganizationAdminAccountResponseUnmarshaller.Instance;

            return Invoke<DisableOrganizationAdminAccountResponse>(request, options);
        }
#else
        internal virtual DisableOrganizationAdminAccountResponse DisableOrganizationAdminAccount(DisableOrganizationAdminAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableOrganizationAdminAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableOrganizationAdminAccountResponseUnmarshaller.Instance;

            return Invoke<DisableOrganizationAdminAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables a Security Hub CSPM administrator account. Can only be called by the organization
        /// management account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableOrganizationAdminAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableOrganizationAdminAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableOrganizationAdminAccount">REST API Reference for DisableOrganizationAdminAccount Operation</seealso>
        public virtual Task<DisableOrganizationAdminAccountResponse> DisableOrganizationAdminAccountAsync(DisableOrganizationAdminAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableOrganizationAdminAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableOrganizationAdminAccountResponseUnmarshaller.Instance;

            return InvokeAsync<DisableOrganizationAdminAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables Security Hub CSPM in your account only in the current Amazon Web Services
        /// Region. To disable Security Hub CSPM in all Regions, you must submit one request per
        /// Region where you have enabled Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can't disable Security Hub CSPM in an account that is currently the Security Hub
        /// CSPM administrator.
        /// </para>
        ///  
        /// <para>
        /// When you disable Security Hub CSPM, your existing findings and insights and any Security
        /// Hub CSPM configuration settings are deleted after 90 days and cannot be recovered.
        /// Any standards that were enabled are disabled, and your administrator and member account
        /// associations are removed.
        /// </para>
        ///  
        /// <para>
        /// If you want to save your existing findings, you must export them before you disable
        /// Security Hub CSPM.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableSecurityHub service method.</param>
        /// <returns>The response from the DisableSecurityHub service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableSecurityHub">REST API Reference for DisableSecurityHub Operation</seealso>
        public virtual DisableSecurityHubResponse DisableSecurityHub(DisableSecurityHubRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubResponseUnmarshaller.Instance;

            return Invoke<DisableSecurityHubResponse>(request, options);
        }
#else
        internal virtual DisableSecurityHubResponse DisableSecurityHub(DisableSecurityHubRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubResponseUnmarshaller.Instance;

            return Invoke<DisableSecurityHubResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables Security Hub CSPM in your account only in the current Amazon Web Services
        /// Region. To disable Security Hub CSPM in all Regions, you must submit one request per
        /// Region where you have enabled Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// You can't disable Security Hub CSPM in an account that is currently the Security Hub
        /// CSPM administrator.
        /// </para>
        ///  
        /// <para>
        /// When you disable Security Hub CSPM, your existing findings and insights and any Security
        /// Hub CSPM configuration settings are deleted after 90 days and cannot be recovered.
        /// Any standards that were enabled are disabled, and your administrator and member account
        /// associations are removed.
        /// </para>
        ///  
        /// <para>
        /// If you want to save your existing findings, you must export them before you disable
        /// Security Hub CSPM.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableSecurityHub service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableSecurityHub service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableSecurityHub">REST API Reference for DisableSecurityHub Operation</seealso>
        public virtual Task<DisableSecurityHubResponse> DisableSecurityHubAsync(DisableSecurityHubRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubResponseUnmarshaller.Instance;

            return InvokeAsync<DisableSecurityHubResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables an opt-in feature for the calling account in the current Amazon Web Services
        /// Region. The operation is idempotent. If the feature is already disabled, no changes
        /// are made. You cannot disable a feature that is managed by an organization policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableSecurityHubFeatureV2 service method.</param>
        /// <returns>The response from the DisableSecurityHubFeatureV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableSecurityHubFeatureV2">REST API Reference for DisableSecurityHubFeatureV2 Operation</seealso>
        public virtual DisableSecurityHubFeatureV2Response DisableSecurityHubFeatureV2(DisableSecurityHubFeatureV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubFeatureV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubFeatureV2ResponseUnmarshaller.Instance;

            return Invoke<DisableSecurityHubFeatureV2Response>(request, options);
        }
#else
        internal virtual DisableSecurityHubFeatureV2Response DisableSecurityHubFeatureV2(DisableSecurityHubFeatureV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubFeatureV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubFeatureV2ResponseUnmarshaller.Instance;

            return Invoke<DisableSecurityHubFeatureV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Disables an opt-in feature for the calling account in the current Amazon Web Services
        /// Region. The operation is idempotent. If the feature is already disabled, no changes
        /// are made. You cannot disable a feature that is managed by an organization policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableSecurityHubFeatureV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableSecurityHubFeatureV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableSecurityHubFeatureV2">REST API Reference for DisableSecurityHubFeatureV2 Operation</seealso>
        public virtual Task<DisableSecurityHubFeatureV2Response> DisableSecurityHubFeatureV2Async(DisableSecurityHubFeatureV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubFeatureV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubFeatureV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DisableSecurityHubFeatureV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disable the service for the current Amazon Web Services Region or specified Amazon
        /// Web Services Region. Disabling the service also disables all opt-in features that
        /// are currently enabled in that Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableSecurityHubV2 service method.</param>
        /// <returns>The response from the DisableSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableSecurityHubV2">REST API Reference for DisableSecurityHubV2 Operation</seealso>
        public virtual DisableSecurityHubV2Response DisableSecurityHubV2(DisableSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<DisableSecurityHubV2Response>(request, options);
        }
#else
        internal virtual DisableSecurityHubV2Response DisableSecurityHubV2(DisableSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<DisableSecurityHubV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Disable the service for the current Amazon Web Services Region or specified Amazon
        /// Web Services Region. Disabling the service also disables all opt-in features that
        /// are currently enabled in that Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableSecurityHubV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisableSecurityHubV2">REST API Reference for DisableSecurityHubV2 Operation</seealso>
        public virtual Task<DisableSecurityHubV2Response> DisableSecurityHubV2Async(DisableSecurityHubV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableSecurityHubV2ResponseUnmarshaller.Instance;

            return InvokeAsync<DisableSecurityHubV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates the current Security Hub CSPM member account from the associated administrator
        /// account.
        /// 
        ///  
        /// <para>
        /// This operation is only used by accounts that are not part of an organization. For
        /// organization accounts, only the administrator account can disassociate a member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateFromAdministratorAccount service method.</param>
        /// <returns>The response from the DisassociateFromAdministratorAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisassociateFromAdministratorAccount">REST API Reference for DisassociateFromAdministratorAccount Operation</seealso>
        public virtual DisassociateFromAdministratorAccountResponse DisassociateFromAdministratorAccount(DisassociateFromAdministratorAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateFromAdministratorAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateFromAdministratorAccountResponseUnmarshaller.Instance;

            return Invoke<DisassociateFromAdministratorAccountResponse>(request, options);
        }
#else
        internal virtual DisassociateFromAdministratorAccountResponse DisassociateFromAdministratorAccount(DisassociateFromAdministratorAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateFromAdministratorAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateFromAdministratorAccountResponseUnmarshaller.Instance;

            return Invoke<DisassociateFromAdministratorAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disassociates the current Security Hub CSPM member account from the associated administrator
        /// account.
        /// 
        ///  
        /// <para>
        /// This operation is only used by accounts that are not part of an organization. For
        /// organization accounts, only the administrator account can disassociate a member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateFromAdministratorAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateFromAdministratorAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisassociateFromAdministratorAccount">REST API Reference for DisassociateFromAdministratorAccount Operation</seealso>
        public virtual Task<DisassociateFromAdministratorAccountResponse> DisassociateFromAdministratorAccountAsync(DisassociateFromAdministratorAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateFromAdministratorAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateFromAdministratorAccountResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateFromAdministratorAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This method is deprecated. Instead, use <c>DisassociateFromAdministratorAccount</c>.
        /// 
        ///  
        /// <para>
        /// The Security Hub CSPM console continues to use <c>DisassociateFromMasterAccount</c>.
        /// It will eventually change to use <c>DisassociateFromAdministratorAccount</c>. Any
        /// IAM policies that specifically control access to this function must continue to use
        /// <c>DisassociateFromMasterAccount</c>. You should also add <c>DisassociateFromAdministratorAccount</c>
        /// to your policies to ensure that the correct permissions are in place after the console
        /// begins to use <c>DisassociateFromAdministratorAccount</c>.
        /// </para>
        ///  
        /// <para>
        /// Disassociates the current Security Hub CSPM member account from the associated administrator
        /// account.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used by accounts that are not part of an organization. For
        /// organization accounts, only the administrator account can disassociate a member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateFromMasterAccount service method.</param>
        /// <returns>The response from the DisassociateFromMasterAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisassociateFromMasterAccount">REST API Reference for DisassociateFromMasterAccount Operation</seealso>
        [Obsolete("This API has been deprecated, use DisassociateFromAdministratorAccount API instead.")]
        public virtual DisassociateFromMasterAccountResponse DisassociateFromMasterAccount(DisassociateFromMasterAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateFromMasterAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateFromMasterAccountResponseUnmarshaller.Instance;

            return Invoke<DisassociateFromMasterAccountResponse>(request, options);
        }
#else
        [Obsolete("This API has been deprecated, use DisassociateFromAdministratorAccount API instead.")]
        internal virtual DisassociateFromMasterAccountResponse DisassociateFromMasterAccount(DisassociateFromMasterAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateFromMasterAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateFromMasterAccountResponseUnmarshaller.Instance;

            return Invoke<DisassociateFromMasterAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// This method is deprecated. Instead, use <c>DisassociateFromAdministratorAccount</c>.
        /// 
        ///  
        /// <para>
        /// The Security Hub CSPM console continues to use <c>DisassociateFromMasterAccount</c>.
        /// It will eventually change to use <c>DisassociateFromAdministratorAccount</c>. Any
        /// IAM policies that specifically control access to this function must continue to use
        /// <c>DisassociateFromMasterAccount</c>. You should also add <c>DisassociateFromAdministratorAccount</c>
        /// to your policies to ensure that the correct permissions are in place after the console
        /// begins to use <c>DisassociateFromAdministratorAccount</c>.
        /// </para>
        ///  
        /// <para>
        /// Disassociates the current Security Hub CSPM member account from the associated administrator
        /// account.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used by accounts that are not part of an organization. For
        /// organization accounts, only the administrator account can disassociate a member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateFromMasterAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateFromMasterAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisassociateFromMasterAccount">REST API Reference for DisassociateFromMasterAccount Operation</seealso>
        [Obsolete("This API has been deprecated, use DisassociateFromAdministratorAccount API instead.")]
        public virtual Task<DisassociateFromMasterAccountResponse> DisassociateFromMasterAccountAsync(DisassociateFromMasterAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateFromMasterAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateFromMasterAccountResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateFromMasterAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates the specified member accounts from the associated administrator account.
        /// 
        ///  
        /// <para>
        /// Can be used to disassociate both accounts that are managed using Organizations and
        /// accounts that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateMembers service method.</param>
        /// <returns>The response from the DisassociateMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisassociateMembers">REST API Reference for DisassociateMembers Operation</seealso>
        public virtual DisassociateMembersResponse DisassociateMembers(DisassociateMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateMembersResponseUnmarshaller.Instance;

            return Invoke<DisassociateMembersResponse>(request, options);
        }
#else
        internal virtual DisassociateMembersResponse DisassociateMembers(DisassociateMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateMembersResponseUnmarshaller.Instance;

            return Invoke<DisassociateMembersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disassociates the specified member accounts from the associated administrator account.
        /// 
        ///  
        /// <para>
        /// Can be used to disassociate both accounts that are managed using Organizations and
        /// accounts that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateMembers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/DisassociateMembers">REST API Reference for DisassociateMembers Operation</seealso>
        public virtual Task<DisassociateMembersResponse> DisassociateMembersAsync(DisassociateMembersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateMembersResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateMembersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables the integration of a partner product with Security Hub CSPM. Integrated products
        /// send findings to Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// When you enable a product integration, a permissions policy that grants permission
        /// for the product to send findings to Security Hub CSPM is applied.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableImportFindingsForProduct service method.</param>
        /// <returns>The response from the EnableImportFindingsForProduct service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableImportFindingsForProduct">REST API Reference for EnableImportFindingsForProduct Operation</seealso>
        public virtual EnableImportFindingsForProductResponse EnableImportFindingsForProduct(EnableImportFindingsForProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableImportFindingsForProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableImportFindingsForProductResponseUnmarshaller.Instance;

            return Invoke<EnableImportFindingsForProductResponse>(request, options);
        }
#else
        internal virtual EnableImportFindingsForProductResponse EnableImportFindingsForProduct(EnableImportFindingsForProductRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableImportFindingsForProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableImportFindingsForProductResponseUnmarshaller.Instance;

            return Invoke<EnableImportFindingsForProductResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables the integration of a partner product with Security Hub CSPM. Integrated products
        /// send findings to Security Hub CSPM.
        /// 
        ///  
        /// <para>
        /// When you enable a product integration, a permissions policy that grants permission
        /// for the product to send findings to Security Hub CSPM is applied.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableImportFindingsForProduct service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableImportFindingsForProduct service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableImportFindingsForProduct">REST API Reference for EnableImportFindingsForProduct Operation</seealso>
        public virtual Task<EnableImportFindingsForProductResponse> EnableImportFindingsForProductAsync(EnableImportFindingsForProductRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableImportFindingsForProductRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableImportFindingsForProductResponseUnmarshaller.Instance;

            return InvokeAsync<EnableImportFindingsForProductResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Designates the Security Hub CSPM administrator account for an organization. Can only
        /// be called by the organization management account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableOrganizationAdminAccount service method.</param>
        /// <returns>The response from the EnableOrganizationAdminAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableOrganizationAdminAccount">REST API Reference for EnableOrganizationAdminAccount Operation</seealso>
        public virtual EnableOrganizationAdminAccountResponse EnableOrganizationAdminAccount(EnableOrganizationAdminAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableOrganizationAdminAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableOrganizationAdminAccountResponseUnmarshaller.Instance;

            return Invoke<EnableOrganizationAdminAccountResponse>(request, options);
        }
#else
        internal virtual EnableOrganizationAdminAccountResponse EnableOrganizationAdminAccount(EnableOrganizationAdminAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableOrganizationAdminAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableOrganizationAdminAccountResponseUnmarshaller.Instance;

            return Invoke<EnableOrganizationAdminAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Designates the Security Hub CSPM administrator account for an organization. Can only
        /// be called by the organization management account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableOrganizationAdminAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableOrganizationAdminAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableOrganizationAdminAccount">REST API Reference for EnableOrganizationAdminAccount Operation</seealso>
        public virtual Task<EnableOrganizationAdminAccountResponse> EnableOrganizationAdminAccountAsync(EnableOrganizationAdminAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableOrganizationAdminAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableOrganizationAdminAccountResponseUnmarshaller.Instance;

            return InvokeAsync<EnableOrganizationAdminAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables Security Hub CSPM for your account in the current Region or the Region you
        /// specify in the request.
        /// 
        ///  
        /// <para>
        /// When you enable Security Hub CSPM, you grant to Security Hub CSPM the permissions
        /// necessary to gather findings from other services that are integrated with Security
        /// Hub CSPM.
        /// </para>
        ///  
        /// <para>
        /// When you use the <c>EnableSecurityHub</c> operation to enable Security Hub CSPM, you
        /// also automatically enable the following standards:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Center for Internet Security (CIS) Amazon Web Services Foundations Benchmark v1.2.0
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Amazon Web Services Foundational Security Best Practices
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Other standards are not automatically enabled. 
        /// </para>
        ///  
        /// <para>
        /// To opt out of automatically enabled standards, set <c>EnableDefaultStandards</c> to
        /// <c>false</c>.
        /// </para>
        ///  
        /// <para>
        /// After you enable Security Hub CSPM, to enable a standard, use the <c>BatchEnableStandards</c>
        /// operation. To disable a standard, use the <c>BatchDisableStandards</c> operation.
        /// </para>
        ///  
        /// <para>
        /// To learn more, see the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-settingup.html">setup
        /// information</a> in the <i>Security Hub CSPM User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableSecurityHub service method.</param>
        /// <returns>The response from the EnableSecurityHub service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableSecurityHub">REST API Reference for EnableSecurityHub Operation</seealso>
        public virtual EnableSecurityHubResponse EnableSecurityHub(EnableSecurityHubRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubResponseUnmarshaller.Instance;

            return Invoke<EnableSecurityHubResponse>(request, options);
        }
#else
        internal virtual EnableSecurityHubResponse EnableSecurityHub(EnableSecurityHubRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubResponseUnmarshaller.Instance;

            return Invoke<EnableSecurityHubResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables Security Hub CSPM for your account in the current Region or the Region you
        /// specify in the request.
        /// 
        ///  
        /// <para>
        /// When you enable Security Hub CSPM, you grant to Security Hub CSPM the permissions
        /// necessary to gather findings from other services that are integrated with Security
        /// Hub CSPM.
        /// </para>
        ///  
        /// <para>
        /// When you use the <c>EnableSecurityHub</c> operation to enable Security Hub CSPM, you
        /// also automatically enable the following standards:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Center for Internet Security (CIS) Amazon Web Services Foundations Benchmark v1.2.0
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Amazon Web Services Foundational Security Best Practices
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Other standards are not automatically enabled. 
        /// </para>
        ///  
        /// <para>
        /// To opt out of automatically enabled standards, set <c>EnableDefaultStandards</c> to
        /// <c>false</c>.
        /// </para>
        ///  
        /// <para>
        /// After you enable Security Hub CSPM, to enable a standard, use the <c>BatchEnableStandards</c>
        /// operation. To disable a standard, use the <c>BatchDisableStandards</c> operation.
        /// </para>
        ///  
        /// <para>
        /// To learn more, see the <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-settingup.html">setup
        /// information</a> in the <i>Security Hub CSPM User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableSecurityHub service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableSecurityHub service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableSecurityHub">REST API Reference for EnableSecurityHub Operation</seealso>
        public virtual Task<EnableSecurityHubResponse> EnableSecurityHubAsync(EnableSecurityHubRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubResponseUnmarshaller.Instance;

            return InvokeAsync<EnableSecurityHubResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables an opt-in feature for the calling account in the current Amazon Web Services
        /// Region. The service must be enabled before you can enable a feature. The operation
        /// is idempotent. If the feature is already enabled, no changes are made. You cannot
        /// enable a feature that is managed by an organization policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableSecurityHubFeatureV2 service method.</param>
        /// <returns>The response from the EnableSecurityHubFeatureV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableSecurityHubFeatureV2">REST API Reference for EnableSecurityHubFeatureV2 Operation</seealso>
        public virtual EnableSecurityHubFeatureV2Response EnableSecurityHubFeatureV2(EnableSecurityHubFeatureV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubFeatureV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubFeatureV2ResponseUnmarshaller.Instance;

            return Invoke<EnableSecurityHubFeatureV2Response>(request, options);
        }
#else
        internal virtual EnableSecurityHubFeatureV2Response EnableSecurityHubFeatureV2(EnableSecurityHubFeatureV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubFeatureV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubFeatureV2ResponseUnmarshaller.Instance;

            return Invoke<EnableSecurityHubFeatureV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Enables an opt-in feature for the calling account in the current Amazon Web Services
        /// Region. The service must be enabled before you can enable a feature. The operation
        /// is idempotent. If the feature is already enabled, no changes are made. You cannot
        /// enable a feature that is managed by an organization policy.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableSecurityHubFeatureV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableSecurityHubFeatureV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableSecurityHubFeatureV2">REST API Reference for EnableSecurityHubFeatureV2 Operation</seealso>
        public virtual Task<EnableSecurityHubFeatureV2Response> EnableSecurityHubFeatureV2Async(EnableSecurityHubFeatureV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubFeatureV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubFeatureV2ResponseUnmarshaller.Instance;

            return InvokeAsync<EnableSecurityHubFeatureV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables the service in account for the current Amazon Web Services Region or specified
        /// Amazon Web Services Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableSecurityHubV2 service method.</param>
        /// <returns>The response from the EnableSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableSecurityHubV2">REST API Reference for EnableSecurityHubV2 Operation</seealso>
        public virtual EnableSecurityHubV2Response EnableSecurityHubV2(EnableSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<EnableSecurityHubV2Response>(request, options);
        }
#else
        internal virtual EnableSecurityHubV2Response EnableSecurityHubV2(EnableSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<EnableSecurityHubV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Enables the service in account for the current Amazon Web Services Region or specified
        /// Amazon Web Services Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableSecurityHubV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/EnableSecurityHubV2">REST API Reference for EnableSecurityHubV2 Operation</seealso>
        public virtual Task<EnableSecurityHubV2Response> EnableSecurityHubV2Async(EnableSecurityHubV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableSecurityHubV2ResponseUnmarshaller.Instance;

            return InvokeAsync<EnableSecurityHubV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Begins the recommended policy generation to remediate a Security Hub finding. <c>GenerateRecommendedPolicyV2</c>
        /// only supports findings for unused permissions.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, or for the account
        /// that owns the finding, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GenerateRecommendedPolicyV2 service method.</param>
        /// <returns>The response from the GenerateRecommendedPolicyV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GenerateRecommendedPolicyV2">REST API Reference for GenerateRecommendedPolicyV2 Operation</seealso>
        public virtual GenerateRecommendedPolicyV2Response GenerateRecommendedPolicyV2(GenerateRecommendedPolicyV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GenerateRecommendedPolicyV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GenerateRecommendedPolicyV2ResponseUnmarshaller.Instance;

            return Invoke<GenerateRecommendedPolicyV2Response>(request, options);
        }
#else
        internal virtual GenerateRecommendedPolicyV2Response GenerateRecommendedPolicyV2(GenerateRecommendedPolicyV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GenerateRecommendedPolicyV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GenerateRecommendedPolicyV2ResponseUnmarshaller.Instance;

            return Invoke<GenerateRecommendedPolicyV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Begins the recommended policy generation to remediate a Security Hub finding. <c>GenerateRecommendedPolicyV2</c>
        /// only supports findings for unused permissions.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, or for the account
        /// that owns the finding, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GenerateRecommendedPolicyV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GenerateRecommendedPolicyV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GenerateRecommendedPolicyV2">REST API Reference for GenerateRecommendedPolicyV2 Operation</seealso>
        public virtual Task<GenerateRecommendedPolicyV2Response> GenerateRecommendedPolicyV2Async(GenerateRecommendedPolicyV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GenerateRecommendedPolicyV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GenerateRecommendedPolicyV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GenerateRecommendedPolicyV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Provides the details for the Security Hub CSPM administrator account for the current
        /// member account.
        /// 
        ///  
        /// <para>
        /// Can be used by both member accounts that are managed using Organizations and accounts
        /// that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAdministratorAccount service method.</param>
        /// <returns>The response from the GetAdministratorAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetAdministratorAccount">REST API Reference for GetAdministratorAccount Operation</seealso>
        public virtual GetAdministratorAccountResponse GetAdministratorAccount(GetAdministratorAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAdministratorAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAdministratorAccountResponseUnmarshaller.Instance;

            return Invoke<GetAdministratorAccountResponse>(request, options);
        }
#else
        internal virtual GetAdministratorAccountResponse GetAdministratorAccount(GetAdministratorAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAdministratorAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAdministratorAccountResponseUnmarshaller.Instance;

            return Invoke<GetAdministratorAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Provides the details for the Security Hub CSPM administrator account for the current
        /// member account.
        /// 
        ///  
        /// <para>
        /// Can be used by both member accounts that are managed using Organizations and accounts
        /// that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAdministratorAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAdministratorAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetAdministratorAccount">REST API Reference for GetAdministratorAccount Operation</seealso>
        public virtual Task<GetAdministratorAccountResponse> GetAdministratorAccountAsync(GetAdministratorAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAdministratorAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAdministratorAccountResponseUnmarshaller.Instance;

            return InvokeAsync<GetAdministratorAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the configuration of the specified Aggregator V2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAggregatorV2 service method.</param>
        /// <returns>The response from the GetAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetAggregatorV2">REST API Reference for GetAggregatorV2 Operation</seealso>
        public virtual GetAggregatorV2Response GetAggregatorV2(GetAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<GetAggregatorV2Response>(request, options);
        }
#else
        internal virtual GetAggregatorV2Response GetAggregatorV2(GetAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<GetAggregatorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns the configuration of the specified Aggregator V2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAggregatorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetAggregatorV2">REST API Reference for GetAggregatorV2 Operation</seealso>
        public virtual Task<GetAggregatorV2Response> GetAggregatorV2Async(GetAggregatorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAggregatorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetAggregatorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an automation rule for the V2 service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAutomationRuleV2 service method.</param>
        /// <returns>The response from the GetAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetAutomationRuleV2">REST API Reference for GetAutomationRuleV2 Operation</seealso>
        public virtual GetAutomationRuleV2Response GetAutomationRuleV2(GetAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<GetAutomationRuleV2Response>(request, options);
        }
#else
        internal virtual GetAutomationRuleV2Response GetAutomationRuleV2(GetAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<GetAutomationRuleV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns an automation rule for the V2 service.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAutomationRuleV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetAutomationRuleV2">REST API Reference for GetAutomationRuleV2 Operation</seealso>
        public virtual Task<GetAutomationRuleV2Response> GetAutomationRuleV2Async(GetAutomationRuleV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAutomationRuleV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetAutomationRuleV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Provides information about a configuration policy. Only the Security Hub CSPM delegated
        /// administrator can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConfigurationPolicy service method.</param>
        /// <returns>The response from the GetConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConfigurationPolicy">REST API Reference for GetConfigurationPolicy Operation</seealso>
        public virtual GetConfigurationPolicyResponse GetConfigurationPolicy(GetConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<GetConfigurationPolicyResponse>(request, options);
        }
#else
        internal virtual GetConfigurationPolicyResponse GetConfigurationPolicy(GetConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<GetConfigurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Provides information about a configuration policy. Only the Security Hub CSPM delegated
        /// administrator can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConfigurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConfigurationPolicy">REST API Reference for GetConfigurationPolicy Operation</seealso>
        public virtual Task<GetConfigurationPolicyResponse> GetConfigurationPolicyAsync(GetConfigurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetConfigurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the association between a configuration and a target account, organizational
        /// unit, or the root. The configuration can be a configuration policy or self-managed
        /// behavior. Only the Security Hub CSPM delegated administrator can invoke this operation
        /// from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConfigurationPolicyAssociation service method.</param>
        /// <returns>The response from the GetConfigurationPolicyAssociation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConfigurationPolicyAssociation">REST API Reference for GetConfigurationPolicyAssociation Operation</seealso>
        public virtual GetConfigurationPolicyAssociationResponse GetConfigurationPolicyAssociation(GetConfigurationPolicyAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationPolicyAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationPolicyAssociationResponseUnmarshaller.Instance;

            return Invoke<GetConfigurationPolicyAssociationResponse>(request, options);
        }
#else
        internal virtual GetConfigurationPolicyAssociationResponse GetConfigurationPolicyAssociation(GetConfigurationPolicyAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationPolicyAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationPolicyAssociationResponseUnmarshaller.Instance;

            return Invoke<GetConfigurationPolicyAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the association between a configuration and a target account, organizational
        /// unit, or the root. The configuration can be a configuration policy or self-managed
        /// behavior. Only the Security Hub CSPM delegated administrator can invoke this operation
        /// from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConfigurationPolicyAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConfigurationPolicyAssociation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConfigurationPolicyAssociation">REST API Reference for GetConfigurationPolicyAssociation Operation</seealso>
        public virtual Task<GetConfigurationPolicyAssociationResponse> GetConfigurationPolicyAssociationAsync(GetConfigurationPolicyAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConfigurationPolicyAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConfigurationPolicyAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<GetConfigurationPolicyAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves details for a CSPM connector based on the connector ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnector service method.</param>
        /// <returns>The response from the GetConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConnector">REST API Reference for GetConnector Operation</seealso>
        public virtual GetConnectorResponse GetConnector(GetConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectorResponseUnmarshaller.Instance;

            return Invoke<GetConnectorResponse>(request, options);
        }
#else
        internal virtual GetConnectorResponse GetConnector(GetConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectorResponseUnmarshaller.Instance;

            return Invoke<GetConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves details for a CSPM connector based on the connector ID.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConnector">REST API Reference for GetConnector Operation</seealso>
        public virtual Task<GetConnectorResponse> GetConnectorAsync(GetConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<GetConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to retrieve details for a connectorV2 based on connector id.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnectorV2 service method.</param>
        /// <returns>The response from the GetConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConnectorV2">REST API Reference for GetConnectorV2 Operation</seealso>
        public virtual GetConnectorV2Response GetConnectorV2(GetConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<GetConnectorV2Response>(request, options);
        }
#else
        internal virtual GetConnectorV2Response GetConnectorV2(GetConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<GetConnectorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to retrieve details for a connectorV2 based on connector id.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetConnectorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetConnectorV2">REST API Reference for GetConnectorV2 Operation</seealso>
        public virtual Task<GetConnectorV2Response> GetConnectorV2Async(GetConnectorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetConnectorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetConnectorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the standards that are currently enabled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnabledStandards service method.</param>
        /// <returns>The response from the GetEnabledStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetEnabledStandards">REST API Reference for GetEnabledStandards Operation</seealso>
        public virtual GetEnabledStandardsResponse GetEnabledStandards(GetEnabledStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnabledStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnabledStandardsResponseUnmarshaller.Instance;

            return Invoke<GetEnabledStandardsResponse>(request, options);
        }
#else
        internal virtual GetEnabledStandardsResponse GetEnabledStandards(GetEnabledStandardsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnabledStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnabledStandardsResponseUnmarshaller.Instance;

            return Invoke<GetEnabledStandardsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the standards that are currently enabled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetEnabledStandards service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetEnabledStandards service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetEnabledStandards">REST API Reference for GetEnabledStandards Operation</seealso>
        public virtual Task<GetEnabledStandardsResponse> GetEnabledStandardsAsync(GetEnabledStandardsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetEnabledStandardsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetEnabledStandardsResponseUnmarshaller.Instance;

            return InvokeAsync<GetEnabledStandardsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a single findings export job, including its current <c>Status</c>,
        /// the <c>Destination</c> it writes to, the <c>OutputConfiguration</c> it was started
        /// with, and its <c>StartedAt</c> and <c>EndedAt</c> timestamps. Use this operation to
        /// poll an export job that you started with <c>StartExportJobV2</c> until it reaches
        /// a terminal state (<c>SUCCEEDED</c>, <c>FAILED</c>, or <c>CANCELLED</c>).
        /// 
        ///  
        /// <para>
        /// If the job failed, the response includes a <c>FailureCode</c> and <c>FailureMessage</c>
        /// that describe the reason. Input values such as <c>Scopes</c> and <c>Filters</c> are
        /// echoed back as they were submitted, with relative date ranges returned unresolved.
        /// If no export job matches the <c>ExportJobId</c> that you provide, this operation returns
        /// a <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExportJobV2 service method.</param>
        /// <returns>The response from the GetExportJobV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetExportJobV2">REST API Reference for GetExportJobV2 Operation</seealso>
        public virtual GetExportJobV2Response GetExportJobV2(GetExportJobV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetExportJobV2ResponseUnmarshaller.Instance;

            return Invoke<GetExportJobV2Response>(request, options);
        }
#else
        internal virtual GetExportJobV2Response GetExportJobV2(GetExportJobV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetExportJobV2ResponseUnmarshaller.Instance;

            return Invoke<GetExportJobV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of a single findings export job, including its current <c>Status</c>,
        /// the <c>Destination</c> it writes to, the <c>OutputConfiguration</c> it was started
        /// with, and its <c>StartedAt</c> and <c>EndedAt</c> timestamps. Use this operation to
        /// poll an export job that you started with <c>StartExportJobV2</c> until it reaches
        /// a terminal state (<c>SUCCEEDED</c>, <c>FAILED</c>, or <c>CANCELLED</c>).
        /// 
        ///  
        /// <para>
        /// If the job failed, the response includes a <c>FailureCode</c> and <c>FailureMessage</c>
        /// that describe the reason. Input values such as <c>Scopes</c> and <c>Filters</c> are
        /// echoed back as they were submitted, with relative date ranges returned unresolved.
        /// If no export job matches the <c>ExportJobId</c> that you provide, this operation returns
        /// a <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetExportJobV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetExportJobV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetExportJobV2">REST API Reference for GetExportJobV2 Operation</seealso>
        public virtual Task<GetExportJobV2Response> GetExportJobV2Async(GetExportJobV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetExportJobV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetExportJobV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Returns the current configuration in the calling account for cross-Region aggregation.
        /// A finding aggregator is a resource that establishes the home Region and any linked
        /// Regions.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingAggregator service method.</param>
        /// <returns>The response from the GetFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingAggregator">REST API Reference for GetFindingAggregator Operation</seealso>
        public virtual GetFindingAggregatorResponse GetFindingAggregator(GetFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<GetFindingAggregatorResponse>(request, options);
        }
#else
        internal virtual GetFindingAggregatorResponse GetFindingAggregator(GetFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<GetFindingAggregatorResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Returns the current configuration in the calling account for cross-Region aggregation.
        /// A finding aggregator is a resource that establishes the home Region and any linked
        /// Regions.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingAggregator service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingAggregator">REST API Reference for GetFindingAggregator Operation</seealso>
        public virtual Task<GetFindingAggregatorResponse> GetFindingAggregatorAsync(GetFindingAggregatorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingAggregatorResponseUnmarshaller.Instance;

            return InvokeAsync<GetFindingAggregatorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the history of a Security Hub CSPM finding. The history includes changes
        /// made to any fields in the Amazon Web Services Security Finding Format (ASFF) except
        /// top-level timestamp fields, such as the <c>CreatedAt</c> and <c>UpdatedAt</c> fields.
        /// 
        /// 
        ///  
        /// <para>
        /// This operation might return fewer results than the maximum number of results (<c>MaxResults</c>)
        /// specified in a request, even when more results are available. If this occurs, the
        /// response includes a <c>NextToken</c> value, which you should use to retrieve the next
        /// set of results in the response. The presence of a <c>NextToken</c> value in a response
        /// doesn't necessarily indicate that the results are incomplete. However, you should
        /// continue to specify a <c>NextToken</c> value until you receive a response that doesn't
        /// include this value.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingHistory service method.</param>
        /// <returns>The response from the GetFindingHistory service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingHistory">REST API Reference for GetFindingHistory Operation</seealso>
        public virtual GetFindingHistoryResponse GetFindingHistory(GetFindingHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingHistoryResponseUnmarshaller.Instance;

            return Invoke<GetFindingHistoryResponse>(request, options);
        }
#else
        internal virtual GetFindingHistoryResponse GetFindingHistory(GetFindingHistoryRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingHistoryResponseUnmarshaller.Instance;

            return Invoke<GetFindingHistoryResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the history of a Security Hub CSPM finding. The history includes changes
        /// made to any fields in the Amazon Web Services Security Finding Format (ASFF) except
        /// top-level timestamp fields, such as the <c>CreatedAt</c> and <c>UpdatedAt</c> fields.
        /// 
        /// 
        ///  
        /// <para>
        /// This operation might return fewer results than the maximum number of results (<c>MaxResults</c>)
        /// specified in a request, even when more results are available. If this occurs, the
        /// response includes a <c>NextToken</c> value, which you should use to retrieve the next
        /// set of results in the response. The presence of a <c>NextToken</c> value in a response
        /// doesn't necessarily indicate that the results are incomplete. However, you should
        /// continue to specify a <c>NextToken</c> value until you receive a response that doesn't
        /// include this value.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingHistory service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFindingHistory service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingHistory">REST API Reference for GetFindingHistory Operation</seealso>
        public virtual Task<GetFindingHistoryResponse> GetFindingHistoryAsync(GetFindingHistoryRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingHistoryRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingHistoryResponseUnmarshaller.Instance;

            return InvokeAsync<GetFindingHistoryResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns aggregated statistical data about findings.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you aggregate
        /// findings from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>GetFindingStatisticsV2</c> uses <c>securityhub:GetAdhocInsightResults</c> in the
        /// <c>Action</c> element of an IAM policy statement. You must have permission to perform
        /// the <c>securityhub:GetAdhocInsightResults</c> action.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingStatisticsV2 service method.</param>
        /// <returns>The response from the GetFindingStatisticsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingStatisticsV2">REST API Reference for GetFindingStatisticsV2 Operation</seealso>
        public virtual GetFindingStatisticsV2Response GetFindingStatisticsV2(GetFindingStatisticsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingStatisticsV2ResponseUnmarshaller.Instance;

            return Invoke<GetFindingStatisticsV2Response>(request, options);
        }
#else
        internal virtual GetFindingStatisticsV2Response GetFindingStatisticsV2(GetFindingStatisticsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingStatisticsV2ResponseUnmarshaller.Instance;

            return Invoke<GetFindingStatisticsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns aggregated statistical data about findings.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you aggregate
        /// findings from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        ///  <c>GetFindingStatisticsV2</c> uses <c>securityhub:GetAdhocInsightResults</c> in the
        /// <c>Action</c> element of an IAM policy statement. You must have permission to perform
        /// the <c>securityhub:GetAdhocInsightResults</c> action.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingStatisticsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFindingStatisticsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingStatisticsV2">REST API Reference for GetFindingStatisticsV2 Operation</seealso>
        public virtual Task<GetFindingStatisticsV2Response> GetFindingStatisticsV2Async(GetFindingStatisticsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingStatisticsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetFindingStatisticsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of findings that match the specified criteria.
        /// 
        ///  
        /// <para>
        /// If cross-Region aggregation is enabled, then when you call <c>GetFindings</c> from
        /// the home Region, the results include all of the matching findings from both the home
        /// Region and linked Regions.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindings service method.</param>
        /// <returns>The response from the GetFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindings">REST API Reference for GetFindings Operation</seealso>
        public virtual GetFindingsResponse GetFindings(GetFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsResponseUnmarshaller.Instance;

            return Invoke<GetFindingsResponse>(request, options);
        }
#else
        internal virtual GetFindingsResponse GetFindings(GetFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsResponseUnmarshaller.Instance;

            return Invoke<GetFindingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of findings that match the specified criteria.
        /// 
        ///  
        /// <para>
        /// If cross-Region aggregation is enabled, then when you call <c>GetFindings</c> from
        /// the home Region, the results include all of the matching findings from both the home
        /// Region and linked Regions.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindings">REST API Reference for GetFindings Operation</seealso>
        public virtual Task<GetFindingsResponse> GetFindingsAsync(GetFindingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsResponseUnmarshaller.Instance;

            return InvokeAsync<GetFindingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns findings trend data based on the specified criteria. This operation helps
        /// you analyze patterns and changes in findings over time.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingsTrendsV2 service method.</param>
        /// <returns>The response from the GetFindingsTrendsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingsTrendsV2">REST API Reference for GetFindingsTrendsV2 Operation</seealso>
        public virtual GetFindingsTrendsV2Response GetFindingsTrendsV2(GetFindingsTrendsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsTrendsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsTrendsV2ResponseUnmarshaller.Instance;

            return Invoke<GetFindingsTrendsV2Response>(request, options);
        }
#else
        internal virtual GetFindingsTrendsV2Response GetFindingsTrendsV2(GetFindingsTrendsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsTrendsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsTrendsV2ResponseUnmarshaller.Instance;

            return Invoke<GetFindingsTrendsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns findings trend data based on the specified criteria. This operation helps
        /// you analyze patterns and changes in findings over time.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingsTrendsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFindingsTrendsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingsTrendsV2">REST API Reference for GetFindingsTrendsV2 Operation</seealso>
        public virtual Task<GetFindingsTrendsV2Response> GetFindingsTrendsV2Async(GetFindingsTrendsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsTrendsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsTrendsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetFindingsTrendsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of findings that match the specified criteria.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you retrieve
        /// findings from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to refine results based on finding attributes.
        /// You can use <c>Scopes</c> and <c>Filters</c> independently or together. When both
        /// are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c> refines
        /// results within that scoped data set.
        /// </para>
        ///  
        /// <para>
        ///  <c>GetFindings</c> and <c>GetFindingsV2</c> both use <c>securityhub:GetFindings</c>
        /// in the <c>Action</c> element of an IAM policy statement. You must have permission
        /// to perform the <c>securityhub:GetFindings</c> action.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingsV2 service method.</param>
        /// <returns>The response from the GetFindingsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingsV2">REST API Reference for GetFindingsV2 Operation</seealso>
        public virtual GetFindingsV2Response GetFindingsV2(GetFindingsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsV2ResponseUnmarshaller.Instance;

            return Invoke<GetFindingsV2Response>(request, options);
        }
#else
        internal virtual GetFindingsV2Response GetFindingsV2(GetFindingsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsV2ResponseUnmarshaller.Instance;

            return Invoke<GetFindingsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of findings that match the specified criteria.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you retrieve
        /// findings from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to refine results based on finding attributes.
        /// You can use <c>Scopes</c> and <c>Filters</c> independently or together. When both
        /// are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c> refines
        /// results within that scoped data set.
        /// </para>
        ///  
        /// <para>
        ///  <c>GetFindings</c> and <c>GetFindingsV2</c> both use <c>securityhub:GetFindings</c>
        /// in the <c>Action</c> element of an IAM policy statement. You must have permission
        /// to perform the <c>securityhub:GetFindings</c> action.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFindingsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFindingsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetFindingsV2">REST API Reference for GetFindingsV2 Operation</seealso>
        public virtual Task<GetFindingsV2Response> GetFindingsV2Async(GetFindingsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFindingsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFindingsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetFindingsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the results of the Security Hub CSPM insight specified by the insight ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInsightResults service method.</param>
        /// <returns>The response from the GetInsightResults service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetInsightResults">REST API Reference for GetInsightResults Operation</seealso>
        public virtual GetInsightResultsResponse GetInsightResults(GetInsightResultsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInsightResultsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInsightResultsResponseUnmarshaller.Instance;

            return Invoke<GetInsightResultsResponse>(request, options);
        }
#else
        internal virtual GetInsightResultsResponse GetInsightResults(GetInsightResultsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInsightResultsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInsightResultsResponseUnmarshaller.Instance;

            return Invoke<GetInsightResultsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the results of the Security Hub CSPM insight specified by the insight ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInsightResults service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInsightResults service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetInsightResults">REST API Reference for GetInsightResults Operation</seealso>
        public virtual Task<GetInsightResultsResponse> GetInsightResultsAsync(GetInsightResultsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInsightResultsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInsightResultsResponseUnmarshaller.Instance;

            return InvokeAsync<GetInsightResultsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists and describes insights for the specified insight ARNs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInsights service method.</param>
        /// <returns>The response from the GetInsights service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetInsights">REST API Reference for GetInsights Operation</seealso>
        public virtual GetInsightsResponse GetInsights(GetInsightsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInsightsResponseUnmarshaller.Instance;

            return Invoke<GetInsightsResponse>(request, options);
        }
#else
        internal virtual GetInsightsResponse GetInsights(GetInsightsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInsightsResponseUnmarshaller.Instance;

            return Invoke<GetInsightsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists and describes insights for the specified insight ARNs.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInsights service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInsights service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetInsights">REST API Reference for GetInsights Operation</seealso>
        public virtual Task<GetInsightsResponse> GetInsightsAsync(GetInsightsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInsightsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInsightsResponseUnmarshaller.Instance;

            return InvokeAsync<GetInsightsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Returns the count of all Security Hub CSPM membership invitations that were sent to
        /// the calling member account, not including the currently accepted invitation. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvitationsCount service method.</param>
        /// <returns>The response from the GetInvitationsCount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetInvitationsCount">REST API Reference for GetInvitationsCount Operation</seealso>
        public virtual GetInvitationsCountResponse GetInvitationsCount(GetInvitationsCountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvitationsCountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvitationsCountResponseUnmarshaller.Instance;

            return Invoke<GetInvitationsCountResponse>(request, options);
        }
#else
        internal virtual GetInvitationsCountResponse GetInvitationsCount(GetInvitationsCountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvitationsCountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvitationsCountResponseUnmarshaller.Instance;

            return Invoke<GetInvitationsCountResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Returns the count of all Security Hub CSPM membership invitations that were sent to
        /// the calling member account, not including the currently accepted invitation. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetInvitationsCount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetInvitationsCount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetInvitationsCount">REST API Reference for GetInvitationsCount Operation</seealso>
        public virtual Task<GetInvitationsCountResponse> GetInvitationsCountAsync(GetInvitationsCountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetInvitationsCountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetInvitationsCountResponseUnmarshaller.Instance;

            return InvokeAsync<GetInvitationsCountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// This method is deprecated. Instead, use <c>GetAdministratorAccount</c>.
        /// 
        ///  
        /// <para>
        /// The Security Hub CSPM console continues to use <c>GetMasterAccount</c>. It will eventually
        /// change to use <c>GetAdministratorAccount</c>. Any IAM policies that specifically control
        /// access to this function must continue to use <c>GetMasterAccount</c>. You should also
        /// add <c>GetAdministratorAccount</c> to your policies to ensure that the correct permissions
        /// are in place after the console begins to use <c>GetAdministratorAccount</c>.
        /// </para>
        ///  
        /// <para>
        /// Provides the details for the Security Hub CSPM administrator account for the current
        /// member account.
        /// </para>
        ///  
        /// <para>
        /// Can be used by both member accounts that are managed using Organizations and accounts
        /// that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMasterAccount service method.</param>
        /// <returns>The response from the GetMasterAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetMasterAccount">REST API Reference for GetMasterAccount Operation</seealso>
        [Obsolete("This API has been deprecated, use GetAdministratorAccount API instead.")]
        public virtual GetMasterAccountResponse GetMasterAccount(GetMasterAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMasterAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMasterAccountResponseUnmarshaller.Instance;

            return Invoke<GetMasterAccountResponse>(request, options);
        }
#else
        [Obsolete("This API has been deprecated, use GetAdministratorAccount API instead.")]
        internal virtual GetMasterAccountResponse GetMasterAccount(GetMasterAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMasterAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMasterAccountResponseUnmarshaller.Instance;

            return Invoke<GetMasterAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// This method is deprecated. Instead, use <c>GetAdministratorAccount</c>.
        /// 
        ///  
        /// <para>
        /// The Security Hub CSPM console continues to use <c>GetMasterAccount</c>. It will eventually
        /// change to use <c>GetAdministratorAccount</c>. Any IAM policies that specifically control
        /// access to this function must continue to use <c>GetMasterAccount</c>. You should also
        /// add <c>GetAdministratorAccount</c> to your policies to ensure that the correct permissions
        /// are in place after the console begins to use <c>GetAdministratorAccount</c>.
        /// </para>
        ///  
        /// <para>
        /// Provides the details for the Security Hub CSPM administrator account for the current
        /// member account.
        /// </para>
        ///  
        /// <para>
        /// Can be used by both member accounts that are managed using Organizations and accounts
        /// that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMasterAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMasterAccount service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetMasterAccount">REST API Reference for GetMasterAccount Operation</seealso>
        [Obsolete("This API has been deprecated, use GetAdministratorAccount API instead.")]
        public virtual Task<GetMasterAccountResponse> GetMasterAccountAsync(GetMasterAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMasterAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMasterAccountResponseUnmarshaller.Instance;

            return InvokeAsync<GetMasterAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details for the Security Hub CSPM member accounts for the specified account
        /// IDs.
        /// 
        ///  
        /// <para>
        /// An administrator account can be either the delegated Security Hub CSPM administrator
        /// account for an organization or an administrator account that enabled Security Hub
        /// CSPM manually.
        /// </para>
        ///  
        /// <para>
        /// The results include both member accounts that are managed using Organizations and
        /// accounts that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMembers service method.</param>
        /// <returns>The response from the GetMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetMembers">REST API Reference for GetMembers Operation</seealso>
        public virtual GetMembersResponse GetMembers(GetMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMembersResponseUnmarshaller.Instance;

            return Invoke<GetMembersResponse>(request, options);
        }
#else
        internal virtual GetMembersResponse GetMembers(GetMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMembersResponseUnmarshaller.Instance;

            return Invoke<GetMembersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details for the Security Hub CSPM member accounts for the specified account
        /// IDs.
        /// 
        ///  
        /// <para>
        /// An administrator account can be either the delegated Security Hub CSPM administrator
        /// account for an organization or an administrator account that enabled Security Hub
        /// CSPM manually.
        /// </para>
        ///  
        /// <para>
        /// The results include both member accounts that are managed using Organizations and
        /// accounts that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMembers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetMembers">REST API Reference for GetMembers Operation</seealso>
        public virtual Task<GetMembersResponse> GetMembersAsync(GetMembersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMembersResponseUnmarshaller.Instance;

            return InvokeAsync<GetMembersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a provider deployment, including its status. Only the Security
        /// Hub delegated administrator account that owns the deployment can call this operation.
        /// For the meaning of each status, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-monitor.html#securityhub-v2-extended-plan-deployment-status">Deployment
        /// statuses</a> in the <i>Security Hub User Guide</i>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProviderDeployment service method.</param>
        /// <returns>The response from the GetProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetProviderDeployment">REST API Reference for GetProviderDeployment Operation</seealso>
        public virtual GetProviderDeploymentResponse GetProviderDeployment(GetProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<GetProviderDeploymentResponse>(request, options);
        }
#else
        internal virtual GetProviderDeploymentResponse GetProviderDeployment(GetProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<GetProviderDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of a provider deployment, including its status. Only the Security
        /// Hub delegated administrator account that owns the deployment can call this operation.
        /// For the meaning of each status, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-monitor.html#securityhub-v2-extended-plan-deployment-status">Deployment
        /// statuses</a> in the <i>Security Hub User Guide</i>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProviderDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetProviderDeployment">REST API Reference for GetProviderDeployment Operation</seealso>
        public virtual Task<GetProviderDeploymentResponse> GetProviderDeploymentAsync(GetProviderDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProviderDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<GetProviderDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the details of a provider tenant, including the tenant data.
        /// 
        ///  
        /// <para>
        /// The Security Hub delegated administrator account that owns the tenant can call this
        /// operation. The provider of the product can also call it through the tenant access
        /// role. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-prereqs.html">Prerequisites
        /// for auto deployment of Extended plan products</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// If the customer managed key that encrypts the tenant data is disabled, scheduled for
        /// deletion, or deleted, this operation returns a <c>ConflictException</c>. For how to
        /// restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
        /// availability</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProviderTenant service method.</param>
        /// <returns>The response from the GetProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetProviderTenant">REST API Reference for GetProviderTenant Operation</seealso>
        public virtual GetProviderTenantResponse GetProviderTenant(GetProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProviderTenantResponseUnmarshaller.Instance;

            return Invoke<GetProviderTenantResponse>(request, options);
        }
#else
        internal virtual GetProviderTenantResponse GetProviderTenant(GetProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProviderTenantResponseUnmarshaller.Instance;

            return Invoke<GetProviderTenantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the details of a provider tenant, including the tenant data.
        /// 
        ///  
        /// <para>
        /// The Security Hub delegated administrator account that owns the tenant can call this
        /// operation. The provider of the product can also call it through the tenant access
        /// role. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-prereqs.html">Prerequisites
        /// for auto deployment of Extended plan products</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// If the customer managed key that encrypts the tenant data is disabled, scheduled for
        /// deletion, or deleted, this operation returns a <c>ConflictException</c>. For how to
        /// restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
        /// availability</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetProviderTenant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetProviderTenant">REST API Reference for GetProviderTenant Operation</seealso>
        public virtual Task<GetProviderTenantResponse> GetProviderTenantAsync(GetProviderTenantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetProviderTenantResponseUnmarshaller.Instance;

            return InvokeAsync<GetProviderTenantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the recommended policy to remediate a Security Hub finding. <c>GetRecommendedPolicyV2</c>
        /// only supports findings for unused permissions.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, or for the account
        /// that owns the finding, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRecommendedPolicyV2 service method.</param>
        /// <returns>The response from the GetRecommendedPolicyV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetRecommendedPolicyV2">REST API Reference for GetRecommendedPolicyV2 Operation</seealso>
        public virtual GetRecommendedPolicyV2Response GetRecommendedPolicyV2(GetRecommendedPolicyV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRecommendedPolicyV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRecommendedPolicyV2ResponseUnmarshaller.Instance;

            return Invoke<GetRecommendedPolicyV2Response>(request, options);
        }
#else
        internal virtual GetRecommendedPolicyV2Response GetRecommendedPolicyV2(GetRecommendedPolicyV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRecommendedPolicyV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRecommendedPolicyV2ResponseUnmarshaller.Instance;

            return Invoke<GetRecommendedPolicyV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the recommended policy to remediate a Security Hub finding. <c>GetRecommendedPolicyV2</c>
        /// only supports findings for unused permissions.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, or for the account
        /// that owns the finding, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRecommendedPolicyV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRecommendedPolicyV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetRecommendedPolicyV2">REST API Reference for GetRecommendedPolicyV2 Operation</seealso>
        public virtual Task<GetRecommendedPolicyV2Response> GetRecommendedPolicyV2Async(GetRecommendedPolicyV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRecommendedPolicyV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRecommendedPolicyV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetRecommendedPolicyV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves remediation targets for the account, or for all member accounts if the caller
        /// is the delegated administrator. Results are sorted by priority, highest first, and
        /// are paginated. Use <c>TargetUid</c> or <c>MetadataUid</c> to scope the request to
        /// a single target or finding.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>. It also returns an <c>AccessDeniedException</c>
        /// if you specify a <c>TargetUid</c> that belongs to an account without the Essentials
        /// plan. If you're the delegated administrator, the results don't include member accounts
        /// that don't have the Essentials plan enabled.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRemediationsV2 service method.</param>
        /// <returns>The response from the GetRemediationsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetRemediationsV2">REST API Reference for GetRemediationsV2 Operation</seealso>
        public virtual GetRemediationsV2Response GetRemediationsV2(GetRemediationsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRemediationsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRemediationsV2ResponseUnmarshaller.Instance;

            return Invoke<GetRemediationsV2Response>(request, options);
        }
#else
        internal virtual GetRemediationsV2Response GetRemediationsV2(GetRemediationsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRemediationsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRemediationsV2ResponseUnmarshaller.Instance;

            return Invoke<GetRemediationsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves remediation targets for the account, or for all member accounts if the caller
        /// is the delegated administrator. Results are sorted by priority, highest first, and
        /// are paginated. Use <c>TargetUid</c> or <c>MetadataUid</c> to scope the request to
        /// a single target or finding.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>. It also returns an <c>AccessDeniedException</c>
        /// if you specify a <c>TargetUid</c> that belongs to an account without the Essentials
        /// plan. If you're the delegated administrator, the results don't include member accounts
        /// that don't have the Essentials plan enabled.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRemediationsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRemediationsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetRemediationsV2">REST API Reference for GetRemediationsV2 Operation</seealso>
        public virtual Task<GetRemediationsV2Response> GetRemediationsV2Async(GetRemediationsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRemediationsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRemediationsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetRemediationsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves statistical information about Amazon Web Services resources and their associated
        /// security findings.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you aggregate
        /// resources from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// If you set <c>GroupByField</c> to <c>ResourceSubCategory</c>, <c>ResourceInfo.AIDetails.HostResourceType</c>,
        /// or <c>ResourceInfo.AIDetails.CanonicalId</c>, you must include a <c>ResourceCategory</c>
        /// string filter with comparison set to <c>EQUALS</c> and value <c>AI/ML</c> in the corresponding
        /// <c>ResourceGroupByRule</c>.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcesStatisticsV2 service method.</param>
        /// <returns>The response from the GetResourcesStatisticsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetResourcesStatisticsV2">REST API Reference for GetResourcesStatisticsV2 Operation</seealso>
        public virtual GetResourcesStatisticsV2Response GetResourcesStatisticsV2(GetResourcesStatisticsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesStatisticsV2ResponseUnmarshaller.Instance;

            return Invoke<GetResourcesStatisticsV2Response>(request, options);
        }
#else
        internal virtual GetResourcesStatisticsV2Response GetResourcesStatisticsV2(GetResourcesStatisticsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesStatisticsV2ResponseUnmarshaller.Instance;

            return Invoke<GetResourcesStatisticsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves statistical information about Amazon Web Services resources and their associated
        /// security findings.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you aggregate
        /// resources from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// If you set <c>GroupByField</c> to <c>ResourceSubCategory</c>, <c>ResourceInfo.AIDetails.HostResourceType</c>,
        /// or <c>ResourceInfo.AIDetails.CanonicalId</c>, you must include a <c>ResourceCategory</c>
        /// string filter with comparison set to <c>EQUALS</c> and value <c>AI/ML</c> in the corresponding
        /// <c>ResourceGroupByRule</c>.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcesStatisticsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcesStatisticsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetResourcesStatisticsV2">REST API Reference for GetResourcesStatisticsV2 Operation</seealso>
        public virtual Task<GetResourcesStatisticsV2Response> GetResourcesStatisticsV2Async(GetResourcesStatisticsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesStatisticsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourcesStatisticsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns resource trend data based on the specified criteria. This operation helps
        /// you analyze patterns and changes in resource compliance over time.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcesTrendsV2 service method.</param>
        /// <returns>The response from the GetResourcesTrendsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetResourcesTrendsV2">REST API Reference for GetResourcesTrendsV2 Operation</seealso>
        public virtual GetResourcesTrendsV2Response GetResourcesTrendsV2(GetResourcesTrendsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesTrendsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesTrendsV2ResponseUnmarshaller.Instance;

            return Invoke<GetResourcesTrendsV2Response>(request, options);
        }
#else
        internal virtual GetResourcesTrendsV2Response GetResourcesTrendsV2(GetResourcesTrendsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesTrendsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesTrendsV2ResponseUnmarshaller.Instance;

            return Invoke<GetResourcesTrendsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns resource trend data based on the specified criteria. This operation helps
        /// you analyze patterns and changes in resource compliance over time.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcesTrendsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcesTrendsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetResourcesTrendsV2">REST API Reference for GetResourcesTrendsV2 Operation</seealso>
        public virtual Task<GetResourcesTrendsV2Response> GetResourcesTrendsV2Async(GetResourcesTrendsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesTrendsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesTrendsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourcesTrendsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of resources.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you retrieve
        /// resources from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to refine results based on resource attributes.
        /// You can use <c>Scopes</c> and <c>Filters</c> independently or together. When both
        /// are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c> refines
        /// results within that scoped data set.
        /// </para>
        ///  
        /// <para>
        /// For AI/ML resources, the response includes the <c>ResourceSubCategory</c> field. For
        /// self-hosted AI resources and their host resources, the response also includes <c>ResourceInfo</c>
        /// with AI-specific details. Self-hosted AI resources use a <c>ResourceType</c> with
        /// the <c>SelfHosted::AI::</c> prefix, such as <c>SelfHosted::AI::Model</c>, <c>SelfHosted::AI::Agent</c>,
        /// <c>SelfHosted::AI::InferenceEndpoint</c>, and <c>SelfHosted::AI::ExternalEndpoint</c>.
        /// </para>
        ///  
        /// <para>
        /// If you filter by <c>ResourceSubCategory</c>, you must also include a <c>ResourceCategory</c>
        /// string filter with comparison set to <c>EQUALS</c> and value <c>AI/ML</c> in the same
        /// request.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcesV2 service method.</param>
        /// <returns>The response from the GetResourcesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetResourcesV2">REST API Reference for GetResourcesV2 Operation</seealso>
        public virtual GetResourcesV2Response GetResourcesV2(GetResourcesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesV2ResponseUnmarshaller.Instance;

            return Invoke<GetResourcesV2Response>(request, options);
        }
#else
        internal virtual GetResourcesV2Response GetResourcesV2(GetResourcesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesV2ResponseUnmarshaller.Instance;

            return Invoke<GetResourcesV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of resources.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>, which lets you retrieve
        /// resources from your entire organization or from specific organizational units. Only
        /// the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to refine results based on resource attributes.
        /// You can use <c>Scopes</c> and <c>Filters</c> independently or together. When both
        /// are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c> refines
        /// results within that scoped data set.
        /// </para>
        ///  
        /// <para>
        /// For AI/ML resources, the response includes the <c>ResourceSubCategory</c> field. For
        /// self-hosted AI resources and their host resources, the response also includes <c>ResourceInfo</c>
        /// with AI-specific details. Self-hosted AI resources use a <c>ResourceType</c> with
        /// the <c>SelfHosted::AI::</c> prefix, such as <c>SelfHosted::AI::Model</c>, <c>SelfHosted::AI::Agent</c>,
        /// <c>SelfHosted::AI::InferenceEndpoint</c>, and <c>SelfHosted::AI::ExternalEndpoint</c>.
        /// </para>
        ///  
        /// <para>
        /// If you filter by <c>ResourceSubCategory</c>, you must also include a <c>ResourceCategory</c>
        /// string filter with comparison set to <c>EQUALS</c> and value <c>AI/ML</c> in the same
        /// request.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetResourcesV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetResourcesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetResourcesV2">REST API Reference for GetResourcesV2 Operation</seealso>
        public virtual Task<GetResourcesV2Response> GetResourcesV2Async(GetResourcesV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetResourcesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetResourcesV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetResourcesV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the definition of a security control. The definition includes the control
        /// title, description, Region availability, parameter definitions, and other details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSecurityControlDefinition service method.</param>
        /// <returns>The response from the GetSecurityControlDefinition service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSecurityControlDefinition">REST API Reference for GetSecurityControlDefinition Operation</seealso>
        public virtual GetSecurityControlDefinitionResponse GetSecurityControlDefinition(GetSecurityControlDefinitionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSecurityControlDefinitionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSecurityControlDefinitionResponseUnmarshaller.Instance;

            return Invoke<GetSecurityControlDefinitionResponse>(request, options);
        }
#else
        internal virtual GetSecurityControlDefinitionResponse GetSecurityControlDefinition(GetSecurityControlDefinitionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSecurityControlDefinitionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSecurityControlDefinitionResponseUnmarshaller.Instance;

            return Invoke<GetSecurityControlDefinitionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the definition of a security control. The definition includes the control
        /// title, description, Region availability, parameter definitions, and other details.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSecurityControlDefinition service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSecurityControlDefinition service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSecurityControlDefinition">REST API Reference for GetSecurityControlDefinition Operation</seealso>
        public virtual Task<GetSecurityControlDefinitionResponse> GetSecurityControlDefinitionAsync(GetSecurityControlDefinitionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSecurityControlDefinitionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSecurityControlDefinitionResponseUnmarshaller.Instance;

            return InvokeAsync<GetSecurityControlDefinitionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of resources that contain a specific software package. You identify
        /// the package with <c>PackageName</c> and <c>PackageType</c>. To narrow the results
        /// to one version of the package, include <c>PackageVersion</c>.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
        /// you can retrieve resources from your entire organization or from specific organizational
        /// units. Only the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to further refine results based on resource
        /// attributes, such as <c>ResourceType</c> or <c>Region</c>.
        /// </para>
        ///  
        /// <para>
        /// This operation returns paginated results. To retrieve additional results, use the
        /// <c>NextToken</c> value from the previous response.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSoftwareResourcesV2 service method.</param>
        /// <returns>The response from the GetSoftwareResourcesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSoftwareResourcesV2">REST API Reference for GetSoftwareResourcesV2 Operation</seealso>
        public virtual GetSoftwareResourcesV2Response GetSoftwareResourcesV2(GetSoftwareResourcesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareResourcesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareResourcesV2ResponseUnmarshaller.Instance;

            return Invoke<GetSoftwareResourcesV2Response>(request, options);
        }
#else
        internal virtual GetSoftwareResourcesV2Response GetSoftwareResourcesV2(GetSoftwareResourcesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareResourcesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareResourcesV2ResponseUnmarshaller.Instance;

            return Invoke<GetSoftwareResourcesV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of resources that contain a specific software package. You identify
        /// the package with <c>PackageName</c> and <c>PackageType</c>. To narrow the results
        /// to one version of the package, include <c>PackageVersion</c>.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
        /// you can retrieve resources from your entire organization or from specific organizational
        /// units. Only the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to further refine results based on resource
        /// attributes, such as <c>ResourceType</c> or <c>Region</c>.
        /// </para>
        ///  
        /// <para>
        /// This operation returns paginated results. To retrieve additional results, use the
        /// <c>NextToken</c> value from the previous response.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSoftwareResourcesV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSoftwareResourcesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSoftwareResourcesV2">REST API Reference for GetSoftwareResourcesV2 Operation</seealso>
        public virtual Task<GetSoftwareResourcesV2Response> GetSoftwareResourcesV2Async(GetSoftwareResourcesV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareResourcesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareResourcesV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetSoftwareResourcesV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves aggregated counts of software packages installed on your resources, grouped
        /// by a field that you specify. For example, you can return the most common package types
        /// or the accounts with the most installed packages.
        /// 
        ///  
        /// <para>
        /// Each count is the number of package-to-resource pairs that match the grouping value.
        /// A package installed on three resources contributes three to the count.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
        /// you can aggregate software from your entire organization or from specific organizational
        /// units. Only the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// This operation doesn't paginate. Use <c>MaxStatisticResults</c> to control how many
        /// grouping values are returned.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSoftwareStatisticsV2 service method.</param>
        /// <returns>The response from the GetSoftwareStatisticsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSoftwareStatisticsV2">REST API Reference for GetSoftwareStatisticsV2 Operation</seealso>
        public virtual GetSoftwareStatisticsV2Response GetSoftwareStatisticsV2(GetSoftwareStatisticsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareStatisticsV2ResponseUnmarshaller.Instance;

            return Invoke<GetSoftwareStatisticsV2Response>(request, options);
        }
#else
        internal virtual GetSoftwareStatisticsV2Response GetSoftwareStatisticsV2(GetSoftwareStatisticsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareStatisticsV2ResponseUnmarshaller.Instance;

            return Invoke<GetSoftwareStatisticsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves aggregated counts of software packages installed on your resources, grouped
        /// by a field that you specify. For example, you can return the most common package types
        /// or the accounts with the most installed packages.
        /// 
        ///  
        /// <para>
        /// Each count is the number of package-to-resource pairs that match the grouping value.
        /// A package installed on three resources contributes three to the count.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
        /// you can aggregate software from your entire organization or from specific organizational
        /// units. Only the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// This operation doesn't paginate. Use <c>MaxStatisticResults</c> to control how many
        /// grouping values are returned.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSoftwareStatisticsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSoftwareStatisticsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSoftwareStatisticsV2">REST API Reference for GetSoftwareStatisticsV2 Operation</seealso>
        public virtual Task<GetSoftwareStatisticsV2Response> GetSoftwareStatisticsV2Async(GetSoftwareStatisticsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareStatisticsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareStatisticsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetSoftwareStatisticsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of software packages installed on your resources. Each result identifies
        /// a package by name, version, and type, and includes the number of resources that contain
        /// that package.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
        /// you can retrieve software from your entire organization or from specific organizational
        /// units. Only the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to refine results based on package and resource
        /// attributes. You can use <c>Scopes</c> and <c>Filters</c> independently or together.
        /// When both are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c>
        /// refines results within that scoped data set.
        /// </para>
        ///  
        /// <para>
        /// To list the resources that contain a specific package, use <c>GetSoftwareResourcesV2</c>.
        /// To get counts of software grouped by a field, use <c>GetSoftwareStatisticsV2</c>.
        /// </para>
        ///  
        /// <para>
        /// This operation returns paginated results. To retrieve additional results, use the
        /// <c>NextToken</c> value from the previous response.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSoftwareV2 service method.</param>
        /// <returns>The response from the GetSoftwareV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSoftwareV2">REST API Reference for GetSoftwareV2 Operation</seealso>
        public virtual GetSoftwareV2Response GetSoftwareV2(GetSoftwareV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareV2ResponseUnmarshaller.Instance;

            return Invoke<GetSoftwareV2Response>(request, options);
        }
#else
        internal virtual GetSoftwareV2Response GetSoftwareV2(GetSoftwareV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareV2ResponseUnmarshaller.Instance;

            return Invoke<GetSoftwareV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of software packages installed on your resources. Each result identifies
        /// a package by name, version, and type, and includes the number of resources that contain
        /// that package.
        /// 
        ///  
        /// <para>
        /// You can use the <c>Scopes</c> parameter to define the data boundary for the query.
        /// Currently, <c>Scopes</c> supports <c>AwsOrganizations</c>. With <c>AwsOrganizations</c>,
        /// you can retrieve software from your entire organization or from specific organizational
        /// units. Only the delegated administrator account can use <c>Scopes</c>.
        /// </para>
        ///  
        /// <para>
        /// You can use the <c>Filters</c> parameter to refine results based on package and resource
        /// attributes. You can use <c>Scopes</c> and <c>Filters</c> independently or together.
        /// When both are provided, <c>Scopes</c> narrows the data set first, and then <c>Filters</c>
        /// refines results within that scoped data set.
        /// </para>
        ///  
        /// <para>
        /// To list the resources that contain a specific package, use <c>GetSoftwareResourcesV2</c>.
        /// To get counts of software grouped by a field, use <c>GetSoftwareStatisticsV2</c>.
        /// </para>
        ///  
        /// <para>
        /// This operation returns paginated results. To retrieve additional results, use the
        /// <c>NextToken</c> value from the previous response.
        /// </para>
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, this operation
        /// returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSoftwareV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSoftwareV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/GetSoftwareV2">REST API Reference for GetSoftwareV2 Operation</seealso>
        public virtual Task<GetSoftwareV2Response> GetSoftwareV2Async(GetSoftwareV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSoftwareV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSoftwareV2ResponseUnmarshaller.Instance;

            return InvokeAsync<GetSoftwareV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Invites other Amazon Web Services accounts to become member accounts for the Security
        /// Hub CSPM administrator account that the invitation is sent from.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used to invite accounts that don't belong to an Amazon Web
        /// Services organization. Organization accounts don't receive invitations.
        /// </para>
        ///  
        /// <para>
        /// Before you can use this action to invite a member, you must first use the <c>CreateMembers</c>
        /// action to create the member account in Security Hub CSPM.
        /// </para>
        ///  
        /// <para>
        /// When the account owner enables Security Hub CSPM and accepts the invitation to become
        /// a member account, the administrator account can view the findings generated in the
        /// member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InviteMembers service method.</param>
        /// <returns>The response from the InviteMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/InviteMembers">REST API Reference for InviteMembers Operation</seealso>
        public virtual InviteMembersResponse InviteMembers(InviteMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InviteMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InviteMembersResponseUnmarshaller.Instance;

            return Invoke<InviteMembersResponse>(request, options);
        }
#else
        internal virtual InviteMembersResponse InviteMembers(InviteMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InviteMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InviteMembersResponseUnmarshaller.Instance;

            return Invoke<InviteMembersResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Invites other Amazon Web Services accounts to become member accounts for the Security
        /// Hub CSPM administrator account that the invitation is sent from.
        /// </para>
        ///  
        /// <para>
        /// This operation is only used to invite accounts that don't belong to an Amazon Web
        /// Services organization. Organization accounts don't receive invitations.
        /// </para>
        ///  
        /// <para>
        /// Before you can use this action to invite a member, you must first use the <c>CreateMembers</c>
        /// action to create the member account in Security Hub CSPM.
        /// </para>
        ///  
        /// <para>
        /// When the account owner enables Security Hub CSPM and accepts the invitation to become
        /// a member account, the administrator account can view the findings generated in the
        /// member account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the InviteMembers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the InviteMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/InviteMembers">REST API Reference for InviteMembers Operation</seealso>
        public virtual Task<InviteMembersResponse> InviteMembersAsync(InviteMembersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = InviteMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = InviteMembersResponseUnmarshaller.Instance;

            return InvokeAsync<InviteMembersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a list of V2 aggregators.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAggregatorsV2 service method.</param>
        /// <returns>The response from the ListAggregatorsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListAggregatorsV2">REST API Reference for ListAggregatorsV2 Operation</seealso>
        public virtual ListAggregatorsV2Response ListAggregatorsV2(ListAggregatorsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAggregatorsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAggregatorsV2ResponseUnmarshaller.Instance;

            return Invoke<ListAggregatorsV2Response>(request, options);
        }
#else
        internal virtual ListAggregatorsV2Response ListAggregatorsV2(ListAggregatorsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAggregatorsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAggregatorsV2ResponseUnmarshaller.Instance;

            return Invoke<ListAggregatorsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a list of V2 aggregators.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAggregatorsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAggregatorsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListAggregatorsV2">REST API Reference for ListAggregatorsV2 Operation</seealso>
        public virtual Task<ListAggregatorsV2Response> ListAggregatorsV2Async(ListAggregatorsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAggregatorsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAggregatorsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<ListAggregatorsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// A list of automation rules and their metadata for the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAutomationRules service method.</param>
        /// <returns>The response from the ListAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListAutomationRules">REST API Reference for ListAutomationRules Operation</seealso>
        public virtual ListAutomationRulesResponse ListAutomationRules(ListAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<ListAutomationRulesResponse>(request, options);
        }
#else
        internal virtual ListAutomationRulesResponse ListAutomationRules(ListAutomationRulesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAutomationRulesResponseUnmarshaller.Instance;

            return Invoke<ListAutomationRulesResponse>(request, options);
        }
#endif

        /// <summary>
        /// A list of automation rules and their metadata for the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAutomationRules service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAutomationRules service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListAutomationRules">REST API Reference for ListAutomationRules Operation</seealso>
        public virtual Task<ListAutomationRulesResponse> ListAutomationRulesAsync(ListAutomationRulesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAutomationRulesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAutomationRulesResponseUnmarshaller.Instance;

            return InvokeAsync<ListAutomationRulesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of automation rules and metadata for the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAutomationRulesV2 service method.</param>
        /// <returns>The response from the ListAutomationRulesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListAutomationRulesV2">REST API Reference for ListAutomationRulesV2 Operation</seealso>
        public virtual ListAutomationRulesV2Response ListAutomationRulesV2(ListAutomationRulesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAutomationRulesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAutomationRulesV2ResponseUnmarshaller.Instance;

            return Invoke<ListAutomationRulesV2Response>(request, options);
        }
#else
        internal virtual ListAutomationRulesV2Response ListAutomationRulesV2(ListAutomationRulesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAutomationRulesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAutomationRulesV2ResponseUnmarshaller.Instance;

            return Invoke<ListAutomationRulesV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of automation rules and metadata for the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAutomationRulesV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAutomationRulesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListAutomationRulesV2">REST API Reference for ListAutomationRulesV2 Operation</seealso>
        public virtual Task<ListAutomationRulesV2Response> ListAutomationRulesV2Async(ListAutomationRulesV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAutomationRulesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAutomationRulesV2ResponseUnmarshaller.Instance;

            return InvokeAsync<ListAutomationRulesV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the configuration policies that the Security Hub CSPM delegated administrator
        /// has created for your organization. Only the delegated administrator can invoke this
        /// operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConfigurationPolicies service method.</param>
        /// <returns>The response from the ListConfigurationPolicies service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConfigurationPolicies">REST API Reference for ListConfigurationPolicies Operation</seealso>
        public virtual ListConfigurationPoliciesResponse ListConfigurationPolicies(ListConfigurationPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConfigurationPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConfigurationPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListConfigurationPoliciesResponse>(request, options);
        }
#else
        internal virtual ListConfigurationPoliciesResponse ListConfigurationPolicies(ListConfigurationPoliciesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConfigurationPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConfigurationPoliciesResponseUnmarshaller.Instance;

            return Invoke<ListConfigurationPoliciesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the configuration policies that the Security Hub CSPM delegated administrator
        /// has created for your organization. Only the delegated administrator can invoke this
        /// operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConfigurationPolicies service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConfigurationPolicies service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConfigurationPolicies">REST API Reference for ListConfigurationPolicies Operation</seealso>
        public virtual Task<ListConfigurationPoliciesResponse> ListConfigurationPoliciesAsync(ListConfigurationPoliciesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConfigurationPoliciesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConfigurationPoliciesResponseUnmarshaller.Instance;

            return InvokeAsync<ListConfigurationPoliciesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Provides information about the associations for your configuration policies and self-managed
        /// behavior. Only the Security Hub CSPM delegated administrator can invoke this operation
        /// from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConfigurationPolicyAssociations service method.</param>
        /// <returns>The response from the ListConfigurationPolicyAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConfigurationPolicyAssociations">REST API Reference for ListConfigurationPolicyAssociations Operation</seealso>
        public virtual ListConfigurationPolicyAssociationsResponse ListConfigurationPolicyAssociations(ListConfigurationPolicyAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConfigurationPolicyAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConfigurationPolicyAssociationsResponseUnmarshaller.Instance;

            return Invoke<ListConfigurationPolicyAssociationsResponse>(request, options);
        }
#else
        internal virtual ListConfigurationPolicyAssociationsResponse ListConfigurationPolicyAssociations(ListConfigurationPolicyAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConfigurationPolicyAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConfigurationPolicyAssociationsResponseUnmarshaller.Instance;

            return Invoke<ListConfigurationPolicyAssociationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Provides information about the associations for your configuration policies and self-managed
        /// behavior. Only the Security Hub CSPM delegated administrator can invoke this operation
        /// from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConfigurationPolicyAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConfigurationPolicyAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConfigurationPolicyAssociations">REST API Reference for ListConfigurationPolicyAssociations Operation</seealso>
        public virtual Task<ListConfigurationPolicyAssociationsResponse> ListConfigurationPolicyAssociationsAsync(ListConfigurationPolicyAssociationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConfigurationPolicyAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConfigurationPolicyAssociationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListConfigurationPolicyAssociationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the CSPM connectors and their metadata for the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectors service method.</param>
        /// <returns>The response from the ListConnectors service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConnectors">REST API Reference for ListConnectors Operation</seealso>
        public virtual ListConnectorsResponse ListConnectors(ListConnectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectorsResponseUnmarshaller.Instance;

            return Invoke<ListConnectorsResponse>(request, options);
        }
#else
        internal virtual ListConnectorsResponse ListConnectors(ListConnectorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectorsResponseUnmarshaller.Instance;

            return Invoke<ListConnectorsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the CSPM connectors and their metadata for the calling account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectors service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConnectors service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConnectors">REST API Reference for ListConnectors Operation</seealso>
        public virtual Task<ListConnectorsResponse> ListConnectorsAsync(ListConnectorsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectorsResponseUnmarshaller.Instance;

            return InvokeAsync<ListConnectorsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to retrieve a list of connectorsV2 and their metadata for the calling
        /// account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectorsV2 service method.</param>
        /// <returns>The response from the ListConnectorsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConnectorsV2">REST API Reference for ListConnectorsV2 Operation</seealso>
        public virtual ListConnectorsV2Response ListConnectorsV2(ListConnectorsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectorsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectorsV2ResponseUnmarshaller.Instance;

            return Invoke<ListConnectorsV2Response>(request, options);
        }
#else
        internal virtual ListConnectorsV2Response ListConnectorsV2(ListConnectorsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectorsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectorsV2ResponseUnmarshaller.Instance;

            return Invoke<ListConnectorsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to retrieve a list of connectorsV2 and their metadata for the calling
        /// account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListConnectorsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListConnectorsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListConnectorsV2">REST API Reference for ListConnectorsV2 Operation</seealso>
        public virtual Task<ListConnectorsV2Response> ListConnectorsV2Async(ListConnectorsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListConnectorsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListConnectorsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<ListConnectorsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all findings-generating solutions (products) that you are subscribed to receive
        /// findings from in Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnabledProductsForImport service method.</param>
        /// <returns>The response from the ListEnabledProductsForImport service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListEnabledProductsForImport">REST API Reference for ListEnabledProductsForImport Operation</seealso>
        public virtual ListEnabledProductsForImportResponse ListEnabledProductsForImport(ListEnabledProductsForImportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnabledProductsForImportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnabledProductsForImportResponseUnmarshaller.Instance;

            return Invoke<ListEnabledProductsForImportResponse>(request, options);
        }
#else
        internal virtual ListEnabledProductsForImportResponse ListEnabledProductsForImport(ListEnabledProductsForImportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnabledProductsForImportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnabledProductsForImportResponseUnmarshaller.Instance;

            return Invoke<ListEnabledProductsForImportResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists all findings-generating solutions (products) that you are subscribed to receive
        /// findings from in Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListEnabledProductsForImport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListEnabledProductsForImport service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListEnabledProductsForImport">REST API Reference for ListEnabledProductsForImport Operation</seealso>
        public virtual Task<ListEnabledProductsForImportResponse> ListEnabledProductsForImportAsync(ListEnabledProductsForImportRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListEnabledProductsForImportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListEnabledProductsForImportResponseUnmarshaller.Instance;

            return InvokeAsync<ListEnabledProductsForImportResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the findings export jobs in your account as a paginated list of <c>ExportSummary</c>
        /// objects. You can filter the results by job <c>Status</c> or <c>DataType</c>.
        /// 
        ///  
        /// <para>
        /// To page through the results, use the <c>MaxResults</c> and <c>NextToken</c> parameters.
        /// If the response includes a <c>NextToken</c> value, pass it in a subsequent request
        /// to retrieve the next page of results.
        /// </para>
        ///  
        /// <para>
        /// Each <c>ExportSummary</c> reports the output <c>Format</c> of the job but not its
        /// full <c>OutputConfiguration</c>. To retrieve the filters and selected fields that
        /// a job was started with, call <c>GetExportJobV2</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExportJobsV2 service method.</param>
        /// <returns>The response from the ListExportJobsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListExportJobsV2">REST API Reference for ListExportJobsV2 Operation</seealso>
        public virtual ListExportJobsV2Response ListExportJobsV2(ListExportJobsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExportJobsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExportJobsV2ResponseUnmarshaller.Instance;

            return Invoke<ListExportJobsV2Response>(request, options);
        }
#else
        internal virtual ListExportJobsV2Response ListExportJobsV2(ListExportJobsV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExportJobsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExportJobsV2ResponseUnmarshaller.Instance;

            return Invoke<ListExportJobsV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Returns the findings export jobs in your account as a paginated list of <c>ExportSummary</c>
        /// objects. You can filter the results by job <c>Status</c> or <c>DataType</c>.
        /// 
        ///  
        /// <para>
        /// To page through the results, use the <c>MaxResults</c> and <c>NextToken</c> parameters.
        /// If the response includes a <c>NextToken</c> value, pass it in a subsequent request
        /// to retrieve the next page of results.
        /// </para>
        ///  
        /// <para>
        /// Each <c>ExportSummary</c> reports the output <c>Format</c> of the job but not its
        /// full <c>OutputConfiguration</c>. To retrieve the filters and selected fields that
        /// a job was started with, call <c>GetExportJobV2</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExportJobsV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListExportJobsV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListExportJobsV2">REST API Reference for ListExportJobsV2 Operation</seealso>
        public virtual Task<ListExportJobsV2Response> ListExportJobsV2Async(ListExportJobsV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExportJobsV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExportJobsV2ResponseUnmarshaller.Instance;

            return InvokeAsync<ListExportJobsV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the exposure findings tied to a specific remediation target. Results are
        /// sorted by previous severity, highest first, and are paginated.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, or for the account
        /// that owns the remediation target, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExposuresByRemediationV2 service method.</param>
        /// <returns>The response from the ListExposuresByRemediationV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListExposuresByRemediationV2">REST API Reference for ListExposuresByRemediationV2 Operation</seealso>
        public virtual ListExposuresByRemediationV2Response ListExposuresByRemediationV2(ListExposuresByRemediationV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExposuresByRemediationV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExposuresByRemediationV2ResponseUnmarshaller.Instance;

            return Invoke<ListExposuresByRemediationV2Response>(request, options);
        }
#else
        internal virtual ListExposuresByRemediationV2Response ListExposuresByRemediationV2(ListExposuresByRemediationV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExposuresByRemediationV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExposuresByRemediationV2ResponseUnmarshaller.Instance;

            return Invoke<ListExposuresByRemediationV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the exposure findings tied to a specific remediation target. Results are
        /// sorted by previous severity, highest first, and are paginated.
        /// 
        ///  
        /// <para>
        /// If the Security Hub Essentials plan isn't enabled for your account, or for the account
        /// that owns the remediation target, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListExposuresByRemediationV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListExposuresByRemediationV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListExposuresByRemediationV2">REST API Reference for ListExposuresByRemediationV2 Operation</seealso>
        public virtual Task<ListExposuresByRemediationV2Response> ListExposuresByRemediationV2Async(ListExposuresByRemediationV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListExposuresByRemediationV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListExposuresByRemediationV2ResponseUnmarshaller.Instance;

            return InvokeAsync<ListExposuresByRemediationV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// If cross-Region aggregation is enabled, then <c>ListFindingAggregators</c> returns
        /// the Amazon Resource Name (ARN) of the finding aggregator. You can run this operation
        /// from any Amazon Web Services Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFindingAggregators service method.</param>
        /// <returns>The response from the ListFindingAggregators service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListFindingAggregators">REST API Reference for ListFindingAggregators Operation</seealso>
        public virtual ListFindingAggregatorsResponse ListFindingAggregators(ListFindingAggregatorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFindingAggregatorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFindingAggregatorsResponseUnmarshaller.Instance;

            return Invoke<ListFindingAggregatorsResponse>(request, options);
        }
#else
        internal virtual ListFindingAggregatorsResponse ListFindingAggregators(ListFindingAggregatorsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFindingAggregatorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFindingAggregatorsResponseUnmarshaller.Instance;

            return Invoke<ListFindingAggregatorsResponse>(request, options);
        }
#endif

        /// <summary>
        /// If cross-Region aggregation is enabled, then <c>ListFindingAggregators</c> returns
        /// the Amazon Resource Name (ARN) of the finding aggregator. You can run this operation
        /// from any Amazon Web Services Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFindingAggregators service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFindingAggregators service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListFindingAggregators">REST API Reference for ListFindingAggregators Operation</seealso>
        public virtual Task<ListFindingAggregatorsResponse> ListFindingAggregatorsAsync(ListFindingAggregatorsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFindingAggregatorsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFindingAggregatorsResponseUnmarshaller.Instance;

            return InvokeAsync<ListFindingAggregatorsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the free trial status of Security Hub features. A delegated Security Hub administrator
        /// can list the status for accounts in its organization. Any other account can list the
        /// status only for itself. Free trial status remains available after a feature is disabled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFreeTrialStatusesV2 service method.</param>
        /// <returns>The response from the ListFreeTrialStatusesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListFreeTrialStatusesV2">REST API Reference for ListFreeTrialStatusesV2 Operation</seealso>
        public virtual ListFreeTrialStatusesV2Response ListFreeTrialStatusesV2(ListFreeTrialStatusesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFreeTrialStatusesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFreeTrialStatusesV2ResponseUnmarshaller.Instance;

            return Invoke<ListFreeTrialStatusesV2Response>(request, options);
        }
#else
        internal virtual ListFreeTrialStatusesV2Response ListFreeTrialStatusesV2(ListFreeTrialStatusesV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFreeTrialStatusesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFreeTrialStatusesV2ResponseUnmarshaller.Instance;

            return Invoke<ListFreeTrialStatusesV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Lists the free trial status of Security Hub features. A delegated Security Hub administrator
        /// can list the status for accounts in its organization. Any other account can list the
        /// status only for itself. Free trial status remains available after a feature is disabled.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListFreeTrialStatusesV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListFreeTrialStatusesV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListFreeTrialStatusesV2">REST API Reference for ListFreeTrialStatusesV2 Operation</seealso>
        public virtual Task<ListFreeTrialStatusesV2Response> ListFreeTrialStatusesV2Async(ListFreeTrialStatusesV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListFreeTrialStatusesV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListFreeTrialStatusesV2ResponseUnmarshaller.Instance;

            return InvokeAsync<ListFreeTrialStatusesV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Lists all Security Hub CSPM membership invitations that were sent to the calling account.
        /// </para>
        ///  
        /// <para>
        /// Only accounts that are managed by invitation can use this operation. Accounts that
        /// are managed using the integration with Organizations don't receive invitations.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInvitations service method.</param>
        /// <returns>The response from the ListInvitations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListInvitations">REST API Reference for ListInvitations Operation</seealso>
        public virtual ListInvitationsResponse ListInvitations(ListInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvitationsResponseUnmarshaller.Instance;

            return Invoke<ListInvitationsResponse>(request, options);
        }
#else
        internal virtual ListInvitationsResponse ListInvitations(ListInvitationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvitationsResponseUnmarshaller.Instance;

            return Invoke<ListInvitationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// We recommend using Organizations instead of Security Hub CSPM invitations to manage
        /// your member accounts. For information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-accounts-orgs.html">Managing
        /// Security Hub CSPM administrator and member accounts with Organizations</a> in the
        /// <i>Security Hub CSPM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Lists all Security Hub CSPM membership invitations that were sent to the calling account.
        /// </para>
        ///  
        /// <para>
        /// Only accounts that are managed by invitation can use this operation. Accounts that
        /// are managed using the integration with Organizations don't receive invitations.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListInvitations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListInvitations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListInvitations">REST API Reference for ListInvitations Operation</seealso>
        public virtual Task<ListInvitationsResponse> ListInvitationsAsync(ListInvitationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListInvitationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListInvitationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListInvitationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists details about all member accounts for the current Security Hub CSPM administrator
        /// account.
        /// 
        ///  
        /// <para>
        /// The results include both member accounts that belong to an organization and member
        /// accounts that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListMembers service method.</param>
        /// <returns>The response from the ListMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListMembers">REST API Reference for ListMembers Operation</seealso>
        public virtual ListMembersResponse ListMembers(ListMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListMembersResponseUnmarshaller.Instance;

            return Invoke<ListMembersResponse>(request, options);
        }
#else
        internal virtual ListMembersResponse ListMembers(ListMembersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListMembersResponseUnmarshaller.Instance;

            return Invoke<ListMembersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists details about all member accounts for the current Security Hub CSPM administrator
        /// account.
        /// 
        ///  
        /// <para>
        /// The results include both member accounts that belong to an organization and member
        /// accounts that were invited manually.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListMembers service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListMembers service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListMembers">REST API Reference for ListMembers Operation</seealso>
        public virtual Task<ListMembersResponse> ListMembersAsync(ListMembersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListMembersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListMembersResponseUnmarshaller.Instance;

            return InvokeAsync<ListMembersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the Security Hub CSPM administrator accounts. Can only be called by the organization
        /// management account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOrganizationAdminAccounts service method.</param>
        /// <returns>The response from the ListOrganizationAdminAccounts service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListOrganizationAdminAccounts">REST API Reference for ListOrganizationAdminAccounts Operation</seealso>
        public virtual ListOrganizationAdminAccountsResponse ListOrganizationAdminAccounts(ListOrganizationAdminAccountsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOrganizationAdminAccountsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOrganizationAdminAccountsResponseUnmarshaller.Instance;

            return Invoke<ListOrganizationAdminAccountsResponse>(request, options);
        }
#else
        internal virtual ListOrganizationAdminAccountsResponse ListOrganizationAdminAccounts(ListOrganizationAdminAccountsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOrganizationAdminAccountsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOrganizationAdminAccountsResponseUnmarshaller.Instance;

            return Invoke<ListOrganizationAdminAccountsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the Security Hub CSPM administrator accounts. Can only be called by the organization
        /// management account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListOrganizationAdminAccounts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListOrganizationAdminAccounts service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListOrganizationAdminAccounts">REST API Reference for ListOrganizationAdminAccounts Operation</seealso>
        public virtual Task<ListOrganizationAdminAccountsResponse> ListOrganizationAdminAccountsAsync(ListOrganizationAdminAccountsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListOrganizationAdminAccountsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListOrganizationAdminAccountsResponseUnmarshaller.Instance;

            return InvokeAsync<ListOrganizationAdminAccountsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the provider deployments in your account. The results don't include
        /// deleted deployments. Only the Security Hub delegated administrator account can call
        /// this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProviderDeployments service method.</param>
        /// <returns>The response from the ListProviderDeployments service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListProviderDeployments">REST API Reference for ListProviderDeployments Operation</seealso>
        public virtual ListProviderDeploymentsResponse ListProviderDeployments(ListProviderDeploymentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProviderDeploymentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProviderDeploymentsResponseUnmarshaller.Instance;

            return Invoke<ListProviderDeploymentsResponse>(request, options);
        }
#else
        internal virtual ListProviderDeploymentsResponse ListProviderDeployments(ListProviderDeploymentsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProviderDeploymentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProviderDeploymentsResponseUnmarshaller.Instance;

            return Invoke<ListProviderDeploymentsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the provider deployments in your account. The results don't include
        /// deleted deployments. Only the Security Hub delegated administrator account can call
        /// this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProviderDeployments service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProviderDeployments service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListProviderDeployments">REST API Reference for ListProviderDeployments Operation</seealso>
        public virtual Task<ListProviderDeploymentsResponse> ListProviderDeploymentsAsync(ListProviderDeploymentsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProviderDeploymentsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProviderDeploymentsResponseUnmarshaller.Instance;

            return InvokeAsync<ListProviderDeploymentsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of the provider tenants in your account. The results don't include
        /// deleted tenants. Only the Security Hub delegated administrator account can call this
        /// operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProviderTenants service method.</param>
        /// <returns>The response from the ListProviderTenants service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListProviderTenants">REST API Reference for ListProviderTenants Operation</seealso>
        public virtual ListProviderTenantsResponse ListProviderTenants(ListProviderTenantsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProviderTenantsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProviderTenantsResponseUnmarshaller.Instance;

            return Invoke<ListProviderTenantsResponse>(request, options);
        }
#else
        internal virtual ListProviderTenantsResponse ListProviderTenants(ListProviderTenantsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProviderTenantsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProviderTenantsResponseUnmarshaller.Instance;

            return Invoke<ListProviderTenantsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a list of the provider tenants in your account. The results don't include
        /// deleted tenants. Only the Security Hub delegated administrator account can call this
        /// operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListProviderTenants service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListProviderTenants service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListProviderTenants">REST API Reference for ListProviderTenants Operation</seealso>
        public virtual Task<ListProviderTenantsResponse> ListProviderTenantsAsync(ListProviderTenantsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListProviderTenantsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListProviderTenantsResponseUnmarshaller.Instance;

            return InvokeAsync<ListProviderTenantsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all of the security controls that apply to a specified standard.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSecurityControlDefinitions service method.</param>
        /// <returns>The response from the ListSecurityControlDefinitions service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListSecurityControlDefinitions">REST API Reference for ListSecurityControlDefinitions Operation</seealso>
        public virtual ListSecurityControlDefinitionsResponse ListSecurityControlDefinitions(ListSecurityControlDefinitionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSecurityControlDefinitionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSecurityControlDefinitionsResponseUnmarshaller.Instance;

            return Invoke<ListSecurityControlDefinitionsResponse>(request, options);
        }
#else
        internal virtual ListSecurityControlDefinitionsResponse ListSecurityControlDefinitions(ListSecurityControlDefinitionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSecurityControlDefinitionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSecurityControlDefinitionsResponseUnmarshaller.Instance;

            return Invoke<ListSecurityControlDefinitionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists all of the security controls that apply to a specified standard.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListSecurityControlDefinitions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListSecurityControlDefinitions service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListSecurityControlDefinitions">REST API Reference for ListSecurityControlDefinitions Operation</seealso>
        public virtual Task<ListSecurityControlDefinitionsResponse> ListSecurityControlDefinitionsAsync(ListSecurityControlDefinitionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListSecurityControlDefinitionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListSecurityControlDefinitionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListSecurityControlDefinitionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Specifies whether a control is currently enabled or disabled in each enabled standard
        /// in the calling account. 
        /// 
        ///  
        /// <para>
        /// This operation omits standards control associations for standard subscriptions where
        /// <c>StandardsControlsUpdatable</c> has value <c>NOT_READY_FOR_UPDATES</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListStandardsControlAssociations service method.</param>
        /// <returns>The response from the ListStandardsControlAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListStandardsControlAssociations">REST API Reference for ListStandardsControlAssociations Operation</seealso>
        public virtual ListStandardsControlAssociationsResponse ListStandardsControlAssociations(ListStandardsControlAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListStandardsControlAssociationsResponseUnmarshaller.Instance;

            return Invoke<ListStandardsControlAssociationsResponse>(request, options);
        }
#else
        internal virtual ListStandardsControlAssociationsResponse ListStandardsControlAssociations(ListStandardsControlAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListStandardsControlAssociationsResponseUnmarshaller.Instance;

            return Invoke<ListStandardsControlAssociationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Specifies whether a control is currently enabled or disabled in each enabled standard
        /// in the calling account. 
        /// 
        ///  
        /// <para>
        /// This operation omits standards control associations for standard subscriptions where
        /// <c>StandardsControlsUpdatable</c> has value <c>NOT_READY_FOR_UPDATES</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListStandardsControlAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListStandardsControlAssociations service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListStandardsControlAssociations">REST API Reference for ListStandardsControlAssociations Operation</seealso>
        public virtual Task<ListStandardsControlAssociationsResponse> ListStandardsControlAssociationsAsync(ListStandardsControlAssociationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListStandardsControlAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListStandardsControlAssociationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListStandardsControlAssociationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a list of tags associated with a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Returns a list of tags associated with a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Reports the status of a provisioning request to Security Hub, and sends the provider
        /// parameters. Security Hub sends a provisioning request to the provider for a provider
        /// tenant or a provider deployment. Call this operation to respond to it.
        /// 
        ///  
        /// <para>
        /// Only the provider of an Extended plan product can call this operation, from its registered
        /// Amazon Web Services account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutProviderParameters service method.</param>
        /// <returns>The response from the PutProviderParameters service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/PutProviderParameters">REST API Reference for PutProviderParameters Operation</seealso>
        public virtual PutProviderParametersResponse PutProviderParameters(PutProviderParametersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutProviderParametersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutProviderParametersResponseUnmarshaller.Instance;

            return Invoke<PutProviderParametersResponse>(request, options);
        }
#else
        internal virtual PutProviderParametersResponse PutProviderParameters(PutProviderParametersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutProviderParametersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutProviderParametersResponseUnmarshaller.Instance;

            return Invoke<PutProviderParametersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Reports the status of a provisioning request to Security Hub, and sends the provider
        /// parameters. Security Hub sends a provisioning request to the provider for a provider
        /// tenant or a provider deployment. Call this operation to respond to it.
        /// 
        ///  
        /// <para>
        /// Only the provider of an Extended plan product can call this operation, from its registered
        /// Amazon Web Services account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutProviderParameters service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutProviderParameters service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/PutProviderParameters">REST API Reference for PutProviderParameters Operation</seealso>
        public virtual Task<PutProviderParametersResponse> PutProviderParametersAsync(PutProviderParametersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutProviderParametersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutProviderParametersResponseUnmarshaller.Instance;

            return InvokeAsync<PutProviderParametersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to complete the authorization based on input parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RegisterConnectorV2 service method.</param>
        /// <returns>The response from the RegisterConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/RegisterConnectorV2">REST API Reference for RegisterConnectorV2 Operation</seealso>
        public virtual RegisterConnectorV2Response RegisterConnectorV2(RegisterConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RegisterConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = RegisterConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<RegisterConnectorV2Response>(request, options);
        }
#else
        internal virtual RegisterConnectorV2Response RegisterConnectorV2(RegisterConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RegisterConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = RegisterConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<RegisterConnectorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to complete the authorization based on input parameters.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RegisterConnectorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RegisterConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/RegisterConnectorV2">REST API Reference for RegisterConnectorV2 Operation</seealso>
        public virtual Task<RegisterConnectorV2Response> RegisterConnectorV2Async(RegisterConnectorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RegisterConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = RegisterConnectorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<RegisterConnectorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Associates a target account, organizational unit, or the root with a specified configuration.
        /// The target can be associated with a configuration policy or self-managed behavior.
        /// Only the Security Hub CSPM delegated administrator can invoke this operation from
        /// the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartConfigurationPolicyAssociation service method.</param>
        /// <returns>The response from the StartConfigurationPolicyAssociation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartConfigurationPolicyAssociation">REST API Reference for StartConfigurationPolicyAssociation Operation</seealso>
        public virtual StartConfigurationPolicyAssociationResponse StartConfigurationPolicyAssociation(StartConfigurationPolicyAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartConfigurationPolicyAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartConfigurationPolicyAssociationResponseUnmarshaller.Instance;

            return Invoke<StartConfigurationPolicyAssociationResponse>(request, options);
        }
#else
        internal virtual StartConfigurationPolicyAssociationResponse StartConfigurationPolicyAssociation(StartConfigurationPolicyAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartConfigurationPolicyAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartConfigurationPolicyAssociationResponseUnmarshaller.Instance;

            return Invoke<StartConfigurationPolicyAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates a target account, organizational unit, or the root with a specified configuration.
        /// The target can be associated with a configuration policy or self-managed behavior.
        /// Only the Security Hub CSPM delegated administrator can invoke this operation from
        /// the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartConfigurationPolicyAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartConfigurationPolicyAssociation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartConfigurationPolicyAssociation">REST API Reference for StartConfigurationPolicyAssociation Operation</seealso>
        public virtual Task<StartConfigurationPolicyAssociationResponse> StartConfigurationPolicyAssociationAsync(StartConfigurationPolicyAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartConfigurationPolicyAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartConfigurationPolicyAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<StartConfigurationPolicyAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates a target account, organizational unit, or the root from a specified
        /// configuration. When you disassociate a configuration from its target, the target inherits
        /// the configuration of the closest parent. If there’s no configuration to inherit, the
        /// target retains its settings but becomes a self-managed account. A target can be disassociated
        /// from a configuration policy or self-managed behavior. Only the Security Hub CSPM delegated
        /// administrator can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartConfigurationPolicyDisassociation service method.</param>
        /// <returns>The response from the StartConfigurationPolicyDisassociation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartConfigurationPolicyDisassociation">REST API Reference for StartConfigurationPolicyDisassociation Operation</seealso>
        public virtual StartConfigurationPolicyDisassociationResponse StartConfigurationPolicyDisassociation(StartConfigurationPolicyDisassociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartConfigurationPolicyDisassociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartConfigurationPolicyDisassociationResponseUnmarshaller.Instance;

            return Invoke<StartConfigurationPolicyDisassociationResponse>(request, options);
        }
#else
        internal virtual StartConfigurationPolicyDisassociationResponse StartConfigurationPolicyDisassociation(StartConfigurationPolicyDisassociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartConfigurationPolicyDisassociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartConfigurationPolicyDisassociationResponseUnmarshaller.Instance;

            return Invoke<StartConfigurationPolicyDisassociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disassociates a target account, organizational unit, or the root from a specified
        /// configuration. When you disassociate a configuration from its target, the target inherits
        /// the configuration of the closest parent. If there’s no configuration to inherit, the
        /// target retains its settings but becomes a self-managed account. A target can be disassociated
        /// from a configuration policy or self-managed behavior. Only the Security Hub CSPM delegated
        /// administrator can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartConfigurationPolicyDisassociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartConfigurationPolicyDisassociation service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartConfigurationPolicyDisassociation">REST API Reference for StartConfigurationPolicyDisassociation Operation</seealso>
        public virtual Task<StartConfigurationPolicyDisassociationResponse> StartConfigurationPolicyDisassociationAsync(StartConfigurationPolicyDisassociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartConfigurationPolicyDisassociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartConfigurationPolicyDisassociationResponseUnmarshaller.Instance;

            return InvokeAsync<StartConfigurationPolicyDisassociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts an ad hoc export job that writes Security Hub findings to an Amazon Simple
        /// Storage Service (Amazon S3) bucket that you own. Because the export runs asynchronously,
        /// this operation returns only the <c>ExportJobId</c> of the new job; it doesn't wait
        /// for the export to finish. Use <c>GetExportJobV2</c> to poll the job, and <c>ListExportJobsV2</c>
        /// to view the export jobs in your account.
        /// 
        ///  
        /// <para>
        /// Security Hub allows only one export job in the <c>RUNNING</c> state per account at
        /// a time. If an export job is already running, this operation returns a <c>ServiceQuotaExceededException</c>.
        /// Wait for the running job to finish, or cancel it with <c>CancelExportJobV2</c>, before
        /// you start a new one.
        /// </para>
        ///  
        /// <para>
        /// Specify the destination bucket and Amazon Web Services Key Management Service (Amazon
        /// Web Services KMS) key in the <c>Destination</c> parameter, and the output format (<c>CSV</c>
        /// or <c>OCSF_JSON</c>), optional filters, and field selection in the <c>OutputConfiguration</c>
        /// parameter. Before you call this operation, you must grant Security Hub permission
        /// to write to your bucket and use your Amazon Web Services KMS key by adding the bucket
        /// policy and key policy statements shown in the Examples section.
        /// </para>
        ///  
        /// <para>
        /// Two identities use your Amazon Web Services KMS key, and each needs its own permission.
        /// Security Hub uses the key when it writes the export objects to your bucket. The IAM
        /// principal that calls <c>StartExportJobV2</c> must also have <c>kms:GenerateDataKey</c>
        /// and <c>kms:Decrypt</c> permissions on the key. The Examples section shows both grants.
        /// </para>
        ///  
        /// <para>
        /// A delegated administrator can use the optional <c>Scopes</c> parameter to export findings
        /// for specific organizations or organizational units (OUs).
        /// </para>
        ///  
        /// <para>
        /// To make the request idempotent, provide a <c>ClientToken</c>. If you retry a <c>StartExportJobV2</c>
        /// request with the same <c>ClientToken</c> and the same request parameters, Security
        /// Hub returns the <c>ExportJobId</c> of the original job instead of starting a new one.
        /// If you reuse a <c>ClientToken</c> with different request parameters, this operation
        /// returns a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartExportJobV2 service method.</param>
        /// <returns>The response from the StartExportJobV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartExportJobV2">REST API Reference for StartExportJobV2 Operation</seealso>
        public virtual StartExportJobV2Response StartExportJobV2(StartExportJobV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartExportJobV2ResponseUnmarshaller.Instance;

            return Invoke<StartExportJobV2Response>(request, options);
        }
#else
        internal virtual StartExportJobV2Response StartExportJobV2(StartExportJobV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartExportJobV2ResponseUnmarshaller.Instance;

            return Invoke<StartExportJobV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Starts an ad hoc export job that writes Security Hub findings to an Amazon Simple
        /// Storage Service (Amazon S3) bucket that you own. Because the export runs asynchronously,
        /// this operation returns only the <c>ExportJobId</c> of the new job; it doesn't wait
        /// for the export to finish. Use <c>GetExportJobV2</c> to poll the job, and <c>ListExportJobsV2</c>
        /// to view the export jobs in your account.
        /// 
        ///  
        /// <para>
        /// Security Hub allows only one export job in the <c>RUNNING</c> state per account at
        /// a time. If an export job is already running, this operation returns a <c>ServiceQuotaExceededException</c>.
        /// Wait for the running job to finish, or cancel it with <c>CancelExportJobV2</c>, before
        /// you start a new one.
        /// </para>
        ///  
        /// <para>
        /// Specify the destination bucket and Amazon Web Services Key Management Service (Amazon
        /// Web Services KMS) key in the <c>Destination</c> parameter, and the output format (<c>CSV</c>
        /// or <c>OCSF_JSON</c>), optional filters, and field selection in the <c>OutputConfiguration</c>
        /// parameter. Before you call this operation, you must grant Security Hub permission
        /// to write to your bucket and use your Amazon Web Services KMS key by adding the bucket
        /// policy and key policy statements shown in the Examples section.
        /// </para>
        ///  
        /// <para>
        /// Two identities use your Amazon Web Services KMS key, and each needs its own permission.
        /// Security Hub uses the key when it writes the export objects to your bucket. The IAM
        /// principal that calls <c>StartExportJobV2</c> must also have <c>kms:GenerateDataKey</c>
        /// and <c>kms:Decrypt</c> permissions on the key. The Examples section shows both grants.
        /// </para>
        ///  
        /// <para>
        /// A delegated administrator can use the optional <c>Scopes</c> parameter to export findings
        /// for specific organizations or organizational units (OUs).
        /// </para>
        ///  
        /// <para>
        /// To make the request idempotent, provide a <c>ClientToken</c>. If you retry a <c>StartExportJobV2</c>
        /// request with the same <c>ClientToken</c> and the same request parameters, Security
        /// Hub returns the <c>ExportJobId</c> of the original job instead of starting a new one.
        /// If you reuse a <c>ClientToken</c> with different request parameters, this operation
        /// returns a <c>ConflictException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartExportJobV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartExportJobV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationNotFoundException">
        /// The request failed because one or more organizations specified in the request don't
        /// exist or don't belong to the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.OrganizationalUnitNotFoundException">
        /// The request failed because one or more organizational units specified in the request
        /// don't exist within the caller's organization.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed the service quota limit.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartExportJobV2">REST API Reference for StartExportJobV2 Operation</seealso>
        public virtual Task<StartExportJobV2Response> StartExportJobV2Async(StartExportJobV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartExportJobV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartExportJobV2ResponseUnmarshaller.Instance;

            return InvokeAsync<StartExportJobV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts a provider deployment. Security Hub assumes the deployment invoker role, and
        /// then creates or updates an CloudFormation stack from the template of the provider.
        /// The deployment runs asynchronously. Use <c>GetProviderDeployment</c> to monitor the
        /// status.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can start a deployment if its status is <c>PENDING_DEPLOYMENT</c>, <c>DEPLOYED</c>,
        /// or <c>DEPLOY_FAILED</c>. Start a deployment that is <c>DEPLOYED</c> to run it again
        /// with the current provider parameters. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
        /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartProviderDeployment service method.</param>
        /// <returns>The response from the StartProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartProviderDeployment">REST API Reference for StartProviderDeployment Operation</seealso>
        public virtual StartProviderDeploymentResponse StartProviderDeployment(StartProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<StartProviderDeploymentResponse>(request, options);
        }
#else
        internal virtual StartProviderDeploymentResponse StartProviderDeployment(StartProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<StartProviderDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts a provider deployment. Security Hub assumes the deployment invoker role, and
        /// then creates or updates an CloudFormation stack from the template of the provider.
        /// The deployment runs asynchronously. Use <c>GetProviderDeployment</c> to monitor the
        /// status.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can start a deployment if its status is <c>PENDING_DEPLOYMENT</c>, <c>DEPLOYED</c>,
        /// or <c>DEPLOY_FAILED</c>. Start a deployment that is <c>DEPLOYED</c> to run it again
        /// with the current provider parameters. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html">Deploying
        /// Extended plan products with auto deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartProviderDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/StartProviderDeployment">REST API Reference for StartProviderDeployment Operation</seealso>
        public virtual Task<StartProviderDeploymentResponse> StartProviderDeploymentAsync(StartProviderDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartProviderDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<StartProviderDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds one or more tags to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds one or more tags to a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes one or more tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes one or more tags from a resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name and description of a custom action target in Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateActionTarget service method.</param>
        /// <returns>The response from the UpdateActionTarget service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateActionTarget">REST API Reference for UpdateActionTarget Operation</seealso>
        public virtual UpdateActionTargetResponse UpdateActionTarget(UpdateActionTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateActionTargetResponseUnmarshaller.Instance;

            return Invoke<UpdateActionTargetResponse>(request, options);
        }
#else
        internal virtual UpdateActionTargetResponse UpdateActionTarget(UpdateActionTargetRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateActionTargetResponseUnmarshaller.Instance;

            return Invoke<UpdateActionTargetResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the name and description of a custom action target in Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateActionTarget service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateActionTarget service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateActionTarget">REST API Reference for UpdateActionTarget Operation</seealso>
        public virtual Task<UpdateActionTargetResponse> UpdateActionTargetAsync(UpdateActionTargetRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateActionTargetRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateActionTargetResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateActionTargetResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Udpates the configuration for the Aggregator V2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAggregatorV2 service method.</param>
        /// <returns>The response from the UpdateAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateAggregatorV2">REST API Reference for UpdateAggregatorV2 Operation</seealso>
        public virtual UpdateAggregatorV2Response UpdateAggregatorV2(UpdateAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateAggregatorV2Response>(request, options);
        }
#else
        internal virtual UpdateAggregatorV2Response UpdateAggregatorV2(UpdateAggregatorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAggregatorV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateAggregatorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Udpates the configuration for the Aggregator V2.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAggregatorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAggregatorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateAggregatorV2">REST API Reference for UpdateAggregatorV2 Operation</seealso>
        public virtual Task<UpdateAggregatorV2Response> UpdateAggregatorV2Async(UpdateAggregatorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAggregatorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAggregatorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAggregatorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a V2 automation rule.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAutomationRuleV2 service method.</param>
        /// <returns>The response from the UpdateAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateAutomationRuleV2">REST API Reference for UpdateAutomationRuleV2 Operation</seealso>
        public virtual UpdateAutomationRuleV2Response UpdateAutomationRuleV2(UpdateAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateAutomationRuleV2Response>(request, options);
        }
#else
        internal virtual UpdateAutomationRuleV2Response UpdateAutomationRuleV2(UpdateAutomationRuleV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAutomationRuleV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateAutomationRuleV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Updates a V2 automation rule.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAutomationRuleV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAutomationRuleV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateAutomationRuleV2">REST API Reference for UpdateAutomationRuleV2 Operation</seealso>
        public virtual Task<UpdateAutomationRuleV2Response> UpdateAutomationRuleV2Async(UpdateAutomationRuleV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAutomationRuleV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAutomationRuleV2ResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAutomationRuleV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a configuration policy. Only the Security Hub CSPM delegated administrator
        /// can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConfigurationPolicy service method.</param>
        /// <returns>The response from the UpdateConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateConfigurationPolicy">REST API Reference for UpdateConfigurationPolicy Operation</seealso>
        public virtual UpdateConfigurationPolicyResponse UpdateConfigurationPolicy(UpdateConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<UpdateConfigurationPolicyResponse>(request, options);
        }
#else
        internal virtual UpdateConfigurationPolicyResponse UpdateConfigurationPolicy(UpdateConfigurationPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConfigurationPolicyResponseUnmarshaller.Instance;

            return Invoke<UpdateConfigurationPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a configuration policy. Only the Security Hub CSPM delegated administrator
        /// can invoke this operation from the home Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConfigurationPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateConfigurationPolicy service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateConfigurationPolicy">REST API Reference for UpdateConfigurationPolicy Operation</seealso>
        public virtual Task<UpdateConfigurationPolicyResponse> UpdateConfigurationPolicyAsync(UpdateConfigurationPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConfigurationPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConfigurationPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateConfigurationPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a CSPM connector's configuration, such as the scope or regions for the connected
        /// cloud provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnector service method.</param>
        /// <returns>The response from the UpdateConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateConnector">REST API Reference for UpdateConnector Operation</seealso>
        public virtual UpdateConnectorResponse UpdateConnector(UpdateConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectorResponseUnmarshaller.Instance;

            return Invoke<UpdateConnectorResponse>(request, options);
        }
#else
        internal virtual UpdateConnectorResponse UpdateConnector(UpdateConnectorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectorResponseUnmarshaller.Instance;

            return Invoke<UpdateConnectorResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a CSPM connector's configuration, such as the scope or regions for the connected
        /// cloud provider.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnector service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateConnector service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateConnector">REST API Reference for UpdateConnector Operation</seealso>
        public virtual Task<UpdateConnectorResponse> UpdateConnectorAsync(UpdateConnectorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectorResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateConnectorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants permission to update a connectorV2 based on its id and input parameters.
        /// 
        ///  
        /// <para>
        /// To update an Azure connector, the Security Hub Essentials plan must be enabled for
        /// your account. Otherwise, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnectorV2 service method.</param>
        /// <returns>The response from the UpdateConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateConnectorV2">REST API Reference for UpdateConnectorV2 Operation</seealso>
        public virtual UpdateConnectorV2Response UpdateConnectorV2(UpdateConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateConnectorV2Response>(request, options);
        }
#else
        internal virtual UpdateConnectorV2Response UpdateConnectorV2(UpdateConnectorV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectorV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateConnectorV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Grants permission to update a connectorV2 based on its id and input parameters.
        /// 
        ///  
        /// <para>
        /// To update an Azure connector, the Security Hub Essentials plan must be enabled for
        /// your account. Otherwise, this operation returns an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateConnectorV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateConnectorV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateConnectorV2">REST API Reference for UpdateConnectorV2 Operation</seealso>
        public virtual Task<UpdateConnectorV2Response> UpdateConnectorV2Async(UpdateConnectorV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateConnectorV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateConnectorV2ResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateConnectorV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Updates cross-Region aggregation settings. You can use this operation to update the
        /// Region linking mode and the list of included or excluded Amazon Web Services Regions.
        /// However, you can't use this operation to change the home Region.
        /// </para>
        ///  
        /// <para>
        /// You can invoke this operation from the current home Region only. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFindingAggregator service method.</param>
        /// <returns>The response from the UpdateFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateFindingAggregator">REST API Reference for UpdateFindingAggregator Operation</seealso>
        public virtual UpdateFindingAggregatorResponse UpdateFindingAggregator(UpdateFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<UpdateFindingAggregatorResponse>(request, options);
        }
#else
        internal virtual UpdateFindingAggregatorResponse UpdateFindingAggregator(UpdateFindingAggregatorRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFindingAggregatorResponseUnmarshaller.Instance;

            return Invoke<UpdateFindingAggregatorResponse>(request, options);
        }
#endif

        /// <summary>
        /// <note> 
        /// <para>
        /// The <i>aggregation Region</i> is now called the <i>home Region</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Updates cross-Region aggregation settings. You can use this operation to update the
        /// Region linking mode and the list of included or excluded Amazon Web Services Regions.
        /// However, you can't use this operation to change the home Region.
        /// </para>
        ///  
        /// <para>
        /// You can invoke this operation from the current home Region only. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFindingAggregator service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateFindingAggregator service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateFindingAggregator">REST API Reference for UpdateFindingAggregator Operation</seealso>
        public virtual Task<UpdateFindingAggregatorResponse> UpdateFindingAggregatorAsync(UpdateFindingAggregatorRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFindingAggregatorRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFindingAggregatorResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateFindingAggregatorResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// <c>UpdateFindings</c> is a deprecated operation. Instead of <c>UpdateFindings</c>,
        /// use the <c>BatchUpdateFindings</c> operation.
        /// 
        ///  
        /// <para>
        /// The <c>UpdateFindings</c> operation updates the <c>Note</c> and <c>RecordState</c>
        /// of the Security Hub CSPM aggregated findings that the filter attributes specify. Any
        /// member account that can view the finding can also see the update to the finding.
        /// </para>
        ///  
        /// <para>
        /// Finding updates made with <c>UpdateFindings</c> aren't persisted if the same finding
        /// is later updated by the finding provider through the <c>BatchImportFindings</c> operation.
        /// In addition, Security Hub CSPM doesn't record updates made with <c>UpdateFindings</c>
        /// in the finding history.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFindings service method.</param>
        /// <returns>The response from the UpdateFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateFindings">REST API Reference for UpdateFindings Operation</seealso>
        public virtual UpdateFindingsResponse UpdateFindings(UpdateFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFindingsResponseUnmarshaller.Instance;

            return Invoke<UpdateFindingsResponse>(request, options);
        }
#else
        internal virtual UpdateFindingsResponse UpdateFindings(UpdateFindingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFindingsResponseUnmarshaller.Instance;

            return Invoke<UpdateFindingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// <c>UpdateFindings</c> is a deprecated operation. Instead of <c>UpdateFindings</c>,
        /// use the <c>BatchUpdateFindings</c> operation.
        /// 
        ///  
        /// <para>
        /// The <c>UpdateFindings</c> operation updates the <c>Note</c> and <c>RecordState</c>
        /// of the Security Hub CSPM aggregated findings that the filter attributes specify. Any
        /// member account that can view the finding can also see the update to the finding.
        /// </para>
        ///  
        /// <para>
        /// Finding updates made with <c>UpdateFindings</c> aren't persisted if the same finding
        /// is later updated by the finding provider through the <c>BatchImportFindings</c> operation.
        /// In addition, Security Hub CSPM doesn't record updates made with <c>UpdateFindings</c>
        /// in the finding history.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateFindings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateFindings service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateFindings">REST API Reference for UpdateFindings Operation</seealso>
        public virtual Task<UpdateFindingsResponse> UpdateFindingsAsync(UpdateFindingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateFindingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateFindingsResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateFindingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the Security Hub CSPM insight identified by the specified insight ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateInsight service method.</param>
        /// <returns>The response from the UpdateInsight service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateInsight">REST API Reference for UpdateInsight Operation</seealso>
        public virtual UpdateInsightResponse UpdateInsight(UpdateInsightRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateInsightResponseUnmarshaller.Instance;

            return Invoke<UpdateInsightResponse>(request, options);
        }
#else
        internal virtual UpdateInsightResponse UpdateInsight(UpdateInsightRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateInsightResponseUnmarshaller.Instance;

            return Invoke<UpdateInsightResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the Security Hub CSPM insight identified by the specified insight ARN.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateInsight service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateInsight service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateInsight">REST API Reference for UpdateInsight Operation</seealso>
        public virtual Task<UpdateInsightResponse> UpdateInsightAsync(UpdateInsightRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateInsightRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateInsightResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateInsightResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the configuration of your organization in Security Hub CSPM. Only the Security
        /// Hub CSPM administrator account can invoke this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOrganizationConfiguration service method.</param>
        /// <returns>The response from the UpdateOrganizationConfiguration service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateOrganizationConfiguration">REST API Reference for UpdateOrganizationConfiguration Operation</seealso>
        public virtual UpdateOrganizationConfigurationResponse UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateOrganizationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateOrganizationConfigurationResponseUnmarshaller.Instance;

            return Invoke<UpdateOrganizationConfigurationResponse>(request, options);
        }
#else
        internal virtual UpdateOrganizationConfigurationResponse UpdateOrganizationConfiguration(UpdateOrganizationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateOrganizationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateOrganizationConfigurationResponseUnmarshaller.Instance;

            return Invoke<UpdateOrganizationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the configuration of your organization in Security Hub CSPM. Only the Security
        /// Hub CSPM administrator account can invoke this operation.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateOrganizationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateOrganizationConfiguration service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceConflictException">
        /// The resource specified in the request conflicts with an existing resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateOrganizationConfiguration">REST API Reference for UpdateOrganizationConfiguration Operation</seealso>
        public virtual Task<UpdateOrganizationConfigurationResponse> UpdateOrganizationConfigurationAsync(UpdateOrganizationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateOrganizationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateOrganizationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateOrganizationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a provider deployment. Specify only the parameters that you want to change.
        /// The update doesn't change the resources in your accounts. The changes apply the next
        /// time the deployment starts, when you call <c>StartProviderDeployment</c> or when Security
        /// Hub starts it automatically.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can't update a deployment if its status is <c>CAPABILITY_PROVISIONING_IN_PROGRESS</c>,
        /// <c>DEPLOYING</c>, <c>DELETING</c>, or <c>DELETE_FAILED</c>. For more information,
        /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-update.html#securityhub-v2-extended-plan-deployment-setup-update">Updating
        /// a deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProviderDeployment service method.</param>
        /// <returns>The response from the UpdateProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateProviderDeployment">REST API Reference for UpdateProviderDeployment Operation</seealso>
        public virtual UpdateProviderDeploymentResponse UpdateProviderDeployment(UpdateProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<UpdateProviderDeploymentResponse>(request, options);
        }
#else
        internal virtual UpdateProviderDeploymentResponse UpdateProviderDeployment(UpdateProviderDeploymentRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProviderDeploymentResponseUnmarshaller.Instance;

            return Invoke<UpdateProviderDeploymentResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a provider deployment. Specify only the parameters that you want to change.
        /// The update doesn't change the resources in your accounts. The changes apply the next
        /// time the deployment starts, when you call <c>StartProviderDeployment</c> or when Security
        /// Hub starts it automatically.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can't update a deployment if its status is <c>CAPABILITY_PROVISIONING_IN_PROGRESS</c>,
        /// <c>DEPLOYING</c>, <c>DELETING</c>, or <c>DELETE_FAILED</c>. For more information,
        /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-update.html#securityhub-v2-extended-plan-deployment-setup-update">Updating
        /// a deployment</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProviderDeployment service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProviderDeployment service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateProviderDeployment">REST API Reference for UpdateProviderDeployment Operation</seealso>
        public virtual Task<UpdateProviderDeploymentResponse> UpdateProviderDeploymentAsync(UpdateProviderDeploymentRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProviderDeploymentRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProviderDeploymentResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProviderDeploymentResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a provider tenant. Use this operation to change the key that Security Hub
        /// uses to encrypt your tenant data, or to try again after the tenant status is <c>PROVIDER_PROVISIONING_FAILED</c>.
        /// You can't change the tenant data.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can update a tenant only if its status is <c>PROVIDER_PROVISIONING_COMPLETED</c> or
        /// <c>PROVIDER_PROVISIONING_FAILED</c>. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html">Encryption
        /// at rest for Extended plan tenant data</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// If the customer managed key that currently encrypts the tenant data is disabled, scheduled
        /// for deletion, or deleted, this operation returns a <c>ConflictException</c>. For how
        /// to restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
        /// availability</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProviderTenant service method.</param>
        /// <returns>The response from the UpdateProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateProviderTenant">REST API Reference for UpdateProviderTenant Operation</seealso>
        public virtual UpdateProviderTenantResponse UpdateProviderTenant(UpdateProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProviderTenantResponseUnmarshaller.Instance;

            return Invoke<UpdateProviderTenantResponse>(request, options);
        }
#else
        internal virtual UpdateProviderTenantResponse UpdateProviderTenant(UpdateProviderTenantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProviderTenantResponseUnmarshaller.Instance;

            return Invoke<UpdateProviderTenantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a provider tenant. Use this operation to change the key that Security Hub
        /// uses to encrypt your tenant data, or to try again after the tenant status is <c>PROVIDER_PROVISIONING_FAILED</c>.
        /// You can't change the tenant data.
        /// 
        ///  
        /// <para>
        /// Only the Security Hub delegated administrator account can call this operation. You
        /// can update a tenant only if its status is <c>PROVIDER_PROVISIONING_COMPLETED</c> or
        /// <c>PROVIDER_PROVISIONING_FAILED</c>. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html">Encryption
        /// at rest for Extended plan tenant data</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// If the customer managed key that currently encrypts the tenant data is disabled, scheduled
        /// for deletion, or deleted, this operation returns a <c>ConflictException</c>. For how
        /// to restore access, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-key-policy.html#securityhub-v2-extended-plan-deployment-key-policy-availability">Key
        /// availability</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateProviderTenant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateProviderTenant service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateProviderTenant">REST API Reference for UpdateProviderTenant Operation</seealso>
        public virtual Task<UpdateProviderTenantResponse> UpdateProviderTenantAsync(UpdateProviderTenantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateProviderTenantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateProviderTenantResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateProviderTenantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the properties of a security control.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSecurityControl service method.</param>
        /// <returns>The response from the UpdateSecurityControl service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceInUseException">
        /// The request was rejected because it conflicts with the resource's availability. For
        /// example, you tried to update a security control that's currently in the <c>UPDATING</c>
        /// state.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateSecurityControl">REST API Reference for UpdateSecurityControl Operation</seealso>
        public virtual UpdateSecurityControlResponse UpdateSecurityControl(UpdateSecurityControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityControlResponseUnmarshaller.Instance;

            return Invoke<UpdateSecurityControlResponse>(request, options);
        }
#else
        internal virtual UpdateSecurityControlResponse UpdateSecurityControl(UpdateSecurityControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityControlResponseUnmarshaller.Instance;

            return Invoke<UpdateSecurityControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the properties of a security control.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSecurityControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSecurityControl service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceInUseException">
        /// The request was rejected because it conflicts with the resource's availability. For
        /// example, you tried to update a security control that's currently in the <c>UPDATING</c>
        /// state.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateSecurityControl">REST API Reference for UpdateSecurityControl Operation</seealso>
        public virtual Task<UpdateSecurityControlResponse> UpdateSecurityControlAsync(UpdateSecurityControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityControlResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSecurityControlResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates configuration options for Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSecurityHubConfiguration service method.</param>
        /// <returns>The response from the UpdateSecurityHubConfiguration service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateSecurityHubConfiguration">REST API Reference for UpdateSecurityHubConfiguration Operation</seealso>
        public virtual UpdateSecurityHubConfigurationResponse UpdateSecurityHubConfiguration(UpdateSecurityHubConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityHubConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityHubConfigurationResponseUnmarshaller.Instance;

            return Invoke<UpdateSecurityHubConfigurationResponse>(request, options);
        }
#else
        internal virtual UpdateSecurityHubConfigurationResponse UpdateSecurityHubConfiguration(UpdateSecurityHubConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityHubConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityHubConfigurationResponseUnmarshaller.Instance;

            return Invoke<UpdateSecurityHubConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates configuration options for Security Hub CSPM.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSecurityHubConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSecurityHubConfiguration service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.LimitExceededException">
        /// The request was rejected because it attempted to create resources beyond the current
        /// Amazon Web Services account or throttling limits. The error code describes the limit
        /// exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateSecurityHubConfiguration">REST API Reference for UpdateSecurityHubConfiguration Operation</seealso>
        public virtual Task<UpdateSecurityHubConfigurationResponse> UpdateSecurityHubConfigurationAsync(UpdateSecurityHubConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityHubConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityHubConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSecurityHubConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Changes the Security Hub plan for your account in the current Amazon Web Services
        /// Region. To change the plan, you must first enable Security Hub by calling <c>EnableSecurityHubV2</c>.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent: if the account already uses the plan that you specify,
        /// no change is made. If another request changes the plan at the same time, the request
        /// fails with a <c>ConflictException</c>, and you can retry it. After a successful request,
        /// <c>DescribeSecurityHubV2</c> can take a short time to return the new plan.
        /// </para>
        ///  
        /// <para>
        /// If an organization policy sets a plan for your account in the current Amazon Web Services
        /// Region, you must specify that same plan. To use a different plan, update the organization
        /// policy.
        /// </para>
        ///  
        /// <para>
        /// Some opt-in features, such as <c>NETWORK_SCANNING</c>, are available only with the
        /// <c>SECURITYHUB_ESSENTIALS</c> plan. When you change the plan to <c>SECURITYHUB</c>,
        /// Security Hub disables these features first, which requires permission to call the
        /// <c>DisableSecurityHubFeatureV2</c> operation; if a feature can't be disabled, for
        /// example because an organization policy manages it, the request fails with a <c>ConflictException</c>
        /// and the plan doesn't change.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSecurityHubV2 service method.</param>
        /// <returns>The response from the UpdateSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateSecurityHubV2">REST API Reference for UpdateSecurityHubV2 Operation</seealso>
        public virtual UpdateSecurityHubV2Response UpdateSecurityHubV2(UpdateSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateSecurityHubV2Response>(request, options);
        }
#else
        internal virtual UpdateSecurityHubV2Response UpdateSecurityHubV2(UpdateSecurityHubV2Request request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityHubV2ResponseUnmarshaller.Instance;

            return Invoke<UpdateSecurityHubV2Response>(request, options);
        }
#endif

        /// <summary>
        /// Changes the Security Hub plan for your account in the current Amazon Web Services
        /// Region. To change the plan, you must first enable Security Hub by calling <c>EnableSecurityHubV2</c>.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent: if the account already uses the plan that you specify,
        /// no change is made. If another request changes the plan at the same time, the request
        /// fails with a <c>ConflictException</c>, and you can retry it. After a successful request,
        /// <c>DescribeSecurityHubV2</c> can take a short time to return the new plan.
        /// </para>
        ///  
        /// <para>
        /// If an organization policy sets a plan for your account in the current Amazon Web Services
        /// Region, you must specify that same plan. To use a different plan, update the organization
        /// policy.
        /// </para>
        ///  
        /// <para>
        /// Some opt-in features, such as <c>NETWORK_SCANNING</c>, are available only with the
        /// <c>SECURITYHUB_ESSENTIALS</c> plan. When you change the plan to <c>SECURITYHUB</c>,
        /// Security Hub disables these features first, which requires permission to call the
        /// <c>DisableSecurityHubFeatureV2</c> operation; if a feature can't be disabled, for
        /// example because an organization policy manages it, the request fails with a <c>ConflictException</c>
        /// and the plan doesn't change.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSecurityHubV2 service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSecurityHubV2 service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ConflictException">
        /// The request causes conflict with the current state of the service resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalServerException">
        /// The request has failed due to an internal failure of the service.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ThrottlingException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ValidationException">
        /// The request has failed validation because it's missing required fields or has invalid
        /// inputs.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateSecurityHubV2">REST API Reference for UpdateSecurityHubV2 Operation</seealso>
        public virtual Task<UpdateSecurityHubV2Response> UpdateSecurityHubV2Async(UpdateSecurityHubV2Request request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSecurityHubV2RequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSecurityHubV2ResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSecurityHubV2Response>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Used to control whether an individual security standard control is enabled or disabled.
        /// 
        ///  
        /// <para>
        /// Calls to this operation return a <c>RESOURCE_NOT_FOUND_EXCEPTION</c> error when the
        /// standard subscription for the control has <c>StandardsControlsUpdatable</c> value
        /// <c>NOT_READY_FOR_UPDATES</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateStandardsControl service method.</param>
        /// <returns>The response from the UpdateStandardsControl service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateStandardsControl">REST API Reference for UpdateStandardsControl Operation</seealso>
        public virtual UpdateStandardsControlResponse UpdateStandardsControl(UpdateStandardsControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateStandardsControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateStandardsControlResponseUnmarshaller.Instance;

            return Invoke<UpdateStandardsControlResponse>(request, options);
        }
#else
        internal virtual UpdateStandardsControlResponse UpdateStandardsControl(UpdateStandardsControlRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateStandardsControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateStandardsControlResponseUnmarshaller.Instance;

            return Invoke<UpdateStandardsControlResponse>(request, options);
        }
#endif

        /// <summary>
        /// Used to control whether an individual security standard control is enabled or disabled.
        /// 
        ///  
        /// <para>
        /// Calls to this operation return a <c>RESOURCE_NOT_FOUND_EXCEPTION</c> error when the
        /// standard subscription for the control has <c>StandardsControlsUpdatable</c> value
        /// <c>NOT_READY_FOR_UPDATES</c>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateStandardsControl service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateStandardsControl service method, as returned by SecurityHub.</returns>
        /// <exception cref="Amazon.SecurityHub.Model.AccessDeniedException">
        /// You don't have permission to perform the action specified in the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InternalException">
        /// Internal server error.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidAccessException">
        /// The account doesn't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.InvalidInputException">
        /// The request was rejected because you supplied an invalid or out-of-range value for
        /// an input parameter.
        /// </exception>
        /// <exception cref="Amazon.SecurityHub.Model.ResourceNotFoundException">
        /// The request was rejected because we can't find the specified resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/securityhub-2018-10-26/UpdateStandardsControl">REST API Reference for UpdateStandardsControl Operation</seealso>
        public virtual Task<UpdateStandardsControlResponse> UpdateStandardsControlAsync(UpdateStandardsControlRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateStandardsControlRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateStandardsControlResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateStandardsControlResponse>(request, options, cancellationToken);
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
