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
using Amazon.SecurityToken.Model;
using Amazon.SecurityToken.Model.Internal.MarshallTransformations;
using Amazon.SecurityToken.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.SecurityToken
{
    /// <summary>
    /// <para>Implementation for accessing SecurityTokenService</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Security Token Service 
    /// <para>
    /// Amazon Web Services provides Security Token Service (STS) as a web service that enables
    /// you to request temporary, limited-privilege credentials for users. This guide describes
    /// the STS API. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp.html">Temporary
    /// Security Credentials</a> in the <i>IAM User Guide</i>.
    /// </para>
    ///  <note> 
    /// <para>
    /// As an alternative to using the API, you can use one of the Amazon Web Services SDKs,
    /// which consist of libraries and sample code for various programming languages and platforms
    /// such as Java, Ruby, .NET, iOS, Android, and others. The SDKs provide a convenient
    /// way to create programmatic access to STS. For example, the SDKs can cryptographically
    /// sign requests, manage errors, and retry requests automatically. For information about
    /// the Amazon Web Services SDKs, see <a href="http://aws.amazon.com/tools/">Tools to
    /// Build on Amazon Web Services</a>.
    /// </para>
    ///  </note> 
    /// <para>
    /// For information about setting up signatures and authorization through the API, see
    /// <a href="https://docs.aws.amazon.com/general/latest/gr/signing_aws_api_requests.html">Signing
    /// Amazon Web Services API Requests</a> in the <i>Amazon Web Services General Reference</i>.
    /// For general information about the Query API, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/IAM_UsingQueryAPI.html">Making
    /// Query Requests</a> in the <i>IAM User Guide</i>. For information about using security
    /// tokens with other Amazon Web Services products, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_aws-services-that-work-with-iam.html">Amazon
    /// Web Services Services That Work with IAM</a> in the <i>IAM User Guide</i>.
    /// </para>
    ///  
    /// <para>
    /// For information about STS endpoints, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_region-endpoints.html">STS
    /// Regions and endpoints</a> in the <i>IAM User Guide</i>. For information about logging
    /// STS API calls, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/cloudtrail-integration.html">Logging
    /// IAM and STS API calls with CloudTrail</a> in the <i>IAM User Guide</i>.
    /// </para>
    /// </summary>
    public partial class AmazonSecurityTokenServiceClient : AmazonServiceClient, IAmazonSecurityTokenService
    {
        private static IServiceMetadata serviceMetadata = new AmazonSecurityTokenServiceMetadata();
        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with the credentials loaded from the application's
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
        public AmazonSecurityTokenServiceClient() : base(new AmazonSecurityTokenServiceConfig()) { }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with the credentials loaded from the application's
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
        public AmazonSecurityTokenServiceClient(RegionEndpoint region) : base(new AmazonSecurityTokenServiceConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonSecurityTokenServiceClient Configuration Object</param>
        public AmazonSecurityTokenServiceClient(AmazonSecurityTokenServiceConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonSecurityTokenServiceClient(AWSCredentials credentials)
            : this(credentials, new AmazonSecurityTokenServiceConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonSecurityTokenServiceClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonSecurityTokenServiceConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Credentials and an
        /// AmazonSecurityTokenServiceClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonSecurityTokenServiceClient Configuration Object</param>
        public AmazonSecurityTokenServiceClient(AWSCredentials credentials, AmazonSecurityTokenServiceConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonSecurityTokenServiceClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonSecurityTokenServiceConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonSecurityTokenServiceClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonSecurityTokenServiceConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonSecurityTokenServiceClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonSecurityTokenServiceClient Configuration Object</param>
        public AmazonSecurityTokenServiceClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonSecurityTokenServiceConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonSecurityTokenServiceClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonSecurityTokenServiceConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonSecurityTokenServiceClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonSecurityTokenServiceConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonSecurityTokenServiceClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonSecurityTokenServiceClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonSecurityTokenServiceClient Configuration Object</param>
        public AmazonSecurityTokenServiceClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonSecurityTokenServiceConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, clientConfig)
        {
        }

        /// <summary>
        /// Customizes the runtime pipeline.
        /// </summary>
        /// <param name="pipeline">Runtime pipeline for the current client.</param>
        protected override void CustomizeRuntimePipeline(RuntimePipeline pipeline)
        {
            if (this.Config.RetryMode == RequestRetryMode.Standard)
            {
                pipeline.ReplaceHandler<Amazon.Runtime.Internal.RetryHandler>(new Amazon.Runtime.Internal.RetryHandler(new SecurityTokenServiceStandardRetryPolicy(this.Config)));
            }
            if (this.Config.RetryMode == RequestRetryMode.Adaptive)
            {
                pipeline.ReplaceHandler<Amazon.Runtime.Internal.RetryHandler>(new Amazon.Runtime.Internal.RetryHandler(new SecurityTokenServiceAdaptiveRetryPolicy(this.Config)));
            }
            pipeline.RemoveHandler<Amazon.Runtime.Internal.EndpointResolver>();
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonSecurityTokenServiceEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonSecurityTokenServiceAuthSchemeHandler());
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
        /// Returns a set of temporary security credentials that you can use to access Amazon
        /// Web Services resources. These temporary credentials consist of an access key ID, a
        /// secret access key, and a security token. Typically, you use <c>AssumeRole</c> within
        /// your account or for cross-account access. For a comparison of <c>AssumeRole</c> with
        /// other API operations that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>AssumeRole</c> can be used to make
        /// API calls to any Amazon Web Services service with the following exception: You cannot
        /// call the Amazon Web Services STS <c>GetFederationToken</c> or <c>GetSessionToken</c>
        /// API operations.
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass inline or managed session policies to this operation. You
        /// can pass a single JSON policy document to use as an inline session policy. You can
        /// also specify up to 10 managed policy Amazon Resource Names (ARNs) to use as managed
        /// session policies. The plaintext that you use for both inline and managed session policies
        /// can't exceed 2,048 characters. Passing policies to this operation returns new temporary
        /// credentials. The resulting session's permissions are the intersection of the role's
        /// identity-based policy and the session policies. You can use the role's temporary credentials
        /// in subsequent Amazon Web Services API calls to access resources in the account that
        /// owns the role. You cannot use session policies to grant more permissions than those
        /// allowed by the identity-based policy of the role that is being assumed. For more information,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// When you create a role, you create two policies: a role trust policy that specifies
        /// <i>who</i> can assume the role, and a permissions policy that specifies <i>what</i>
        /// can be done with the role. You specify the trusted principal that is allowed to assume
        /// the role in the role trust policy.
        /// </para>
        ///  
        /// <para>
        /// To assume a role from a different account, your Amazon Web Services account must be
        /// trusted by the role. The trust relationship is defined in the role's trust policy
        /// when the role is created. That trust policy states which accounts are allowed to delegate
        /// that access to users in the account. 
        /// </para>
        ///  
        /// <para>
        /// A user who wants to access a role in a different account must also have permissions
        /// that are delegated from the account administrator. The administrator must attach a
        /// policy that allows the user to call <c>AssumeRole</c> for the ARN of the role in the
        /// other account.
        /// </para>
        ///  
        /// <para>
        /// To allow a user to assume a role in the same account, you can do either of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Attach a policy to the user that allows the user to call <c>AssumeRole</c> (as long
        /// as the role's trust policy trusts the account).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Add the user as a principal directly in the role's trust policy.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can do either because the role’s trust policy acts as an IAM resource-based policy.
        /// When a resource-based policy grants access to a principal in the same account, no
        /// additional identity-based policy is required. For more information about trust policies
        /// and resource-based policies, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html">IAM
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass tag key-value pairs to your session. These tags are called
        /// session tags. For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can set the session tags as transitive. Transitive tags persist during role chaining.
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_role-chaining">Chaining
        /// Roles with Session Tags</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Using MFA with AssumeRole</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can include multi-factor authentication (MFA) information when you
        /// call <c>AssumeRole</c>. This is useful for cross-account scenarios to ensure that
        /// the user that assumes the role has been authenticated with an Amazon Web Services
        /// MFA device. In that scenario, the trust policy of the role being assumed includes
        /// a condition that tests for MFA authentication. If the caller does not include valid
        /// MFA information, the request to assume the role is denied. The condition in a trust
        /// policy that tests for MFA authentication might look like the following example.
        /// </para>
        ///  
        /// <para>
        ///  <c>"Condition": {"Bool": {"aws:MultiFactorAuthPresent": true}}</c> 
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/MFAProtectedAPI.html">Configuring
        /// MFA-Protected API Access</a> in the <i>IAM User Guide</i> guide.
        /// </para>
        ///  
        /// <para>
        /// To use MFA with <c>AssumeRole</c>, you pass values for the <c>SerialNumber</c> and
        /// <c>TokenCode</c> parameters. The <c>SerialNumber</c> value identifies the user's hardware
        /// or virtual MFA device. The <c>TokenCode</c> is the time-based one-time password (TOTP)
        /// that the MFA device produces. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRole service method.</param>
        /// <returns>The response from the AssumeRole service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidContextAssertionException">
        /// The request was rejected because the context assertion that was provided is invalid.
        /// This can happen if the context assertion supplied in the <c>ProvidedContexts</c> parameter
        /// is malformed, has expired, or does not match a trusted context provider.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRole">REST API Reference for AssumeRole Operation</seealso>
        public virtual AssumeRoleResponse AssumeRole(AssumeRoleRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleResponseUnmarshaller.Instance;

            return Invoke<AssumeRoleResponse>(request, options);
        }
#else
        internal virtual AssumeRoleResponse AssumeRole(AssumeRoleRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleResponseUnmarshaller.Instance;

            return Invoke<AssumeRoleResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of temporary security credentials that you can use to access Amazon
        /// Web Services resources. These temporary credentials consist of an access key ID, a
        /// secret access key, and a security token. Typically, you use <c>AssumeRole</c> within
        /// your account or for cross-account access. For a comparison of <c>AssumeRole</c> with
        /// other API operations that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>AssumeRole</c> can be used to make
        /// API calls to any Amazon Web Services service with the following exception: You cannot
        /// call the Amazon Web Services STS <c>GetFederationToken</c> or <c>GetSessionToken</c>
        /// API operations.
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass inline or managed session policies to this operation. You
        /// can pass a single JSON policy document to use as an inline session policy. You can
        /// also specify up to 10 managed policy Amazon Resource Names (ARNs) to use as managed
        /// session policies. The plaintext that you use for both inline and managed session policies
        /// can't exceed 2,048 characters. Passing policies to this operation returns new temporary
        /// credentials. The resulting session's permissions are the intersection of the role's
        /// identity-based policy and the session policies. You can use the role's temporary credentials
        /// in subsequent Amazon Web Services API calls to access resources in the account that
        /// owns the role. You cannot use session policies to grant more permissions than those
        /// allowed by the identity-based policy of the role that is being assumed. For more information,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// When you create a role, you create two policies: a role trust policy that specifies
        /// <i>who</i> can assume the role, and a permissions policy that specifies <i>what</i>
        /// can be done with the role. You specify the trusted principal that is allowed to assume
        /// the role in the role trust policy.
        /// </para>
        ///  
        /// <para>
        /// To assume a role from a different account, your Amazon Web Services account must be
        /// trusted by the role. The trust relationship is defined in the role's trust policy
        /// when the role is created. That trust policy states which accounts are allowed to delegate
        /// that access to users in the account. 
        /// </para>
        ///  
        /// <para>
        /// A user who wants to access a role in a different account must also have permissions
        /// that are delegated from the account administrator. The administrator must attach a
        /// policy that allows the user to call <c>AssumeRole</c> for the ARN of the role in the
        /// other account.
        /// </para>
        ///  
        /// <para>
        /// To allow a user to assume a role in the same account, you can do either of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Attach a policy to the user that allows the user to call <c>AssumeRole</c> (as long
        /// as the role's trust policy trusts the account).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Add the user as a principal directly in the role's trust policy.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can do either because the role’s trust policy acts as an IAM resource-based policy.
        /// When a resource-based policy grants access to a principal in the same account, no
        /// additional identity-based policy is required. For more information about trust policies
        /// and resource-based policies, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html">IAM
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass tag key-value pairs to your session. These tags are called
        /// session tags. For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can set the session tags as transitive. Transitive tags persist during role chaining.
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_role-chaining">Chaining
        /// Roles with Session Tags</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Using MFA with AssumeRole</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can include multi-factor authentication (MFA) information when you
        /// call <c>AssumeRole</c>. This is useful for cross-account scenarios to ensure that
        /// the user that assumes the role has been authenticated with an Amazon Web Services
        /// MFA device. In that scenario, the trust policy of the role being assumed includes
        /// a condition that tests for MFA authentication. If the caller does not include valid
        /// MFA information, the request to assume the role is denied. The condition in a trust
        /// policy that tests for MFA authentication might look like the following example.
        /// </para>
        ///  
        /// <para>
        ///  <c>"Condition": {"Bool": {"aws:MultiFactorAuthPresent": true}}</c> 
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/MFAProtectedAPI.html">Configuring
        /// MFA-Protected API Access</a> in the <i>IAM User Guide</i> guide.
        /// </para>
        ///  
        /// <para>
        /// To use MFA with <c>AssumeRole</c>, you pass values for the <c>SerialNumber</c> and
        /// <c>TokenCode</c> parameters. The <c>SerialNumber</c> value identifies the user's hardware
        /// or virtual MFA device. The <c>TokenCode</c> is the time-based one-time password (TOTP)
        /// that the MFA device produces. 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRole service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssumeRole service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidContextAssertionException">
        /// The request was rejected because the context assertion that was provided is invalid.
        /// This can happen if the context assertion supplied in the <c>ProvidedContexts</c> parameter
        /// is malformed, has expired, or does not match a trusted context provider.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRole">REST API Reference for AssumeRole Operation</seealso>
        public virtual Task<AssumeRoleResponse> AssumeRoleAsync(AssumeRoleRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleResponseUnmarshaller.Instance;

            return InvokeAsync<AssumeRoleResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of temporary security credentials for users who have been authenticated
        /// via a SAML authentication response. This operation provides a mechanism for tying
        /// an enterprise identity store or directory to role-based Amazon Web Services access
        /// without user-specific credentials or configuration. For a comparison of <c>AssumeRoleWithSAML</c>
        /// with the other API operations that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// The temporary security credentials returned by this operation consist of an access
        /// key ID, a secret access key, and a security token. Applications can use these temporary
        /// security credentials to sign calls to Amazon Web Services services.
        /// </para>
        ///  <note> 
        /// <para>
        /// AssumeRoleWithSAML will not work on IAM Identity Center managed roles. These roles'
        /// names start with <c>AWSReservedSSO_</c>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// By default, the temporary security credentials created by <c>AssumeRoleWithSAML</c>
        /// last for one hour. However, you can use the optional <c>DurationSeconds</c> parameter
        /// to specify the duration of your session. Your role session lasts for the duration
        /// that you specify, or until the time specified in the SAML authentication response's
        /// <c>SessionNotOnOrAfter</c> value, whichever is shorter. You can provide a <c>DurationSeconds</c>
        /// value from 900 seconds (15 minutes) up to the maximum session duration setting for
        /// the role. This setting can have a value from 1 hour to 12 hours. To learn how to view
        /// the maximum value for your role, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html#id_roles_use_view-role-max-session">View
        /// the Maximum Session Duration Setting for a Role</a> in the <i>IAM User Guide</i>.
        /// The maximum session duration limit applies when you use the <c>AssumeRole*</c> API
        /// operations or the <c>assume-role*</c> CLI commands. However the limit does not apply
        /// when you use those operations to create a console URL. For more information, see <a
        /// href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html">Using IAM
        /// Roles</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_terms-and-concepts.html#iam-term-role-chaining">Role
        /// chaining</a> limits your CLI or Amazon Web Services API role session to a maximum
        /// of one hour. When you use the <c>AssumeRole</c> API operation to assume a role, you
        /// can specify the duration of your role session with the <c>DurationSeconds</c> parameter.
        /// You can specify a parameter value of up to 43200 seconds (12 hours), depending on
        /// the maximum session duration setting for your role. However, if you assume a role
        /// using role chaining and provide a <c>DurationSeconds</c> parameter value greater than
        /// one hour, the operation fails.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>AssumeRoleWithSAML</c> can be used
        /// to make API calls to any Amazon Web Services service with the following exception:
        /// you cannot call the STS <c>GetFederationToken</c> or <c>GetSessionToken</c> API operations.
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass inline or managed <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">session
        /// policies</a> to this operation. You can pass a single JSON policy document to use
        /// as an inline session policy. You can also specify up to 10 managed policy Amazon Resource
        /// Names (ARNs) to use as managed session policies. The plaintext that you use for both
        /// inline and managed session policies can't exceed 2,048 characters. Passing policies
        /// to this operation returns new temporary credentials. The resulting session's permissions
        /// are the intersection of the role's identity-based policy and the session policies.
        /// You can use the role's temporary credentials in subsequent Amazon Web Services API
        /// calls to access resources in the account that owns the role. You cannot use session
        /// policies to grant more permissions than those allowed by the identity-based policy
        /// of the role that is being assumed. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Calling <c>AssumeRoleWithSAML</c> does not require the use of Amazon Web Services
        /// security credentials. The identity of the caller is validated by using keys in the
        /// metadata document that is uploaded for the SAML provider entity for your identity
        /// provider. 
        /// </para>
        ///  <important> 
        /// <para>
        /// Calling <c>AssumeRoleWithSAML</c> can result in an entry in your CloudTrail logs.
        /// The entry includes the value in the <c>NameID</c> element of the SAML assertion. We
        /// recommend that you use a <c>NameIDType</c> that is not associated with any personally
        /// identifiable information (PII). For example, you could instead use the persistent
        /// identifier (<c>urn:oasis:names:tc:SAML:2.0:nameid-format:persistent</c>).
        /// </para>
        ///  </important> 
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can configure your IdP to pass attributes into your SAML assertion
        /// as session tags. Each session tag consists of a key name and an associated value.
        /// For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass up to 50 session tags. The plaintext session tag keys can’t exceed 128
        /// characters and the values can’t exceed 256 characters. For these and additional limits,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-limits.html#reference_iam-limits-entity-length">IAM
        /// and STS Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass a session tag with the same key as a tag that is attached to the role.
        /// When you do, session tags override the role's tags with the same key.
        /// </para>
        ///  
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can set the session tags as transitive. Transitive tags persist during role chaining.
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_role-chaining">Chaining
        /// Roles with Session Tags</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>SAML Configuration</b> 
        /// </para>
        ///  
        /// <para>
        /// Before your application can call <c>AssumeRoleWithSAML</c>, you must configure your
        /// SAML identity provider (IdP) to issue the claims required by Amazon Web Services.
        /// Additionally, you must use Identity and Access Management (IAM) to create a SAML provider
        /// entity in your Amazon Web Services account that represents your identity provider.
        /// You must also create an IAM role that specifies this SAML provider in its trust policy.
        /// 
        /// </para>
        ///  
        /// <para>
        /// For more information, see the following resources:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_saml.html">About
        /// SAML 2.0-based Federation</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_create_saml.html">Creating
        /// SAML Identity Providers</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_create_saml_relying-party.html">Configuring
        /// a Relying Party and Claims</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_create_for-idp_saml.html">Creating
        /// a Role for SAML 2.0 Federation</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRoleWithSAML service method.</param>
        /// <returns>The response from the AssumeRoleWithSAML service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.IDPRejectedClaimException">
        /// The identity provider (IdP) reported that authentication failed. This might be because
        /// the claim is invalid.
        /// 
        ///  
        /// <para>
        /// If this error is returned for the <c>AssumeRoleWithWebIdentity</c> operation, it can
        /// also mean that the claim has expired or has been explicitly revoked. 
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidIdentityTokenException">
        /// The web identity token that was passed could not be validated by Amazon Web Services.
        /// Get a new identity token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRoleWithSAML">REST API Reference for AssumeRoleWithSAML Operation</seealso>
        public virtual AssumeRoleWithSAMLResponse AssumeRoleWithSAML(AssumeRoleWithSAMLRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleWithSAMLRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleWithSAMLResponseUnmarshaller.Instance;

            return Invoke<AssumeRoleWithSAMLResponse>(request, options);
        }
#else
        internal virtual AssumeRoleWithSAMLResponse AssumeRoleWithSAML(AssumeRoleWithSAMLRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleWithSAMLRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleWithSAMLResponseUnmarshaller.Instance;

            return Invoke<AssumeRoleWithSAMLResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of temporary security credentials for users who have been authenticated
        /// via a SAML authentication response. This operation provides a mechanism for tying
        /// an enterprise identity store or directory to role-based Amazon Web Services access
        /// without user-specific credentials or configuration. For a comparison of <c>AssumeRoleWithSAML</c>
        /// with the other API operations that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// The temporary security credentials returned by this operation consist of an access
        /// key ID, a secret access key, and a security token. Applications can use these temporary
        /// security credentials to sign calls to Amazon Web Services services.
        /// </para>
        ///  <note> 
        /// <para>
        /// AssumeRoleWithSAML will not work on IAM Identity Center managed roles. These roles'
        /// names start with <c>AWSReservedSSO_</c>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// By default, the temporary security credentials created by <c>AssumeRoleWithSAML</c>
        /// last for one hour. However, you can use the optional <c>DurationSeconds</c> parameter
        /// to specify the duration of your session. Your role session lasts for the duration
        /// that you specify, or until the time specified in the SAML authentication response's
        /// <c>SessionNotOnOrAfter</c> value, whichever is shorter. You can provide a <c>DurationSeconds</c>
        /// value from 900 seconds (15 minutes) up to the maximum session duration setting for
        /// the role. This setting can have a value from 1 hour to 12 hours. To learn how to view
        /// the maximum value for your role, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html#id_roles_use_view-role-max-session">View
        /// the Maximum Session Duration Setting for a Role</a> in the <i>IAM User Guide</i>.
        /// The maximum session duration limit applies when you use the <c>AssumeRole*</c> API
        /// operations or the <c>assume-role*</c> CLI commands. However the limit does not apply
        /// when you use those operations to create a console URL. For more information, see <a
        /// href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html">Using IAM
        /// Roles</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_terms-and-concepts.html#iam-term-role-chaining">Role
        /// chaining</a> limits your CLI or Amazon Web Services API role session to a maximum
        /// of one hour. When you use the <c>AssumeRole</c> API operation to assume a role, you
        /// can specify the duration of your role session with the <c>DurationSeconds</c> parameter.
        /// You can specify a parameter value of up to 43200 seconds (12 hours), depending on
        /// the maximum session duration setting for your role. However, if you assume a role
        /// using role chaining and provide a <c>DurationSeconds</c> parameter value greater than
        /// one hour, the operation fails.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>AssumeRoleWithSAML</c> can be used
        /// to make API calls to any Amazon Web Services service with the following exception:
        /// you cannot call the STS <c>GetFederationToken</c> or <c>GetSessionToken</c> API operations.
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass inline or managed <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">session
        /// policies</a> to this operation. You can pass a single JSON policy document to use
        /// as an inline session policy. You can also specify up to 10 managed policy Amazon Resource
        /// Names (ARNs) to use as managed session policies. The plaintext that you use for both
        /// inline and managed session policies can't exceed 2,048 characters. Passing policies
        /// to this operation returns new temporary credentials. The resulting session's permissions
        /// are the intersection of the role's identity-based policy and the session policies.
        /// You can use the role's temporary credentials in subsequent Amazon Web Services API
        /// calls to access resources in the account that owns the role. You cannot use session
        /// policies to grant more permissions than those allowed by the identity-based policy
        /// of the role that is being assumed. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Calling <c>AssumeRoleWithSAML</c> does not require the use of Amazon Web Services
        /// security credentials. The identity of the caller is validated by using keys in the
        /// metadata document that is uploaded for the SAML provider entity for your identity
        /// provider. 
        /// </para>
        ///  <important> 
        /// <para>
        /// Calling <c>AssumeRoleWithSAML</c> can result in an entry in your CloudTrail logs.
        /// The entry includes the value in the <c>NameID</c> element of the SAML assertion. We
        /// recommend that you use a <c>NameIDType</c> that is not associated with any personally
        /// identifiable information (PII). For example, you could instead use the persistent
        /// identifier (<c>urn:oasis:names:tc:SAML:2.0:nameid-format:persistent</c>).
        /// </para>
        ///  </important> 
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can configure your IdP to pass attributes into your SAML assertion
        /// as session tags. Each session tag consists of a key name and an associated value.
        /// For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass up to 50 session tags. The plaintext session tag keys can’t exceed 128
        /// characters and the values can’t exceed 256 characters. For these and additional limits,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-limits.html#reference_iam-limits-entity-length">IAM
        /// and STS Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass a session tag with the same key as a tag that is attached to the role.
        /// When you do, session tags override the role's tags with the same key.
        /// </para>
        ///  
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can set the session tags as transitive. Transitive tags persist during role chaining.
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_role-chaining">Chaining
        /// Roles with Session Tags</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>SAML Configuration</b> 
        /// </para>
        ///  
        /// <para>
        /// Before your application can call <c>AssumeRoleWithSAML</c>, you must configure your
        /// SAML identity provider (IdP) to issue the claims required by Amazon Web Services.
        /// Additionally, you must use Identity and Access Management (IAM) to create a SAML provider
        /// entity in your Amazon Web Services account that represents your identity provider.
        /// You must also create an IAM role that specifies this SAML provider in its trust policy.
        /// 
        /// </para>
        ///  
        /// <para>
        /// For more information, see the following resources:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_saml.html">About
        /// SAML 2.0-based Federation</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_create_saml.html">Creating
        /// SAML Identity Providers</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_create_saml_relying-party.html">Configuring
        /// a Relying Party and Claims</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_create_for-idp_saml.html">Creating
        /// a Role for SAML 2.0 Federation</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRoleWithSAML service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssumeRoleWithSAML service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.IDPRejectedClaimException">
        /// The identity provider (IdP) reported that authentication failed. This might be because
        /// the claim is invalid.
        /// 
        ///  
        /// <para>
        /// If this error is returned for the <c>AssumeRoleWithWebIdentity</c> operation, it can
        /// also mean that the claim has expired or has been explicitly revoked. 
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidIdentityTokenException">
        /// The web identity token that was passed could not be validated by Amazon Web Services.
        /// Get a new identity token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRoleWithSAML">REST API Reference for AssumeRoleWithSAML Operation</seealso>
        public virtual Task<AssumeRoleWithSAMLResponse> AssumeRoleWithSAMLAsync(AssumeRoleWithSAMLRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleWithSAMLRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleWithSAMLResponseUnmarshaller.Instance;

            return InvokeAsync<AssumeRoleWithSAMLResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of temporary security credentials for users who have been authenticated
        /// in a mobile or web application with a web identity provider. Example providers include
        /// the OAuth 2.0 providers Login with Amazon and Facebook, or any OpenID Connect-compatible
        /// identity provider such as Google or <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-identity.html">Amazon
        /// Cognito federated identities</a>.
        /// 
        ///  <note> 
        /// <para>
        /// For mobile applications, we recommend that you use Amazon Cognito. You can use Amazon
        /// Cognito with the <a href="http://aws.amazon.com/sdkforios/">Amazon Web Services SDK
        /// for iOS Developer Guide</a> and the <a href="http://aws.amazon.com/sdkforandroid/">Amazon
        /// Web Services SDK for Android Developer Guide</a> to uniquely identify a user. You
        /// can also supply the user with a consistent identity throughout the lifetime of an
        /// application.
        /// </para>
        ///  
        /// <para>
        /// To learn more about Amazon Cognito, see <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-identity.html">Amazon
        /// Cognito identity pools</a> in <i>Amazon Cognito Developer Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Calling <c>AssumeRoleWithWebIdentity</c> does not require the use of Amazon Web Services
        /// security credentials. Therefore, you can distribute an application (for example, on
        /// mobile devices) that requests temporary security credentials without including long-term
        /// Amazon Web Services credentials in the application. You also don't need to deploy
        /// server-based proxy services that use long-term Amazon Web Services credentials. Instead,
        /// the identity of the caller is validated by using a token from the web identity provider.
        /// For a comparison of <c>AssumeRoleWithWebIdentity</c> with the other API operations
        /// that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials returned by this API consist of an access key ID,
        /// a secret access key, and a security token. Applications can use these temporary security
        /// credentials to sign calls to Amazon Web Services service API operations.
        /// </para>
        ///  
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// By default, the temporary security credentials created by <c>AssumeRoleWithWebIdentity</c>
        /// last for one hour. However, you can use the optional <c>DurationSeconds</c> parameter
        /// to specify the duration of your session. You can provide a value from 900 seconds
        /// (15 minutes) up to the maximum session duration setting for the role. This setting
        /// can have a value from 1 hour to 12 hours. To learn how to view the maximum value for
        /// your role, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_update-role-settings.html#id_roles_update-session-duration">Update
        /// the maximum session duration for a role </a> in the <i>IAM User Guide</i>. The maximum
        /// session duration limit applies when you use the <c>AssumeRole*</c> API operations
        /// or the <c>assume-role*</c> CLI commands. However the limit does not apply when you
        /// use those operations to create a console URL. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html">Using
        /// IAM Roles</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>AssumeRoleWithWebIdentity</c> can
        /// be used to make API calls to any Amazon Web Services service with the following exception:
        /// you cannot call the STS <c>GetFederationToken</c> or <c>GetSessionToken</c> API operations.
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass inline or managed <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">session
        /// policies</a> to this operation. You can pass a single JSON policy document to use
        /// as an inline session policy. You can also specify up to 10 managed policy Amazon Resource
        /// Names (ARNs) to use as managed session policies. The plaintext that you use for both
        /// inline and managed session policies can't exceed 2,048 characters. Passing policies
        /// to this operation returns new temporary credentials. The resulting session's permissions
        /// are the intersection of the role's identity-based policy and the session policies.
        /// You can use the role's temporary credentials in subsequent Amazon Web Services API
        /// calls to access resources in the account that owns the role. You cannot use session
        /// policies to grant more permissions than those allowed by the identity-based policy
        /// of the role that is being assumed. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can configure your IdP to pass attributes into your web identity token
        /// as session tags. Each session tag consists of a key name and an associated value.
        /// For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_adding-assume-role-idp">Passing
        /// session tags using AssumeRoleWithWebIdentity</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass up to 50 session tags. The plaintext session tag keys can’t exceed 128
        /// characters and the values can’t exceed 256 characters. For these and additional limits,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-limits.html#reference_iam-limits-entity-length">IAM
        /// and STS Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass a session tag with the same key as a tag that is attached to the role.
        /// When you do, the session tag overrides the role tag with the same key.
        /// </para>
        ///  
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can set the session tags as transitive. Transitive tags persist during role chaining.
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_role-chaining">Chaining
        /// Roles with Session Tags</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Identities</b> 
        /// </para>
        ///  
        /// <para>
        /// Before your application can call <c>AssumeRoleWithWebIdentity</c>, you must have an
        /// identity token from a supported identity provider and create a role that the application
        /// can assume. The role that your application assumes must trust the identity provider
        /// that is associated with the identity token. In other words, the identity provider
        /// must be specified in the role's trust policy. 
        /// </para>
        ///  <important> 
        /// <para>
        /// Calling <c>AssumeRoleWithWebIdentity</c> can result in an entry in your CloudTrail
        /// logs. The entry includes the <a href="http://openid.net/specs/openid-connect-core-1_0.html#Claims">Subject</a>
        /// of the provided web identity token. We recommend that you avoid using any personally
        /// identifiable information (PII) in this field. For example, you could instead use a
        /// GUID or a pairwise identifier, as <a href="http://openid.net/specs/openid-connect-core-1_0.html#SubjectIDTypes">suggested
        /// in the OIDC specification</a>.
        /// </para>
        ///  </important> 
        /// <para>
        /// For more information about how to use OIDC federation and the <c>AssumeRoleWithWebIdentity</c>
        /// API, see the following resources: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_oidc_manual.html">Using
        /// Web Identity Federation API Operations for Mobile Apps</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_assumerolewithwebidentity">Federation
        /// Through a Web-based Identity Provider</a>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="http://aws.amazon.com/sdkforios/">Amazon Web Services SDK for iOS Developer
        /// Guide</a> and <a href="http://aws.amazon.com/sdkforandroid/">Amazon Web Services SDK
        /// for Android Developer Guide</a>. These toolkits contain sample apps that show how
        /// to invoke the identity providers. The toolkits then show how to use the information
        /// from these providers to get and use temporary security credentials. 
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRoleWithWebIdentity service method.</param>
        /// <returns>The response from the AssumeRoleWithWebIdentity service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.IDPCommunicationErrorException">
        /// The request could not be fulfilled because the identity provider (IDP) that was asked
        /// to verify the incoming identity token could not be reached. This is often a transient
        /// error caused by network conditions. Retry the request a limited number of times so
        /// that you don't exceed the request rate. If the error persists, the identity provider
        /// might be down or not responding.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.IDPRejectedClaimException">
        /// The identity provider (IdP) reported that authentication failed. This might be because
        /// the claim is invalid.
        /// 
        ///  
        /// <para>
        /// If this error is returned for the <c>AssumeRoleWithWebIdentity</c> operation, it can
        /// also mean that the claim has expired or has been explicitly revoked. 
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidIdentityTokenException">
        /// The web identity token that was passed could not be validated by Amazon Web Services.
        /// Get a new identity token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRoleWithWebIdentity">REST API Reference for AssumeRoleWithWebIdentity Operation</seealso>
        public virtual AssumeRoleWithWebIdentityResponse AssumeRoleWithWebIdentity(AssumeRoleWithWebIdentityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleWithWebIdentityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleWithWebIdentityResponseUnmarshaller.Instance;

            return Invoke<AssumeRoleWithWebIdentityResponse>(request, options);
        }
#else
        internal virtual AssumeRoleWithWebIdentityResponse AssumeRoleWithWebIdentity(AssumeRoleWithWebIdentityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleWithWebIdentityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleWithWebIdentityResponseUnmarshaller.Instance;

            return Invoke<AssumeRoleWithWebIdentityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of temporary security credentials for users who have been authenticated
        /// in a mobile or web application with a web identity provider. Example providers include
        /// the OAuth 2.0 providers Login with Amazon and Facebook, or any OpenID Connect-compatible
        /// identity provider such as Google or <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-identity.html">Amazon
        /// Cognito federated identities</a>.
        /// 
        ///  <note> 
        /// <para>
        /// For mobile applications, we recommend that you use Amazon Cognito. You can use Amazon
        /// Cognito with the <a href="http://aws.amazon.com/sdkforios/">Amazon Web Services SDK
        /// for iOS Developer Guide</a> and the <a href="http://aws.amazon.com/sdkforandroid/">Amazon
        /// Web Services SDK for Android Developer Guide</a> to uniquely identify a user. You
        /// can also supply the user with a consistent identity throughout the lifetime of an
        /// application.
        /// </para>
        ///  
        /// <para>
        /// To learn more about Amazon Cognito, see <a href="https://docs.aws.amazon.com/cognito/latest/developerguide/cognito-identity.html">Amazon
        /// Cognito identity pools</a> in <i>Amazon Cognito Developer Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Calling <c>AssumeRoleWithWebIdentity</c> does not require the use of Amazon Web Services
        /// security credentials. Therefore, you can distribute an application (for example, on
        /// mobile devices) that requests temporary security credentials without including long-term
        /// Amazon Web Services credentials in the application. You also don't need to deploy
        /// server-based proxy services that use long-term Amazon Web Services credentials. Instead,
        /// the identity of the caller is validated by using a token from the web identity provider.
        /// For a comparison of <c>AssumeRoleWithWebIdentity</c> with the other API operations
        /// that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials returned by this API consist of an access key ID,
        /// a secret access key, and a security token. Applications can use these temporary security
        /// credentials to sign calls to Amazon Web Services service API operations.
        /// </para>
        ///  
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// By default, the temporary security credentials created by <c>AssumeRoleWithWebIdentity</c>
        /// last for one hour. However, you can use the optional <c>DurationSeconds</c> parameter
        /// to specify the duration of your session. You can provide a value from 900 seconds
        /// (15 minutes) up to the maximum session duration setting for the role. This setting
        /// can have a value from 1 hour to 12 hours. To learn how to view the maximum value for
        /// your role, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_update-role-settings.html#id_roles_update-session-duration">Update
        /// the maximum session duration for a role </a> in the <i>IAM User Guide</i>. The maximum
        /// session duration limit applies when you use the <c>AssumeRole*</c> API operations
        /// or the <c>assume-role*</c> CLI commands. However the limit does not apply when you
        /// use those operations to create a console URL. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_use.html">Using
        /// IAM Roles</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>AssumeRoleWithWebIdentity</c> can
        /// be used to make API calls to any Amazon Web Services service with the following exception:
        /// you cannot call the STS <c>GetFederationToken</c> or <c>GetSessionToken</c> API operations.
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass inline or managed <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">session
        /// policies</a> to this operation. You can pass a single JSON policy document to use
        /// as an inline session policy. You can also specify up to 10 managed policy Amazon Resource
        /// Names (ARNs) to use as managed session policies. The plaintext that you use for both
        /// inline and managed session policies can't exceed 2,048 characters. Passing policies
        /// to this operation returns new temporary credentials. The resulting session's permissions
        /// are the intersection of the role's identity-based policy and the session policies.
        /// You can use the role's temporary credentials in subsequent Amazon Web Services API
        /// calls to access resources in the account that owns the role. You cannot use session
        /// policies to grant more permissions than those allowed by the identity-based policy
        /// of the role that is being assumed. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can configure your IdP to pass attributes into your web identity token
        /// as session tags. Each session tag consists of a key name and an associated value.
        /// For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_adding-assume-role-idp">Passing
        /// session tags using AssumeRoleWithWebIdentity</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass up to 50 session tags. The plaintext session tag keys can’t exceed 128
        /// characters and the values can’t exceed 256 characters. For these and additional limits,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-limits.html#reference_iam-limits-entity-length">IAM
        /// and STS Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can pass a session tag with the same key as a tag that is attached to the role.
        /// When you do, the session tag overrides the role tag with the same key.
        /// </para>
        ///  
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// You can set the session tags as transitive. Transitive tags persist during role chaining.
        /// For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html#id_session-tags_role-chaining">Chaining
        /// Roles with Session Tags</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Identities</b> 
        /// </para>
        ///  
        /// <para>
        /// Before your application can call <c>AssumeRoleWithWebIdentity</c>, you must have an
        /// identity token from a supported identity provider and create a role that the application
        /// can assume. The role that your application assumes must trust the identity provider
        /// that is associated with the identity token. In other words, the identity provider
        /// must be specified in the role's trust policy. 
        /// </para>
        ///  <important> 
        /// <para>
        /// Calling <c>AssumeRoleWithWebIdentity</c> can result in an entry in your CloudTrail
        /// logs. The entry includes the <a href="http://openid.net/specs/openid-connect-core-1_0.html#Claims">Subject</a>
        /// of the provided web identity token. We recommend that you avoid using any personally
        /// identifiable information (PII) in this field. For example, you could instead use a
        /// GUID or a pairwise identifier, as <a href="http://openid.net/specs/openid-connect-core-1_0.html#SubjectIDTypes">suggested
        /// in the OIDC specification</a>.
        /// </para>
        ///  </important> 
        /// <para>
        /// For more information about how to use OIDC federation and the <c>AssumeRoleWithWebIdentity</c>
        /// API, see the following resources: 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_roles_providers_oidc_manual.html">Using
        /// Web Identity Federation API Operations for Mobile Apps</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_assumerolewithwebidentity">Federation
        /// Through a Web-based Identity Provider</a>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <a href="http://aws.amazon.com/sdkforios/">Amazon Web Services SDK for iOS Developer
        /// Guide</a> and <a href="http://aws.amazon.com/sdkforandroid/">Amazon Web Services SDK
        /// for Android Developer Guide</a>. These toolkits contain sample apps that show how
        /// to invoke the identity providers. The toolkits then show how to use the information
        /// from these providers to get and use temporary security credentials. 
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRoleWithWebIdentity service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssumeRoleWithWebIdentity service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.IDPCommunicationErrorException">
        /// The request could not be fulfilled because the identity provider (IDP) that was asked
        /// to verify the incoming identity token could not be reached. This is often a transient
        /// error caused by network conditions. Retry the request a limited number of times so
        /// that you don't exceed the request rate. If the error persists, the identity provider
        /// might be down or not responding.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.IDPRejectedClaimException">
        /// The identity provider (IdP) reported that authentication failed. This might be because
        /// the claim is invalid.
        /// 
        ///  
        /// <para>
        /// If this error is returned for the <c>AssumeRoleWithWebIdentity</c> operation, it can
        /// also mean that the claim has expired or has been explicitly revoked. 
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidIdentityTokenException">
        /// The web identity token that was passed could not be validated by Amazon Web Services.
        /// Get a new identity token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRoleWithWebIdentity">REST API Reference for AssumeRoleWithWebIdentity Operation</seealso>
        public virtual Task<AssumeRoleWithWebIdentityResponse> AssumeRoleWithWebIdentityAsync(AssumeRoleWithWebIdentityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRoleWithWebIdentityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRoleWithWebIdentityResponseUnmarshaller.Instance;

            return InvokeAsync<AssumeRoleWithWebIdentityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of short term credentials you can use to perform privileged tasks on
        /// a member account in your organization. You must use credentials from an Organizations
        /// management account or a delegated administrator account for IAM to call <c>AssumeRoot</c>.
        /// You cannot use root user credentials to make this call.
        /// 
        ///  
        /// <para>
        /// Before you can launch a privileged session, you must have centralized root access
        /// in your organization. For steps to enable this feature, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_root-enable-root-access.html">Centralize
        /// root access for member accounts</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// The STS global endpoint is not supported for AssumeRoot. You must send this request
        /// to a Regional STS endpoint. For more information, see <a href="https://docs.aws.amazon.com/STS/latest/APIReference/welcome.html#sts-endpoints">Endpoints</a>.
        /// </para>
        ///  </note> 
        /// <para>
        /// You can track AssumeRoot in CloudTrail logs to determine what actions were performed
        /// in a session. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/cloudtrail-track-privileged-tasks.html">Track
        /// privileged tasks in CloudTrail</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// When granting access to privileged tasks you should only grant the necessary permissions
        /// required to perform that task. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html">Security
        /// best practices in IAM</a>. In addition, you can use <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_policies_scps.html">service
        /// control policies</a> (SCPs) to manage and limit permissions in your organization.
        /// See <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_policies_scps_examples_general.html">General
        /// examples</a> in the <i>Organizations User Guide</i> for more information on SCPs.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRoot service method.</param>
        /// <returns>The response from the AssumeRoot service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRoot">REST API Reference for AssumeRoot Operation</seealso>
        public virtual AssumeRootResponse AssumeRoot(AssumeRootRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRootRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRootResponseUnmarshaller.Instance;

            return Invoke<AssumeRootResponse>(request, options);
        }
#else
        internal virtual AssumeRootResponse AssumeRoot(AssumeRootRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRootRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRootResponseUnmarshaller.Instance;

            return Invoke<AssumeRootResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of short term credentials you can use to perform privileged tasks on
        /// a member account in your organization. You must use credentials from an Organizations
        /// management account or a delegated administrator account for IAM to call <c>AssumeRoot</c>.
        /// You cannot use root user credentials to make this call.
        /// 
        ///  
        /// <para>
        /// Before you can launch a privileged session, you must have centralized root access
        /// in your organization. For steps to enable this feature, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_root-enable-root-access.html">Centralize
        /// root access for member accounts</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// The STS global endpoint is not supported for AssumeRoot. You must send this request
        /// to a Regional STS endpoint. For more information, see <a href="https://docs.aws.amazon.com/STS/latest/APIReference/welcome.html#sts-endpoints">Endpoints</a>.
        /// </para>
        ///  </note> 
        /// <para>
        /// You can track AssumeRoot in CloudTrail logs to determine what actions were performed
        /// in a session. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/cloudtrail-track-privileged-tasks.html">Track
        /// privileged tasks in CloudTrail</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// When granting access to privileged tasks you should only grant the necessary permissions
        /// required to perform that task. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html">Security
        /// best practices in IAM</a>. In addition, you can use <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_policies_scps.html">service
        /// control policies</a> (SCPs) to manage and limit permissions in your organization.
        /// See <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_policies_scps_examples_general.html">General
        /// examples</a> in the <i>Organizations User Guide</i> for more information on SCPs.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssumeRoot service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssumeRoot service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTokenException">
        /// The web identity token that was passed is expired or is not valid. Get a new identity
        /// token from the identity provider and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/AssumeRoot">REST API Reference for AssumeRoot Operation</seealso>
        public virtual Task<AssumeRootResponse> AssumeRootAsync(AssumeRootRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssumeRootRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssumeRootResponseUnmarshaller.Instance;

            return InvokeAsync<AssumeRootResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Decodes additional information about the authorization status of a request from an
        /// encoded message returned in response to an Amazon Web Services request.
        /// 
        ///  
        /// <para>
        /// For example, if a user is not authorized to perform an operation that he or she has
        /// requested, the request returns a <c>Client.UnauthorizedOperation</c> response (an
        /// HTTP 403 response). Some Amazon Web Services operations additionally return an encoded
        /// message that can provide details about this authorization failure. 
        /// </para>
        ///  <note> 
        /// <para>
        /// Only certain Amazon Web Services operations return an encoded authorization message.
        /// The documentation for an individual operation indicates whether that operation returns
        /// an encoded message in addition to returning an HTTP code.
        /// </para>
        ///  </note> 
        /// <para>
        /// The message is encoded because the details of the authorization status can contain
        /// privileged information that the user who requested the operation should not see. To
        /// decode an authorization status message, a user must be granted permissions through
        /// an IAM <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html">policy</a>
        /// to request the <c>DecodeAuthorizationMessage</c> (<c>sts:DecodeAuthorizationMessage</c>)
        /// action. 
        /// </para>
        ///  
        /// <para>
        /// The decoded message includes the following type of information:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Whether the request was denied due to an explicit deny or due to the absence of an
        /// explicit allow. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html#policy-eval-denyallow">Determining
        /// Whether a Request is Allowed or Denied</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The principal who made the request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The requested action.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The requested resource.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The values of condition keys in the context of the user's request.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DecodeAuthorizationMessage service method.</param>
        /// <returns>The response from the DecodeAuthorizationMessage service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidAuthorizationMessageException">
        /// The error returned if the message passed to <c>DecodeAuthorizationMessage</c> was
        /// invalid. This can happen if the token contains invalid characters, such as line breaks,
        /// or if the message has expired.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/DecodeAuthorizationMessage">REST API Reference for DecodeAuthorizationMessage Operation</seealso>
        public virtual DecodeAuthorizationMessageResponse DecodeAuthorizationMessage(DecodeAuthorizationMessageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DecodeAuthorizationMessageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DecodeAuthorizationMessageResponseUnmarshaller.Instance;

            return Invoke<DecodeAuthorizationMessageResponse>(request, options);
        }
#else
        internal virtual DecodeAuthorizationMessageResponse DecodeAuthorizationMessage(DecodeAuthorizationMessageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DecodeAuthorizationMessageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DecodeAuthorizationMessageResponseUnmarshaller.Instance;

            return Invoke<DecodeAuthorizationMessageResponse>(request, options);
        }
#endif

        /// <summary>
        /// Decodes additional information about the authorization status of a request from an
        /// encoded message returned in response to an Amazon Web Services request.
        /// 
        ///  
        /// <para>
        /// For example, if a user is not authorized to perform an operation that he or she has
        /// requested, the request returns a <c>Client.UnauthorizedOperation</c> response (an
        /// HTTP 403 response). Some Amazon Web Services operations additionally return an encoded
        /// message that can provide details about this authorization failure. 
        /// </para>
        ///  <note> 
        /// <para>
        /// Only certain Amazon Web Services operations return an encoded authorization message.
        /// The documentation for an individual operation indicates whether that operation returns
        /// an encoded message in addition to returning an HTTP code.
        /// </para>
        ///  </note> 
        /// <para>
        /// The message is encoded because the details of the authorization status can contain
        /// privileged information that the user who requested the operation should not see. To
        /// decode an authorization status message, a user must be granted permissions through
        /// an IAM <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html">policy</a>
        /// to request the <c>DecodeAuthorizationMessage</c> (<c>sts:DecodeAuthorizationMessage</c>)
        /// action. 
        /// </para>
        ///  
        /// <para>
        /// The decoded message includes the following type of information:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Whether the request was denied due to an explicit deny or due to the absence of an
        /// explicit allow. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_policies_evaluation-logic.html#policy-eval-denyallow">Determining
        /// Whether a Request is Allowed or Denied</a> in the <i>IAM User Guide</i>. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The principal who made the request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The requested action.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The requested resource.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The values of condition keys in the context of the user's request.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DecodeAuthorizationMessage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DecodeAuthorizationMessage service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidAuthorizationMessageException">
        /// The error returned if the message passed to <c>DecodeAuthorizationMessage</c> was
        /// invalid. This can happen if the token contains invalid characters, such as line breaks,
        /// or if the message has expired.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/DecodeAuthorizationMessage">REST API Reference for DecodeAuthorizationMessage Operation</seealso>
        public virtual Task<DecodeAuthorizationMessageResponse> DecodeAuthorizationMessageAsync(DecodeAuthorizationMessageRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DecodeAuthorizationMessageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DecodeAuthorizationMessageResponseUnmarshaller.Instance;

            return InvokeAsync<DecodeAuthorizationMessageResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the account identifier for the specified access key ID.
        /// 
        ///  
        /// <para>
        /// Access keys consist of two parts: an access key ID (for example, <c>AKIAIOSFODNN7EXAMPLE</c>)
        /// and a secret access key (for example, <c>wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY</c>).
        /// For more information about access keys, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_access-keys.html">Managing
        /// Access Keys for IAM Users</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// When you pass an access key ID to this operation, it returns the ID of the Amazon
        /// Web Services account to which the keys belong. Access key IDs beginning with <c>AKIA</c>
        /// are long-term credentials for an IAM user or the Amazon Web Services account root
        /// user. Access key IDs beginning with <c>ASIA</c> are temporary credentials that are
        /// created using STS operations. If the account in the response belongs to you, you can
        /// sign in as the root user and review your root user access keys. Then, you can pull
        /// a <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_getting-report.html">credentials
        /// report</a> to learn which IAM user owns the keys. To learn who requested the temporary
        /// credentials for an <c>ASIA</c> access key, view the STS events in your <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/cloudtrail-integration.html">CloudTrail
        /// logs</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// This operation does not indicate the state of the access key. The key might be active,
        /// inactive, or deleted. Active keys might not have permissions to perform an operation.
        /// Providing a deleted access key might return an error that the key doesn't exist.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessKeyInfo service method.</param>
        /// <returns>The response from the GetAccessKeyInfo service method, as returned by SecurityTokenService.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetAccessKeyInfo">REST API Reference for GetAccessKeyInfo Operation</seealso>
        public virtual GetAccessKeyInfoResponse GetAccessKeyInfo(GetAccessKeyInfoRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessKeyInfoRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessKeyInfoResponseUnmarshaller.Instance;

            return Invoke<GetAccessKeyInfoResponse>(request, options);
        }
#else
        internal virtual GetAccessKeyInfoResponse GetAccessKeyInfo(GetAccessKeyInfoRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessKeyInfoRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessKeyInfoResponseUnmarshaller.Instance;

            return Invoke<GetAccessKeyInfoResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the account identifier for the specified access key ID.
        /// 
        ///  
        /// <para>
        /// Access keys consist of two parts: an access key ID (for example, <c>AKIAIOSFODNN7EXAMPLE</c>)
        /// and a secret access key (for example, <c>wJalrXUtnFEMI/K7MDENG/bPxRfiCYEXAMPLEKEY</c>).
        /// For more information about access keys, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_access-keys.html">Managing
        /// Access Keys for IAM Users</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// When you pass an access key ID to this operation, it returns the ID of the Amazon
        /// Web Services account to which the keys belong. Access key IDs beginning with <c>AKIA</c>
        /// are long-term credentials for an IAM user or the Amazon Web Services account root
        /// user. Access key IDs beginning with <c>ASIA</c> are temporary credentials that are
        /// created using STS operations. If the account in the response belongs to you, you can
        /// sign in as the root user and review your root user access keys. Then, you can pull
        /// a <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_getting-report.html">credentials
        /// report</a> to learn which IAM user owns the keys. To learn who requested the temporary
        /// credentials for an <c>ASIA</c> access key, view the STS events in your <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/cloudtrail-integration.html">CloudTrail
        /// logs</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// This operation does not indicate the state of the access key. The key might be active,
        /// inactive, or deleted. Active keys might not have permissions to perform an operation.
        /// Providing a deleted access key might return an error that the key doesn't exist.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessKeyInfo service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessKeyInfo service method, as returned by SecurityTokenService.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetAccessKeyInfo">REST API Reference for GetAccessKeyInfo Operation</seealso>
        public virtual Task<GetAccessKeyInfoResponse> GetAccessKeyInfoAsync(GetAccessKeyInfoRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessKeyInfoRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessKeyInfoResponseUnmarshaller.Instance;

            return InvokeAsync<GetAccessKeyInfoResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns details about the IAM user or role whose credentials are used to call the
        /// operation.
        /// 
        ///  <note> 
        /// <para>
        /// No permissions are required to perform this operation. If an administrator attaches
        /// a policy to your identity that explicitly denies access to the <c>sts:GetCallerIdentity</c>
        /// action, you can still perform this operation. Permissions are not required because
        /// the same information is returned when access is denied. To view an example response,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/troubleshoot_general.html#troubleshoot_general_access-denied-delete-mfa">I
        /// Am Not Authorized to Perform: iam:DeleteVirtualMFADevice</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCallerIdentity service method.</param>
        /// <returns>The response from the GetCallerIdentity service method, as returned by SecurityTokenService.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetCallerIdentity">REST API Reference for GetCallerIdentity Operation</seealso>
        public virtual GetCallerIdentityResponse GetCallerIdentity(GetCallerIdentityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCallerIdentityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCallerIdentityResponseUnmarshaller.Instance;

            return Invoke<GetCallerIdentityResponse>(request, options);
        }
#else
        internal virtual GetCallerIdentityResponse GetCallerIdentity(GetCallerIdentityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCallerIdentityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCallerIdentityResponseUnmarshaller.Instance;

            return Invoke<GetCallerIdentityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns details about the IAM user or role whose credentials are used to call the
        /// operation.
        /// 
        ///  <note> 
        /// <para>
        /// No permissions are required to perform this operation. If an administrator attaches
        /// a policy to your identity that explicitly denies access to the <c>sts:GetCallerIdentity</c>
        /// action, you can still perform this operation. Permissions are not required because
        /// the same information is returned when access is denied. To view an example response,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/troubleshoot_general.html#troubleshoot_general_access-denied-delete-mfa">I
        /// Am Not Authorized to Perform: iam:DeleteVirtualMFADevice</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCallerIdentity service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCallerIdentity service method, as returned by SecurityTokenService.</returns>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetCallerIdentity">REST API Reference for GetCallerIdentity Operation</seealso>
        public virtual Task<GetCallerIdentityResponse> GetCallerIdentityAsync(GetCallerIdentityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCallerIdentityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCallerIdentityResponseUnmarshaller.Instance;

            return InvokeAsync<GetCallerIdentityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns an X.509 SPIFFE Verifiable Identity Document (X509-SVID) for the workload
        /// identity of the calling session. Your workload can use the certificate to prove its
        /// identity to peers, for example in mutual TLS (mTLS). The X.509 signer of the workload
        /// identity provider that issued the workload identity of the session signs the certificate
        /// in the Amazon Web Services Region that you send the request to.
        /// 
        ///  
        /// <para>
        /// You can call <c>GetCertificate</c> only with temporary credentials for a role session
        /// that has a workload identity, and the workload identity provider must use the SPIFFE
        /// naming scheme. You can't call it with long-term IAM user credentials or with federated
        /// user credentials from <a>GetFederationToken</a>. Amazon Web Services STS denies the
        /// request if the calling session doesn't have a workload identity. Amazon Web Services
        /// STS also denies the request if the workload identity template or provider of the session
        /// no longer exists.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS takes the identity in the certificate from the calling session,
        /// not from the request. Amazon Web Services STS uses only the public key from the certificate
        /// signing request (CSR) that you provide. The certificate chain in the response can
        /// include the root certificate authority (CA) certificate, so don't use it as a source
        /// of trust anchors. To verify certificates that Amazon Web Services STS issues, get
        /// trust anchors only from <a>GetTrustBundles</a>.
        /// </para>
        ///  
        /// <para>
        /// To call <c>GetCertificate</c>, you must have permission for the <c>sts:GetCertificate</c>
        /// action. Because Amazon Web Services STS issues the certificate on your behalf, you
        /// must also have permission for the <c>acm-pca:IssueCertificate</c> and <c>acm-pca:GetCertificate</c>
        /// actions on the certificate authority (CA) that the signer of the workload identity
        /// provider uses.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS returns some errors from Amazon Web Services Private CA to
        /// you. If Amazon Web Services Private CA denies the request, the request fails with
        /// an access denied error. Check your permissions on the CA. If the account that owns
        /// the CA has exceeded its Amazon Web Services Private CA quota for issuing certificates,
        /// the request fails with a throttling error. Check the quotas for Amazon Web Services
        /// Private CA in that account.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetCertificate</c> API is not available on the STS global endpoint. Send requests
        /// to an STS endpoint in an Amazon Web Services Region.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificate service method.</param>
        /// <returns>The response from the GetCertificate service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedCertificateSigningRequestException">
        /// The certificate signing request (CSR) isn't valid. The CSR is blank, isn't a valid
        /// PEM-encoded PKCS #10 request, has a signature that doesn't verify, or uses a key type
        /// or key size that the signer doesn't support. Correct the CSR and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionalSignerUnavailableException">
        /// The workload identity provider has a signer of the requested type, but no signer in
        /// the Amazon Web Services Region that you sent the request to can sign it right now.
        /// This can happen for the following reasons:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// The signer isn't active yet. A newly added signer doesn't start signing until its
        /// scheduled start time. Retry the request after that time.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The certificate authority (CA) that the signer uses for <c>GetCertificate</c> can't
        /// issue certificates in this Region, for example because you disabled the CA, it expired,
        /// or it doesn't exist in this Region. Make sure that the signing CA is active and properly
        /// configured, or ask your administrator to check its status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The account that owns the workload identity provider for <c>GetCertificate</c> isn't
        /// active. For example, the account is suspended or closed.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.SignerNotConfiguredException">
        /// The workload identity provider for the calling session doesn't have a signer for the
        /// type of credential that you requested. To call <c>GetCertificate</c>, the provider
        /// must have an X.509 signer. To call <c>GetWebIdentityToken</c> with a <c>TokenType</c>
        /// of <c>JWT_SVID</c>, the provider must have a JWT signer. Add a signer of that type
        /// to the provider, or ask your administrator to add one, and then retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetCertificate">REST API Reference for GetCertificate Operation</seealso>
        public virtual GetCertificateResponse GetCertificate(GetCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateResponseUnmarshaller.Instance;

            return Invoke<GetCertificateResponse>(request, options);
        }
#else
        internal virtual GetCertificateResponse GetCertificate(GetCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateResponseUnmarshaller.Instance;

            return Invoke<GetCertificateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns an X.509 SPIFFE Verifiable Identity Document (X509-SVID) for the workload
        /// identity of the calling session. Your workload can use the certificate to prove its
        /// identity to peers, for example in mutual TLS (mTLS). The X.509 signer of the workload
        /// identity provider that issued the workload identity of the session signs the certificate
        /// in the Amazon Web Services Region that you send the request to.
        /// 
        ///  
        /// <para>
        /// You can call <c>GetCertificate</c> only with temporary credentials for a role session
        /// that has a workload identity, and the workload identity provider must use the SPIFFE
        /// naming scheme. You can't call it with long-term IAM user credentials or with federated
        /// user credentials from <a>GetFederationToken</a>. Amazon Web Services STS denies the
        /// request if the calling session doesn't have a workload identity. Amazon Web Services
        /// STS also denies the request if the workload identity template or provider of the session
        /// no longer exists.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS takes the identity in the certificate from the calling session,
        /// not from the request. Amazon Web Services STS uses only the public key from the certificate
        /// signing request (CSR) that you provide. The certificate chain in the response can
        /// include the root certificate authority (CA) certificate, so don't use it as a source
        /// of trust anchors. To verify certificates that Amazon Web Services STS issues, get
        /// trust anchors only from <a>GetTrustBundles</a>.
        /// </para>
        ///  
        /// <para>
        /// To call <c>GetCertificate</c>, you must have permission for the <c>sts:GetCertificate</c>
        /// action. Because Amazon Web Services STS issues the certificate on your behalf, you
        /// must also have permission for the <c>acm-pca:IssueCertificate</c> and <c>acm-pca:GetCertificate</c>
        /// actions on the certificate authority (CA) that the signer of the workload identity
        /// provider uses.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS returns some errors from Amazon Web Services Private CA to
        /// you. If Amazon Web Services Private CA denies the request, the request fails with
        /// an access denied error. Check your permissions on the CA. If the account that owns
        /// the CA has exceeded its Amazon Web Services Private CA quota for issuing certificates,
        /// the request fails with a throttling error. Check the quotas for Amazon Web Services
        /// Private CA in that account.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetCertificate</c> API is not available on the STS global endpoint. Send requests
        /// to an STS endpoint in an Amazon Web Services Region.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCertificate service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedCertificateSigningRequestException">
        /// The certificate signing request (CSR) isn't valid. The CSR is blank, isn't a valid
        /// PEM-encoded PKCS #10 request, has a signature that doesn't verify, or uses a key type
        /// or key size that the signer doesn't support. Correct the CSR and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionalSignerUnavailableException">
        /// The workload identity provider has a signer of the requested type, but no signer in
        /// the Amazon Web Services Region that you sent the request to can sign it right now.
        /// This can happen for the following reasons:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// The signer isn't active yet. A newly added signer doesn't start signing until its
        /// scheduled start time. Retry the request after that time.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The certificate authority (CA) that the signer uses for <c>GetCertificate</c> can't
        /// issue certificates in this Region, for example because you disabled the CA, it expired,
        /// or it doesn't exist in this Region. Make sure that the signing CA is active and properly
        /// configured, or ask your administrator to check its status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The account that owns the workload identity provider for <c>GetCertificate</c> isn't
        /// active. For example, the account is suspended or closed.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.SignerNotConfiguredException">
        /// The workload identity provider for the calling session doesn't have a signer for the
        /// type of credential that you requested. To call <c>GetCertificate</c>, the provider
        /// must have an X.509 signer. To call <c>GetWebIdentityToken</c> with a <c>TokenType</c>
        /// of <c>JWT_SVID</c>, the provider must have a JWT signer. Add a signer of that type
        /// to the provider, or ask your administrator to add one, and then retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetCertificate">REST API Reference for GetCertificate Operation</seealso>
        public virtual Task<GetCertificateResponse> GetCertificateAsync(GetCertificateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateResponseUnmarshaller.Instance;

            return InvokeAsync<GetCertificateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Exchanges a trade-in token for temporary Amazon Web Services credentials with the
        /// permissions associated with the assumed principal. This operation allows you to obtain
        /// credentials for a specific principal based on a trade-in token, enabling delegation
        /// of access to Amazon Web Services resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDelegatedAccessToken service method.</param>
        /// <returns>The response from the GetDelegatedAccessToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTradeInTokenException">
        /// The trade-in token provided in the request has expired and can no longer be exchanged
        /// for credentials. Request a new token and retry the operation.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetDelegatedAccessToken">REST API Reference for GetDelegatedAccessToken Operation</seealso>
        public virtual GetDelegatedAccessTokenResponse GetDelegatedAccessToken(GetDelegatedAccessTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDelegatedAccessTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDelegatedAccessTokenResponseUnmarshaller.Instance;

            return Invoke<GetDelegatedAccessTokenResponse>(request, options);
        }
#else
        internal virtual GetDelegatedAccessTokenResponse GetDelegatedAccessToken(GetDelegatedAccessTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDelegatedAccessTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDelegatedAccessTokenResponseUnmarshaller.Instance;

            return Invoke<GetDelegatedAccessTokenResponse>(request, options);
        }
#endif

        /// <summary>
        /// Exchanges a trade-in token for temporary Amazon Web Services credentials with the
        /// permissions associated with the assumed principal. This operation allows you to obtain
        /// credentials for a specific principal based on a trade-in token, enabling delegation
        /// of access to Amazon Web Services resources.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDelegatedAccessToken service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDelegatedAccessToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ExpiredTradeInTokenException">
        /// The trade-in token provided in the request has expired and can no longer be exchanged
        /// for credentials. Request a new token and retry the operation.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetDelegatedAccessToken">REST API Reference for GetDelegatedAccessToken Operation</seealso>
        public virtual Task<GetDelegatedAccessTokenResponse> GetDelegatedAccessTokenAsync(GetDelegatedAccessTokenRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDelegatedAccessTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDelegatedAccessTokenResponseUnmarshaller.Instance;

            return InvokeAsync<GetDelegatedAccessTokenResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of temporary security credentials (consisting of an access key ID, a
        /// secret access key, and a security token) for a user. A typical use is in a proxy application
        /// that gets temporary security credentials on behalf of distributed applications inside
        /// a corporate network.
        /// 
        ///  
        /// <para>
        /// You must call the <c>GetFederationToken</c> operation using the long-term security
        /// credentials of an IAM user. As a result, this call is appropriate in contexts where
        /// those credentials can be safeguarded, usually in a server-based application. For a
        /// comparison of <c>GetFederationToken</c> with the other API operations that produce
        /// temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Although it is possible to call <c>GetFederationToken</c> using the security credentials
        /// of an Amazon Web Services account root user rather than an IAM user that you create
        /// for the purpose of a proxy application, we do not recommend it. For more information,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html#lock-away-credentials">Safeguard
        /// your root user credentials and don't use them for everyday tasks</a> in the <i>IAM
        /// User Guide</i>. 
        /// </para>
        ///  <note> 
        /// <para>
        /// You can create a mobile-based or browser-based app that can authenticate users using
        /// a web identity provider like Login with Amazon, Facebook, Google, or an OpenID Connect-compatible
        /// identity provider. In this case, we recommend that you use <a href="http://aws.amazon.com/cognito/">Amazon
        /// Cognito</a> or <c>AssumeRoleWithWebIdentity</c>. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_assumerolewithwebidentity">Federation
        /// Through a Web-based Identity Provider</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session duration</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary credentials are valid for the specified duration, from 900 seconds (15
        /// minutes) up to a maximum of 129,600 seconds (36 hours). The default session duration
        /// is 43,200 seconds (12 hours). Temporary credentials obtained by using the root user
        /// credentials have a maximum duration of 3,600 seconds (1 hour).
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// You can use the temporary credentials created by <c>GetFederationToken</c> in any
        /// Amazon Web Services service with the following exceptions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You cannot call any IAM operations using the CLI or the Amazon Web Services API. This
        /// limitation does not apply to console sessions.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You cannot call any STS operations except <c>GetCallerIdentity</c>, <c>GetScopedCredentials</c>,
        /// or <c>GetDelegatedAccessToken</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can use temporary credentials for single sign-on (SSO) to the console.
        /// </para>
        ///  
        /// <para>
        /// You must pass an inline or managed <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">session
        /// policy</a> to this operation. You can pass a single JSON policy document to use as
        /// an inline session policy. You can also specify up to 10 managed policy Amazon Resource
        /// Names (ARNs) to use as managed session policies. The plaintext that you use for both
        /// inline and managed session policies can't exceed 2,048 characters.
        /// </para>
        ///  
        /// <para>
        /// Though the session policy parameters are optional, if you do not pass a policy, then
        /// the resulting federated user session has no permissions. When you pass session policies,
        /// the session permissions are the intersection of the IAM user policies and the session
        /// policies that you pass. This gives you a way to further restrict the permissions for
        /// a federated user. You cannot use session policies to grant more permissions than those
        /// that are defined in the permissions policy of the IAM user. For more information,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>. For information about using <c>GetFederationToken</c>
        /// to create temporary security credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_getfederationtoken">GetFederationToken—Federation
        /// Through a Custom Identity Broker</a>. 
        /// </para>
        ///  
        /// <para>
        /// You can use the credentials to access a resource that has a resource-based policy.
        /// If that policy specifically references the federated user session in the <c>Principal</c>
        /// element of the policy, the session has the permissions allowed by the policy. These
        /// permissions are granted in addition to the permissions granted by the session policies.
        /// </para>
        ///  
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass tag key-value pairs to your session. These are called session
        /// tags. For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// You can create a mobile-based or browser-based app that can authenticate users using
        /// a web identity provider like Login with Amazon, Facebook, Google, or an OpenID Connect-compatible
        /// identity provider. In this case, we recommend that you use <a href="http://aws.amazon.com/cognito/">Amazon
        /// Cognito</a> or <c>AssumeRoleWithWebIdentity</c>. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_assumerolewithwebidentity">Federation
        /// Through a Web-based Identity Provider</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Tag key–value pairs are not case sensitive, but case is preserved. This means that
        /// you cannot have separate <c>Department</c> and <c>department</c> tag keys. Assume
        /// that the user that you are federating has the <c>Department</c>=<c>Marketing</c> tag
        /// and you pass the <c>department</c>=<c>engineering</c> session tag. <c>Department</c>
        /// and <c>department</c> are not saved as separate tags, and the session tag passed in
        /// the request takes precedence over the user tag.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFederationToken service method.</param>
        /// <returns>The response from the GetFederationToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetFederationToken">REST API Reference for GetFederationToken Operation</seealso>
        public virtual GetFederationTokenResponse GetFederationToken(GetFederationTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFederationTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFederationTokenResponseUnmarshaller.Instance;

            return Invoke<GetFederationTokenResponse>(request, options);
        }
#else
        internal virtual GetFederationTokenResponse GetFederationToken(GetFederationTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFederationTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFederationTokenResponseUnmarshaller.Instance;

            return Invoke<GetFederationTokenResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of temporary security credentials (consisting of an access key ID, a
        /// secret access key, and a security token) for a user. A typical use is in a proxy application
        /// that gets temporary security credentials on behalf of distributed applications inside
        /// a corporate network.
        /// 
        ///  
        /// <para>
        /// You must call the <c>GetFederationToken</c> operation using the long-term security
        /// credentials of an IAM user. As a result, this call is appropriate in contexts where
        /// those credentials can be safeguarded, usually in a server-based application. For a
        /// comparison of <c>GetFederationToken</c> with the other API operations that produce
        /// temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Although it is possible to call <c>GetFederationToken</c> using the security credentials
        /// of an Amazon Web Services account root user rather than an IAM user that you create
        /// for the purpose of a proxy application, we do not recommend it. For more information,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html#lock-away-credentials">Safeguard
        /// your root user credentials and don't use them for everyday tasks</a> in the <i>IAM
        /// User Guide</i>. 
        /// </para>
        ///  <note> 
        /// <para>
        /// You can create a mobile-based or browser-based app that can authenticate users using
        /// a web identity provider like Login with Amazon, Facebook, Google, or an OpenID Connect-compatible
        /// identity provider. In this case, we recommend that you use <a href="http://aws.amazon.com/cognito/">Amazon
        /// Cognito</a> or <c>AssumeRoleWithWebIdentity</c>. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_assumerolewithwebidentity">Federation
        /// Through a Web-based Identity Provider</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session duration</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary credentials are valid for the specified duration, from 900 seconds (15
        /// minutes) up to a maximum of 129,600 seconds (36 hours). The default session duration
        /// is 43,200 seconds (12 hours). Temporary credentials obtained by using the root user
        /// credentials have a maximum duration of 3,600 seconds (1 hour).
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// You can use the temporary credentials created by <c>GetFederationToken</c> in any
        /// Amazon Web Services service with the following exceptions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You cannot call any IAM operations using the CLI or the Amazon Web Services API. This
        /// limitation does not apply to console sessions.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You cannot call any STS operations except <c>GetCallerIdentity</c>, <c>GetScopedCredentials</c>,
        /// or <c>GetDelegatedAccessToken</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can use temporary credentials for single sign-on (SSO) to the console.
        /// </para>
        ///  
        /// <para>
        /// You must pass an inline or managed <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">session
        /// policy</a> to this operation. You can pass a single JSON policy document to use as
        /// an inline session policy. You can also specify up to 10 managed policy Amazon Resource
        /// Names (ARNs) to use as managed session policies. The plaintext that you use for both
        /// inline and managed session policies can't exceed 2,048 characters.
        /// </para>
        ///  
        /// <para>
        /// Though the session policy parameters are optional, if you do not pass a policy, then
        /// the resulting federated user session has no permissions. When you pass session policies,
        /// the session permissions are the intersection of the IAM user policies and the session
        /// policies that you pass. This gives you a way to further restrict the permissions for
        /// a federated user. You cannot use session policies to grant more permissions than those
        /// that are defined in the permissions policy of the IAM user. For more information,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#policies_session">Session
        /// Policies</a> in the <i>IAM User Guide</i>. For information about using <c>GetFederationToken</c>
        /// to create temporary security credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_getfederationtoken">GetFederationToken—Federation
        /// Through a Custom Identity Broker</a>. 
        /// </para>
        ///  
        /// <para>
        /// You can use the credentials to access a resource that has a resource-based policy.
        /// If that policy specifically references the federated user session in the <c>Principal</c>
        /// element of the policy, the session has the permissions allowed by the policy. These
        /// permissions are granted in addition to the permissions granted by the session policies.
        /// </para>
        ///  
        /// <para>
        ///  <b>Tags</b> 
        /// </para>
        ///  
        /// <para>
        /// (Optional) You can pass tag key-value pairs to your session. These are called session
        /// tags. For more information about session tags, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// You can create a mobile-based or browser-based app that can authenticate users using
        /// a web identity provider like Login with Amazon, Facebook, Google, or an OpenID Connect-compatible
        /// identity provider. In this case, we recommend that you use <a href="http://aws.amazon.com/cognito/">Amazon
        /// Cognito</a> or <c>AssumeRoleWithWebIdentity</c>. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_assumerolewithwebidentity">Federation
        /// Through a Web-based Identity Provider</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        /// An administrator must grant you the permissions necessary to pass session tags. The
        /// administrator can also create granular permissions to allow you to pass only specific
        /// session tags. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/tutorial_attribute-based-access-control.html">Tutorial:
        /// Using Tags for Attribute-Based Access Control</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Tag key–value pairs are not case sensitive, but case is preserved. This means that
        /// you cannot have separate <c>Department</c> and <c>department</c> tag keys. Assume
        /// that the user that you are federating has the <c>Department</c>=<c>Marketing</c> tag
        /// and you pass the <c>department</c>=<c>engineering</c> session tag. <c>Department</c>
        /// and <c>department</c> are not saved as separate tags, and the session tag passed in
        /// the request takes precedence over the user tag.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetFederationToken service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetFederationToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetFederationToken">REST API Reference for GetFederationToken Operation</seealso>
        public virtual Task<GetFederationTokenResponse> GetFederationTokenAsync(GetFederationTokenRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetFederationTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetFederationTokenResponseUnmarshaller.Instance;

            return InvokeAsync<GetFederationTokenResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of temporary security credentials that are scoped down from the caller's
        /// existing temporary security credentials. <c>GetScopedCredentials</c> preserves the
        /// caller's identity while narrowing the permissions and optionally shortening the session
        /// lifetime.
        /// 
        ///  
        /// <para>
        /// For a comparison of <c>GetScopedCredentials</c> with the other API operations that
        /// produce temporary security credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the IAM User Guide.
        /// </para>
        ///  
        /// <para>
        ///  <b>Credential requirements</b> 
        /// </para>
        ///  
        /// <para>
        /// You can only call <c>GetScopedCredentials</c> with temporary security credentials,
        /// for example, credentials from an assumed role or a federated session. You cannot call
        /// it with IAM user credentials or root credentials. If you want to scope down IAM user
        /// credentials, first call <c>GetSessionToken</c> to get temporary security credentials,
        /// and then call <c>GetScopedCredentials</c> with those credentials.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetScopedCredentials</c> API is not available on the STS Global endpoint.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetScopedCredentials service method.</param>
        /// <returns>The response from the GetScopedCredentials service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.InsufficientSessionLifetimeException">
        /// The request was rejected because the requested <c>DurationSeconds</c> is greater than
        /// the remaining lifetime of the calling session. <c>GetScopedCredentials</c> cannot
        /// extend a session beyond its original expiration. Request a duration that is less than
        /// or equal to the calling session's remaining lifetime, or omit <c>DurationSeconds</c>
        /// to inherit it.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidSubjectCredentialsException">
        /// The request was rejected because the session used to call <c>GetScopedCredentials</c>
        /// is not a valid session. The calling session's credentials could not be validated or
        /// resolved.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetScopedCredentials">REST API Reference for GetScopedCredentials Operation</seealso>
        public virtual GetScopedCredentialsResponse GetScopedCredentials(GetScopedCredentialsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetScopedCredentialsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetScopedCredentialsResponseUnmarshaller.Instance;

            return Invoke<GetScopedCredentialsResponse>(request, options);
        }
#else
        internal virtual GetScopedCredentialsResponse GetScopedCredentials(GetScopedCredentialsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetScopedCredentialsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetScopedCredentialsResponseUnmarshaller.Instance;

            return Invoke<GetScopedCredentialsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of temporary security credentials that are scoped down from the caller's
        /// existing temporary security credentials. <c>GetScopedCredentials</c> preserves the
        /// caller's identity while narrowing the permissions and optionally shortening the session
        /// lifetime.
        /// 
        ///  
        /// <para>
        /// For a comparison of <c>GetScopedCredentials</c> with the other API operations that
        /// produce temporary security credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the IAM User Guide.
        /// </para>
        ///  
        /// <para>
        ///  <b>Credential requirements</b> 
        /// </para>
        ///  
        /// <para>
        /// You can only call <c>GetScopedCredentials</c> with temporary security credentials,
        /// for example, credentials from an assumed role or a federated session. You cannot call
        /// it with IAM user credentials or root credentials. If you want to scope down IAM user
        /// credentials, first call <c>GetSessionToken</c> to get temporary security credentials,
        /// and then call <c>GetScopedCredentials</c> with those credentials.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetScopedCredentials</c> API is not available on the STS Global endpoint.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetScopedCredentials service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetScopedCredentials service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.InsufficientSessionLifetimeException">
        /// The request was rejected because the requested <c>DurationSeconds</c> is greater than
        /// the remaining lifetime of the calling session. <c>GetScopedCredentials</c> cannot
        /// extend a session beyond its original expiration. Request a duration that is less than
        /// or equal to the calling session's remaining lifetime, or omit <c>DurationSeconds</c>
        /// to inherit it.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidSubjectCredentialsException">
        /// The request was rejected because the session used to call <c>GetScopedCredentials</c>
        /// is not a valid session. The calling session's credentials could not be validated or
        /// resolved.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.MalformedPolicyDocumentException">
        /// The request was rejected because the policy document was malformed. The error message
        /// describes the specific error.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.PackedPolicyTooLargeException">
        /// The request was rejected because the session token exceeded the maximum allowed size.
        /// The error message reports the session token size and the maximum allowed size, both
        /// in bytes. Session policies and session tags add to the session token size. For more
        /// information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_session-tags.html">Passing
        /// Session Tags in STS</a> in the <i>IAM User Guide</i>.
        /// 
        ///  
        /// <para>
        /// You might receive this error even though you meet the individual session policy and
        /// session tag limits. Monitor <c>SessionTokenUtilization</c> to track how close the
        /// session token is to the maximum allowed size. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/reference_iam-quotas.html#reference_iam-limits-entity-length">IAM
        /// and STS Entity Character Limits</a> in the <i>IAM User Guide</i>.
        /// </para>
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetScopedCredentials">REST API Reference for GetScopedCredentials Operation</seealso>
        public virtual Task<GetScopedCredentialsResponse> GetScopedCredentialsAsync(GetScopedCredentialsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetScopedCredentialsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetScopedCredentialsResponseUnmarshaller.Instance;

            return InvokeAsync<GetScopedCredentialsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of temporary credentials for an Amazon Web Services account or IAM user.
        /// The credentials consist of an access key ID, a secret access key, and a security token.
        /// Typically, you use <c>GetSessionToken</c> if you want to use MFA to protect programmatic
        /// calls to specific Amazon Web Services API operations like Amazon EC2 <c>StopInstances</c>.
        /// 
        ///  
        /// <para>
        /// MFA-enabled IAM users must call <c>GetSessionToken</c> and submit an MFA code that
        /// is associated with their MFA device. Using the temporary security credentials that
        /// the call returns, IAM users can then make programmatic calls to API operations that
        /// require MFA authentication. An incorrect MFA code causes the API to return an access
        /// denied error. For a comparison of <c>GetSessionToken</c> with the other API operations
        /// that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// No permissions are required for users to perform this operation. The purpose of the
        /// <c>sts:GetSessionToken</c> operation is to authenticate the user using MFA. You cannot
        /// use policies to control authentication operations. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_control-access_getsessiontoken.html">Permissions
        /// for GetSessionToken</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// The <c>GetSessionToken</c> operation must be called by using the long-term Amazon
        /// Web Services security credentials of an IAM user. Credentials that are created by
        /// IAM users are valid for the duration that you specify. This duration can range from
        /// 900 seconds (15 minutes) up to a maximum of 129,600 seconds (36 hours), with a default
        /// of 43,200 seconds (12 hours). Credentials based on account credentials can range from
        /// 900 seconds (15 minutes) up to 3,600 seconds (1 hour), with a default of 1 hour. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>GetSessionToken</c> can be used to
        /// make API calls to any Amazon Web Services service with the following exceptions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You cannot call any IAM API operations unless MFA authentication information is included
        /// in the request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You cannot call any STS API <i>except</i> <c>AssumeRole</c>, <c>GetCallerIdentity</c>,
        /// <c>GetScopedCredentials</c>, <c>GetWebIdentityToken</c>, or <c>GetDelegatedAccessToken</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The credentials that <c>GetSessionToken</c> returns are based on permissions associated
        /// with the IAM user whose credentials were used to call the operation. The temporary
        /// credentials have the same permissions as the IAM user.
        /// </para>
        ///  <note> 
        /// <para>
        /// Although it is possible to call <c>GetSessionToken</c> using the security credentials
        /// of an Amazon Web Services account root user rather than an IAM user, we do not recommend
        /// it. If <c>GetSessionToken</c> is called using root user credentials, the temporary
        /// credentials have root user permissions. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html#lock-away-credentials">Safeguard
        /// your root user credentials and don't use them for everyday tasks</a> in the <i>IAM
        /// User Guide</i> 
        /// </para>
        ///  </note> 
        /// <para>
        /// For more information about using <c>GetSessionToken</c> to create temporary credentials,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_getsessiontoken">Temporary
        /// Credentials for Users in Untrusted Environments</a> in the <i>IAM User Guide</i>.
        /// 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSessionToken service method.</param>
        /// <returns>The response from the GetSessionToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetSessionToken">REST API Reference for GetSessionToken Operation</seealso>
        public virtual GetSessionTokenResponse GetSessionToken(GetSessionTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSessionTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSessionTokenResponseUnmarshaller.Instance;

            return Invoke<GetSessionTokenResponse>(request, options);
        }
#else
        internal virtual GetSessionTokenResponse GetSessionToken(GetSessionTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSessionTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSessionTokenResponseUnmarshaller.Instance;

            return Invoke<GetSessionTokenResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a set of temporary credentials for an Amazon Web Services account or IAM user.
        /// The credentials consist of an access key ID, a secret access key, and a security token.
        /// Typically, you use <c>GetSessionToken</c> if you want to use MFA to protect programmatic
        /// calls to specific Amazon Web Services API operations like Amazon EC2 <c>StopInstances</c>.
        /// 
        ///  
        /// <para>
        /// MFA-enabled IAM users must call <c>GetSessionToken</c> and submit an MFA code that
        /// is associated with their MFA device. Using the temporary security credentials that
        /// the call returns, IAM users can then make programmatic calls to API operations that
        /// require MFA authentication. An incorrect MFA code causes the API to return an access
        /// denied error. For a comparison of <c>GetSessionToken</c> with the other API operations
        /// that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// No permissions are required for users to perform this operation. The purpose of the
        /// <c>sts:GetSessionToken</c> operation is to authenticate the user using MFA. You cannot
        /// use policies to control authentication operations. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_control-access_getsessiontoken.html">Permissions
        /// for GetSessionToken</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// The <c>GetSessionToken</c> operation must be called by using the long-term Amazon
        /// Web Services security credentials of an IAM user. Credentials that are created by
        /// IAM users are valid for the duration that you specify. This duration can range from
        /// 900 seconds (15 minutes) up to a maximum of 129,600 seconds (36 hours), with a default
        /// of 43,200 seconds (12 hours). Credentials based on account credentials can range from
        /// 900 seconds (15 minutes) up to 3,600 seconds (1 hour), with a default of 1 hour. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>GetSessionToken</c> can be used to
        /// make API calls to any Amazon Web Services service with the following exceptions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You cannot call any IAM API operations unless MFA authentication information is included
        /// in the request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You cannot call any STS API <i>except</i> <c>AssumeRole</c>, <c>GetCallerIdentity</c>,
        /// <c>GetScopedCredentials</c>, <c>GetWebIdentityToken</c>, or <c>GetDelegatedAccessToken</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The credentials that <c>GetSessionToken</c> returns are based on permissions associated
        /// with the IAM user whose credentials were used to call the operation. The temporary
        /// credentials have the same permissions as the IAM user.
        /// </para>
        ///  <note> 
        /// <para>
        /// Although it is possible to call <c>GetSessionToken</c> using the security credentials
        /// of an Amazon Web Services account root user rather than an IAM user, we do not recommend
        /// it. If <c>GetSessionToken</c> is called using root user credentials, the temporary
        /// credentials have root user permissions. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html#lock-away-credentials">Safeguard
        /// your root user credentials and don't use them for everyday tasks</a> in the <i>IAM
        /// User Guide</i> 
        /// </para>
        ///  </note> 
        /// <para>
        /// For more information about using <c>GetSessionToken</c> to create temporary credentials,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_getsessiontoken">Temporary
        /// Credentials for Users in Untrusted Environments</a> in the <i>IAM User Guide</i>.
        /// 
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSessionToken service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSessionToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetSessionToken">REST API Reference for GetSessionToken Operation</seealso>
        public virtual Task<GetSessionTokenResponse> GetSessionTokenAsync(GetSessionTokenRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSessionTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSessionTokenResponseUnmarshaller.Instance;

            return InvokeAsync<GetSessionTokenResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a set of temporary credentials for an Amazon Web Services account or IAM user.
        /// The credentials consist of an access key ID, a secret access key, and a security token.
        /// Typically, you use <c>GetSessionToken</c> if you want to use MFA to protect programmatic
        /// calls to specific Amazon Web Services API operations like Amazon EC2 <c>StopInstances</c>.
        /// 
        ///  
        /// <para>
        /// MFA-enabled IAM users must call <c>GetSessionToken</c> and submit an MFA code that
        /// is associated with their MFA device. Using the temporary security credentials that
        /// the call returns, IAM users can then make programmatic calls to API operations that
        /// require MFA authentication. An incorrect MFA code causes the API to return an access
        /// denied error. For a comparison of <c>GetSessionToken</c> with the other API operations
        /// that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// No permissions are required for users to perform this operation. The purpose of the
        /// <c>sts:GetSessionToken</c> operation is to authenticate the user using MFA. You cannot
        /// use policies to control authentication operations. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_control-access_getsessiontoken.html">Permissions
        /// for GetSessionToken</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// The <c>GetSessionToken</c> operation must be called by using the long-term Amazon
        /// Web Services security credentials of an IAM user. Credentials that are created by
        /// IAM users are valid for the duration that you specify. This duration can range from
        /// 900 seconds (15 minutes) up to a maximum of 129,600 seconds (36 hours), with a default
        /// of 43,200 seconds (12 hours). Credentials based on account credentials can range from
        /// 900 seconds (15 minutes) up to 3,600 seconds (1 hour), with a default of 1 hour. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>GetSessionToken</c> can be used to
        /// make API calls to any Amazon Web Services service with the following exceptions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You cannot call any IAM API operations unless MFA authentication information is included
        /// in the request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You cannot call any STS API <i>except</i> <c>AssumeRole</c>, <c>GetCallerIdentity</c>,
        /// <c>GetScopedCredentials</c>, <c>GetWebIdentityToken</c>, or <c>GetDelegatedAccessToken</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The credentials that <c>GetSessionToken</c> returns are based on permissions associated
        /// with the IAM user whose credentials were used to call the operation. The temporary
        /// credentials have the same permissions as the IAM user.
        /// </para>
        ///  <note> 
        /// <para>
        /// Although it is possible to call <c>GetSessionToken</c> using the security credentials
        /// of an Amazon Web Services account root user rather than an IAM user, we do not recommend
        /// it. If <c>GetSessionToken</c> is called using root user credentials, the temporary
        /// credentials have root user permissions. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html#lock-away-credentials">Safeguard
        /// your root user credentials and don't use them for everyday tasks</a> in the <i>IAM
        /// User Guide</i> 
        /// </para>
        ///  </note> 
        /// <para>
        /// For more information about using <c>GetSessionToken</c> to create temporary credentials,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_getsessiontoken">Temporary
        /// Credentials for Users in Untrusted Environments</a> in the <i>IAM User Guide</i>.
        /// 
        /// </para>
        /// </summary>
        /// <returns>The response from the GetSessionToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetSessionToken">REST API Reference for GetSessionToken Operation</seealso>
        public virtual GetSessionTokenResponse GetSessionToken()
        {
            return GetSessionToken(new GetSessionTokenRequest());
        }
#else
        internal virtual GetSessionTokenResponse GetSessionToken()
        {
            return GetSessionToken(new GetSessionTokenRequest());
        }
#endif

        /// <summary>
        /// Returns a set of temporary credentials for an Amazon Web Services account or IAM user.
        /// The credentials consist of an access key ID, a secret access key, and a security token.
        /// Typically, you use <c>GetSessionToken</c> if you want to use MFA to protect programmatic
        /// calls to specific Amazon Web Services API operations like Amazon EC2 <c>StopInstances</c>.
        /// 
        ///  
        /// <para>
        /// MFA-enabled IAM users must call <c>GetSessionToken</c> and submit an MFA code that
        /// is associated with their MFA device. Using the temporary security credentials that
        /// the call returns, IAM users can then make programmatic calls to API operations that
        /// require MFA authentication. An incorrect MFA code causes the API to return an access
        /// denied error. For a comparison of <c>GetSessionToken</c> with the other API operations
        /// that produce temporary credentials, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html">Requesting
        /// Temporary Security Credentials</a> and <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_sts-comparison.html">Compare
        /// STS credentials</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// No permissions are required for users to perform this operation. The purpose of the
        /// <c>sts:GetSessionToken</c> operation is to authenticate the user using MFA. You cannot
        /// use policies to control authentication operations. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_control-access_getsessiontoken.html">Permissions
        /// for GetSessionToken</a> in the <i>IAM User Guide</i>.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>Session Duration</b> 
        /// </para>
        ///  
        /// <para>
        /// The <c>GetSessionToken</c> operation must be called by using the long-term Amazon
        /// Web Services security credentials of an IAM user. Credentials that are created by
        /// IAM users are valid for the duration that you specify. This duration can range from
        /// 900 seconds (15 minutes) up to a maximum of 129,600 seconds (36 hours), with a default
        /// of 43,200 seconds (12 hours). Credentials based on account credentials can range from
        /// 900 seconds (15 minutes) up to 3,600 seconds (1 hour), with a default of 1 hour. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Permissions</b> 
        /// </para>
        ///  
        /// <para>
        /// The temporary security credentials created by <c>GetSessionToken</c> can be used to
        /// make API calls to any Amazon Web Services service with the following exceptions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You cannot call any IAM API operations unless MFA authentication information is included
        /// in the request.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You cannot call any STS API <i>except</i> <c>AssumeRole</c>, <c>GetCallerIdentity</c>,
        /// <c>GetScopedCredentials</c>, <c>GetWebIdentityToken</c>, or <c>GetDelegatedAccessToken</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The credentials that <c>GetSessionToken</c> returns are based on permissions associated
        /// with the IAM user whose credentials were used to call the operation. The temporary
        /// credentials have the same permissions as the IAM user.
        /// </para>
        ///  <note> 
        /// <para>
        /// Although it is possible to call <c>GetSessionToken</c> using the security credentials
        /// of an Amazon Web Services account root user rather than an IAM user, we do not recommend
        /// it. If <c>GetSessionToken</c> is called using root user credentials, the temporary
        /// credentials have root user permissions. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/best-practices.html#lock-away-credentials">Safeguard
        /// your root user credentials and don't use them for everyday tasks</a> in the <i>IAM
        /// User Guide</i> 
        /// </para>
        ///  </note> 
        /// <para>
        /// For more information about using <c>GetSessionToken</c> to create temporary credentials,
        /// see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_request.html#api_getsessiontoken">Temporary
        /// Credentials for Users in Untrusted Environments</a> in the <i>IAM User Guide</i>.
        /// 
        /// </para>
        /// </summary>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSessionToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.RegionDisabledException">
        /// STS is not activated in the requested region for the account that is being asked to
        /// generate credentials. The account administrator must use the IAM console to activate
        /// STS in that region. For more information, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/id_credentials_temp_enable-regions.html#sts-regions-activate-deactivate">Activating
        /// and Deactivating STS in an Amazon Web Services Region</a> in the <i>IAM User Guide</i>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetSessionToken">REST API Reference for GetSessionToken Operation</seealso>
        public virtual Task<GetSessionTokenResponse> GetSessionTokenAsync(System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            return GetSessionTokenAsync(new GetSessionTokenRequest(), cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the trust bundles for a workload identity provider. Relying parties use a
        /// trust bundle to verify the X509-SVIDs and JWT-SVIDs of the workloads of that provider.
        /// For more information, see <a>GetCertificate</a> and <a>GetWebIdentityToken</a>.
        /// 
        ///  
        /// <para>
        /// A trust bundle contains the public keys that the provider currently publishes. Amazon
        /// Web Services STS publishes the key of a new signer before the signer starts signing.
        /// After a signer stops signing, Amazon Web Services STS continues to publish its key
        /// for at least as long as any certificate or token that it signed is valid. Get the
        /// trust bundle again at the interval in its <c>spiffe_refresh_hint</c> value, and trust
        /// every key that it contains. If the provider has no signers, the trust bundle contains
        /// no keys.
        /// </para>
        ///  
        /// <para>
        /// You can get the trust bundles for a provider that your account owns. For a provider
        /// that an organization owns, you can get its trust bundles from any account in that
        /// organization. If you specify a provider that doesn't exist or that is outside that
        /// scope, the request fails with <c>ResourceNotFoundException</c>.
        /// </para>
        ///  
        /// <para>
        /// You can call <c>GetTrustBundles</c> with long-term or temporary credentials. You must
        /// have permission for the <c>sts:GetTrustBundles</c> action. The action doesn't support
        /// resource-level permissions.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetTrustBundles</c> API is not available on the STS global endpoint. Send requests
        /// to an STS endpoint in an Amazon Web Services Region.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTrustBundles service method.</param>
        /// <returns>The response from the GetTrustBundles service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist, or you don't have access to it. Verify that
        /// the resource identifier is correct and that you have permission to access the resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetTrustBundles">REST API Reference for GetTrustBundles Operation</seealso>
        public virtual GetTrustBundlesResponse GetTrustBundles(GetTrustBundlesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTrustBundlesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTrustBundlesResponseUnmarshaller.Instance;

            return Invoke<GetTrustBundlesResponse>(request, options);
        }
#else
        internal virtual GetTrustBundlesResponse GetTrustBundles(GetTrustBundlesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTrustBundlesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTrustBundlesResponseUnmarshaller.Instance;

            return Invoke<GetTrustBundlesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the trust bundles for a workload identity provider. Relying parties use a
        /// trust bundle to verify the X509-SVIDs and JWT-SVIDs of the workloads of that provider.
        /// For more information, see <a>GetCertificate</a> and <a>GetWebIdentityToken</a>.
        /// 
        ///  
        /// <para>
        /// A trust bundle contains the public keys that the provider currently publishes. Amazon
        /// Web Services STS publishes the key of a new signer before the signer starts signing.
        /// After a signer stops signing, Amazon Web Services STS continues to publish its key
        /// for at least as long as any certificate or token that it signed is valid. Get the
        /// trust bundle again at the interval in its <c>spiffe_refresh_hint</c> value, and trust
        /// every key that it contains. If the provider has no signers, the trust bundle contains
        /// no keys.
        /// </para>
        ///  
        /// <para>
        /// You can get the trust bundles for a provider that your account owns. For a provider
        /// that an organization owns, you can get its trust bundles from any account in that
        /// organization. If you specify a provider that doesn't exist or that is outside that
        /// scope, the request fails with <c>ResourceNotFoundException</c>.
        /// </para>
        ///  
        /// <para>
        /// You can call <c>GetTrustBundles</c> with long-term or temporary credentials. You must
        /// have permission for the <c>sts:GetTrustBundles</c> action. The action doesn't support
        /// resource-level permissions.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetTrustBundles</c> API is not available on the STS global endpoint. Send requests
        /// to an STS endpoint in an Amazon Web Services Region.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTrustBundles service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTrustBundles service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.ResourceNotFoundException">
        /// The specified resource doesn't exist, or you don't have access to it. Verify that
        /// the resource identifier is correct and that you have permission to access the resource.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetTrustBundles">REST API Reference for GetTrustBundles Operation</seealso>
        public virtual Task<GetTrustBundlesResponse> GetTrustBundlesAsync(GetTrustBundlesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTrustBundlesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTrustBundlesResponseUnmarshaller.Instance;

            return InvokeAsync<GetTrustBundlesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns a signed JSON Web Token (JWT) that represents the calling Amazon Web Services
        /// identity or, if you set <c>SubjectMode</c> to <c>OriginIdentity</c>, the human user
        /// or workload on whose behalf the calling session acts. The returned JWT can be used
        /// to authenticate with external services that support OIDC discovery. The token is signed
        /// by Amazon Web Services STS and can be publicly verified using the verification keys
        /// published at the issuer's JWKS endpoint.
        /// 
        ///  
        /// <para>
        /// For a token of type <c>AWSIdentity</c> (the default), the <c>sub</c> (subject) claim
        /// contains the identity that <c>SubjectMode</c> selects. Whichever subject mode you
        /// use, the <c>principal_id</c> claim under the <c>https://sts.amazonaws.com/</c> namespace
        /// contains the ARN of the principal that requested the token, when that principal has
        /// an ARN. For a role session, this is the ARN of the role.
        /// </para>
        ///  
        /// <para>
        /// If you set <c>TokenType</c> to <c>JWT_SVID</c>, Amazon Web Services STS instead returns
        /// a JWT SPIFFE Verifiable Identity Document (JWT-SVID) for the workload identity of
        /// the calling session. You can request a JWT-SVID only with temporary credentials for
        /// a role session that has a workload identity, and the workload identity provider must
        /// use the SPIFFE naming scheme. Amazon Web Services STS sets the <c>sub</c> claim to
        /// the SPIFFE ID of the workload and the <c>iss</c> claim from the workload identity
        /// provider, and signs the token with the JWT signer of the provider.
        /// </para>
        ///  
        /// <para>
        /// A JWT-SVID contains only the <c>sub</c>, <c>aud</c>, <c>iss</c>, <c>iat</c>, <c>exp</c>,
        /// and <c>jti</c> claims. You must specify exactly one audience for a JWT-SVID, and you
        /// can't specify <c>Tags</c>.
        /// </para>
        ///  
        /// <para>
        /// The <c>iss</c> claim of a JWT-SVID identifies a public issuer endpoint that publishes
        /// OpenID Connect (OIDC) discovery metadata and a JSON Web Key Set (JWKS) for the provider.
        /// Services that verify the token (relying parties) can verify a JWT-SVID through standard
        /// OIDC discovery from the <c>iss</c> value, in the same way as a token of type <c>AWSIdentity</c>.
        /// They can also verify it with the trust bundle that <a>GetTrustBundles</a> returns.
        /// </para>
        ///  
        /// <para>
        ///  <c>TokenType</c> is mutually exclusive with <c>SubjectMode</c> and <c>Scope</c>.
        /// If you specify <c>TokenType</c>, with either value, you can't also specify <c>SubjectMode</c>
        /// or <c>Scope</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetWebIdentityToken</c> API is not available on the STS Global endpoint.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetWebIdentityToken service method.</param>
        /// <returns>The response from the GetWebIdentityToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.JWTPayloadSizeExceededException">
        /// The requested token payload size exceeds the maximum allowed size. Reduce the number
        /// of request tags included in the <c>GetWebIdentityToken</c> API call to reduce the
        /// token payload size.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.OutboundWebIdentityFederationDisabledException">
        /// The outbound web identity federation feature is not enabled for this account. To use
        /// this feature, you must first enable it through the Amazon Web Services Management
        /// Console or API.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionalSignerUnavailableException">
        /// The workload identity provider has a signer of the requested type, but no signer in
        /// the Amazon Web Services Region that you sent the request to can sign it right now.
        /// This can happen for the following reasons:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// The signer isn't active yet. A newly added signer doesn't start signing until its
        /// scheduled start time. Retry the request after that time.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The certificate authority (CA) that the signer uses for <c>GetCertificate</c> can't
        /// issue certificates in this Region, for example because you disabled the CA, it expired,
        /// or it doesn't exist in this Region. Make sure that the signing CA is active and properly
        /// configured, or ask your administrator to check its status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The account that owns the workload identity provider for <c>GetCertificate</c> isn't
        /// active. For example, the account is suspended or closed.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.SessionDurationEscalationException">
        /// The requested token duration would extend the session beyond its original expiration
        /// time. You cannot use this operation to extend the lifetime of a session beyond what
        /// was granted when the session was originally created.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.SignerNotConfiguredException">
        /// The workload identity provider for the calling session doesn't have a signer for the
        /// type of credential that you requested. To call <c>GetCertificate</c>, the provider
        /// must have an X.509 signer. To call <c>GetWebIdentityToken</c> with a <c>TokenType</c>
        /// of <c>JWT_SVID</c>, the provider must have a JWT signer. Add a signer of that type
        /// to the provider, or ask your administrator to add one, and then retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetWebIdentityToken">REST API Reference for GetWebIdentityToken Operation</seealso>
        public virtual GetWebIdentityTokenResponse GetWebIdentityToken(GetWebIdentityTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetWebIdentityTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetWebIdentityTokenResponseUnmarshaller.Instance;

            return Invoke<GetWebIdentityTokenResponse>(request, options);
        }
#else
        internal virtual GetWebIdentityTokenResponse GetWebIdentityToken(GetWebIdentityTokenRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetWebIdentityTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetWebIdentityTokenResponseUnmarshaller.Instance;

            return Invoke<GetWebIdentityTokenResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns a signed JSON Web Token (JWT) that represents the calling Amazon Web Services
        /// identity or, if you set <c>SubjectMode</c> to <c>OriginIdentity</c>, the human user
        /// or workload on whose behalf the calling session acts. The returned JWT can be used
        /// to authenticate with external services that support OIDC discovery. The token is signed
        /// by Amazon Web Services STS and can be publicly verified using the verification keys
        /// published at the issuer's JWKS endpoint.
        /// 
        ///  
        /// <para>
        /// For a token of type <c>AWSIdentity</c> (the default), the <c>sub</c> (subject) claim
        /// contains the identity that <c>SubjectMode</c> selects. Whichever subject mode you
        /// use, the <c>principal_id</c> claim under the <c>https://sts.amazonaws.com/</c> namespace
        /// contains the ARN of the principal that requested the token, when that principal has
        /// an ARN. For a role session, this is the ARN of the role.
        /// </para>
        ///  
        /// <para>
        /// If you set <c>TokenType</c> to <c>JWT_SVID</c>, Amazon Web Services STS instead returns
        /// a JWT SPIFFE Verifiable Identity Document (JWT-SVID) for the workload identity of
        /// the calling session. You can request a JWT-SVID only with temporary credentials for
        /// a role session that has a workload identity, and the workload identity provider must
        /// use the SPIFFE naming scheme. Amazon Web Services STS sets the <c>sub</c> claim to
        /// the SPIFFE ID of the workload and the <c>iss</c> claim from the workload identity
        /// provider, and signs the token with the JWT signer of the provider.
        /// </para>
        ///  
        /// <para>
        /// A JWT-SVID contains only the <c>sub</c>, <c>aud</c>, <c>iss</c>, <c>iat</c>, <c>exp</c>,
        /// and <c>jti</c> claims. You must specify exactly one audience for a JWT-SVID, and you
        /// can't specify <c>Tags</c>.
        /// </para>
        ///  
        /// <para>
        /// The <c>iss</c> claim of a JWT-SVID identifies a public issuer endpoint that publishes
        /// OpenID Connect (OIDC) discovery metadata and a JSON Web Key Set (JWKS) for the provider.
        /// Services that verify the token (relying parties) can verify a JWT-SVID through standard
        /// OIDC discovery from the <c>iss</c> value, in the same way as a token of type <c>AWSIdentity</c>.
        /// They can also verify it with the trust bundle that <a>GetTrustBundles</a> returns.
        /// </para>
        ///  
        /// <para>
        ///  <c>TokenType</c> is mutually exclusive with <c>SubjectMode</c> and <c>Scope</c>.
        /// If you specify <c>TokenType</c>, with either value, you can't also specify <c>SubjectMode</c>
        /// or <c>Scope</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>GetWebIdentityToken</c> API is not available on the STS Global endpoint.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetWebIdentityToken service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetWebIdentityToken service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.JWTPayloadSizeExceededException">
        /// The requested token payload size exceeds the maximum allowed size. Reduce the number
        /// of request tags included in the <c>GetWebIdentityToken</c> API call to reduce the
        /// token payload size.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.OutboundWebIdentityFederationDisabledException">
        /// The outbound web identity federation feature is not enabled for this account. To use
        /// this feature, you must first enable it through the Amazon Web Services Management
        /// Console or API.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.RegionalSignerUnavailableException">
        /// The workload identity provider has a signer of the requested type, but no signer in
        /// the Amazon Web Services Region that you sent the request to can sign it right now.
        /// This can happen for the following reasons:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// The signer isn't active yet. A newly added signer doesn't start signing until its
        /// scheduled start time. Retry the request after that time.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The certificate authority (CA) that the signer uses for <c>GetCertificate</c> can't
        /// issue certificates in this Region, for example because you disabled the CA, it expired,
        /// or it doesn't exist in this Region. Make sure that the signing CA is active and properly
        /// configured, or ask your administrator to check its status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The account that owns the workload identity provider for <c>GetCertificate</c> isn't
        /// active. For example, the account is suspended or closed.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.SessionDurationEscalationException">
        /// The requested token duration would extend the session beyond its original expiration
        /// time. You cannot use this operation to extend the lifetime of a session beyond what
        /// was granted when the session was originally created.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.SignerNotConfiguredException">
        /// The workload identity provider for the calling session doesn't have a signer for the
        /// type of credential that you requested. To call <c>GetCertificate</c>, the provider
        /// must have an X.509 signer. To call <c>GetWebIdentityToken</c> with a <c>TokenType</c>
        /// of <c>JWT_SVID</c>, the provider must have a JWT signer. Add a signer of that type
        /// to the provider, or ask your administrator to add one, and then retry the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/GetWebIdentityToken">REST API Reference for GetWebIdentityToken Operation</seealso>
        public virtual Task<GetWebIdentityTokenResponse> GetWebIdentityTokenAsync(GetWebIdentityTokenRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetWebIdentityTokenRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetWebIdentityTokenResponseUnmarshaller.Instance;

            return InvokeAsync<GetWebIdentityTokenResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Issues a workload identity context for a workload that an Amazon Web Services service
        /// runs for you. The service passes the context to <a>AssumeRole</a> in <c>ProvidedContexts</c>
        /// to get temporary security credentials for the workload. The resulting role session
        /// has the workload identity. If the workload identity provider uses the SPIFFE naming
        /// scheme, your workload can then call <a>GetCertificate</a>, or <a>GetWebIdentityToken</a>
        /// with a <c>TokenType</c> of <c>JWT_SVID</c>.
        /// 
        ///  
        /// <para>
        /// Amazon Web Services services that run workloads call this operation with their own
        /// service credentials. You don't call it yourself. The service describes the workload
        /// in an attestation document, and names a workload identity template in <c>WorkloadIdentityTemplateArn</c>.
        /// Amazon Web Services STS builds the identity of the workload from the template and
        /// the attested values.
        /// </para>
        ///  
        /// <para>
        /// The service must also name the account and the resource that it acts for, which Amazon
        /// Web Services STS makes available as the <c>aws:SourceAccount</c> and <c>aws:SourceArn</c>
        /// condition keys. For a template that an account owns, the source account must be that
        /// account. For one that an organization owns, the source account must be a member of
        /// that organization.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS issues the context only if the template has an attestation
        /// policy, and that policy allows the calling service to issue it for the attested values.
        /// The attestation policy sees each attested value as a condition key whose name begins
        /// with <c>aws:WorkloadAttestation/aws/</c>. If the policy doesn't allow the request,
        /// or the template doesn't exist, the request fails with <c>AccessDenied</c>.
        /// </para>
        ///  
        /// <para>
        /// A context can be redeemed only by the service that requested it, with the same source
        /// account and source ARN, only for the role in <c>TargetRoleArn</c>, and only until
        /// <c>Expiration</c>. The role session that <c>AssumeRole</c> returns ends no later than
        /// <c>SessionExpiration</c>. The trust policy of the role must allow the <c>sts:AssumeRole</c>
        /// action for the calling service.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>IssueWorkloadIdentityContext</c> API is not available on the STS global endpoint
        /// or in every partition. Send requests to an STS endpoint in an Amazon Web Services
        /// Region where the API is available.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueWorkloadIdentityContext service method.</param>
        /// <returns>The response from the IssueWorkloadIdentityContext service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidAttestationDocumentException">
        /// Amazon Web Services STS can't use the attestation document in the request. The <c>reason</c>
        /// member says why. Correct the attestation document and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidWorkloadIdentityConfigurationException">
        /// Amazon Web Services STS can't issue a workload identity context because the workload
        /// identity template or workload identity provider has a configuration that Amazon Web
        /// Services STS can't use, or that doesn't work with the values in the request. The <c>reason</c>
        /// member says why. Ask the administrator of the resource to correct it, and then retry
        /// the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/IssueWorkloadIdentityContext">REST API Reference for IssueWorkloadIdentityContext Operation</seealso>
        public virtual IssueWorkloadIdentityContextResponse IssueWorkloadIdentityContext(IssueWorkloadIdentityContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueWorkloadIdentityContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueWorkloadIdentityContextResponseUnmarshaller.Instance;

            return Invoke<IssueWorkloadIdentityContextResponse>(request, options);
        }
#else
        internal virtual IssueWorkloadIdentityContextResponse IssueWorkloadIdentityContext(IssueWorkloadIdentityContextRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueWorkloadIdentityContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueWorkloadIdentityContextResponseUnmarshaller.Instance;

            return Invoke<IssueWorkloadIdentityContextResponse>(request, options);
        }
#endif

        /// <summary>
        /// Issues a workload identity context for a workload that an Amazon Web Services service
        /// runs for you. The service passes the context to <a>AssumeRole</a> in <c>ProvidedContexts</c>
        /// to get temporary security credentials for the workload. The resulting role session
        /// has the workload identity. If the workload identity provider uses the SPIFFE naming
        /// scheme, your workload can then call <a>GetCertificate</a>, or <a>GetWebIdentityToken</a>
        /// with a <c>TokenType</c> of <c>JWT_SVID</c>.
        /// 
        ///  
        /// <para>
        /// Amazon Web Services services that run workloads call this operation with their own
        /// service credentials. You don't call it yourself. The service describes the workload
        /// in an attestation document, and names a workload identity template in <c>WorkloadIdentityTemplateArn</c>.
        /// Amazon Web Services STS builds the identity of the workload from the template and
        /// the attested values.
        /// </para>
        ///  
        /// <para>
        /// The service must also name the account and the resource that it acts for, which Amazon
        /// Web Services STS makes available as the <c>aws:SourceAccount</c> and <c>aws:SourceArn</c>
        /// condition keys. For a template that an account owns, the source account must be that
        /// account. For one that an organization owns, the source account must be a member of
        /// that organization.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services STS issues the context only if the template has an attestation
        /// policy, and that policy allows the calling service to issue it for the attested values.
        /// The attestation policy sees each attested value as a condition key whose name begins
        /// with <c>aws:WorkloadAttestation/aws/</c>. If the policy doesn't allow the request,
        /// or the template doesn't exist, the request fails with <c>AccessDenied</c>.
        /// </para>
        ///  
        /// <para>
        /// A context can be redeemed only by the service that requested it, with the same source
        /// account and source ARN, only for the role in <c>TargetRoleArn</c>, and only until
        /// <c>Expiration</c>. The role session that <c>AssumeRole</c> returns ends no later than
        /// <c>SessionExpiration</c>. The trust policy of the role must allow the <c>sts:AssumeRole</c>
        /// action for the calling service.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>IssueWorkloadIdentityContext</c> API is not available on the STS global endpoint
        /// or in every partition. Send requests to an STS endpoint in an Amazon Web Services
        /// Region where the API is available.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueWorkloadIdentityContext service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the IssueWorkloadIdentityContext service method, as returned by SecurityTokenService.</returns>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidAttestationDocumentException">
        /// Amazon Web Services STS can't use the attestation document in the request. The <c>reason</c>
        /// member says why. Correct the attestation document and then retry the request.
        /// </exception>
        /// <exception cref="Amazon.SecurityToken.Model.InvalidWorkloadIdentityConfigurationException">
        /// Amazon Web Services STS can't issue a workload identity context because the workload
        /// identity template or workload identity provider has a configuration that Amazon Web
        /// Services STS can't use, or that doesn't work with the values in the request. The <c>reason</c>
        /// member says why. Ask the administrator of the resource to correct it, and then retry
        /// the request.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/sts-2011-06-15/IssueWorkloadIdentityContext">REST API Reference for IssueWorkloadIdentityContext Operation</seealso>
        public virtual Task<IssueWorkloadIdentityContextResponse> IssueWorkloadIdentityContextAsync(IssueWorkloadIdentityContextRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueWorkloadIdentityContextRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueWorkloadIdentityContextResponseUnmarshaller.Instance;

            return InvokeAsync<IssueWorkloadIdentityContextResponse>(request, options, cancellationToken);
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
