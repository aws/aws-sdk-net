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
using Amazon.Account.Model;
using Amazon.Account.Model.Internal.MarshallTransformations;
using Amazon.Account.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.Account
{
    /// <summary>
    /// <para>Implementation for accessing Account</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Amazon Web Services Account Management provides operations to view and modify the
    /// settings of an Amazon Web Services account. You can manage the account name and the
    /// primary contact information, and verify the contact phone number. You can also set
    /// the alternate contacts for billing, operations, and security. You can update the primary
    /// email address and control the Amazon Web Services Regions available to the account.
    /// 
    ///  
    /// <para>
    /// By default, an operation applies to the account that calls it. If you are in an Organizations
    /// management account or a delegated administrator account, you can specify the account
    /// ID of a member account in the same organization.
    /// </para>
    /// </summary>
    public partial class AmazonAccountClient : AmazonServiceClient, IAmazonAccount
    {
        private static IServiceMetadata serviceMetadata = new AmazonAccountMetadata();
        private IAccountPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IAccountPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new AccountPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonAccountClient with the credentials loaded from the application's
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
        public AmazonAccountClient() : base(new AmazonAccountConfig()) { }

        /// <summary>
        /// Constructs AmazonAccountClient with the credentials loaded from the application's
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
        public AmazonAccountClient(RegionEndpoint region) : base(new AmazonAccountConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonAccountClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonAccountClient Configuration Object</param>
        public AmazonAccountClient(AmazonAccountConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonAccountClient(AWSCredentials credentials)
            : this(credentials, new AmazonAccountConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAccountClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonAccountConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Credentials and an
        /// AmazonAccountClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonAccountClient Configuration Object</param>
        public AmazonAccountClient(AWSCredentials credentials, AmazonAccountConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonAccountClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAccountConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAccountClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonAccountConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAccountClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonAccountClient Configuration Object</param>
        public AmazonAccountClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonAccountConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonAccountClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAccountConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonAccountClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonAccountConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonAccountClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonAccountClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonAccountClient Configuration Object</param>
        public AmazonAccountClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonAccountConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAccountEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonAccountAuthSchemeHandler());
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
        /// Accepts the request that originated from <a>StartPrimaryEmailUpdate</a> to update
        /// the primary email address (also known as the root user email address) for the specified
        /// account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptPrimaryEmailUpdate service method.</param>
        /// <returns>The response from the AcceptPrimaryEmailUpdate service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/AcceptPrimaryEmailUpdate">REST API Reference for AcceptPrimaryEmailUpdate Operation</seealso>
        public virtual AcceptPrimaryEmailUpdateResponse AcceptPrimaryEmailUpdate(AcceptPrimaryEmailUpdateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptPrimaryEmailUpdateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptPrimaryEmailUpdateResponseUnmarshaller.Instance;

            return Invoke<AcceptPrimaryEmailUpdateResponse>(request, options);
        }
#else
        internal virtual AcceptPrimaryEmailUpdateResponse AcceptPrimaryEmailUpdate(AcceptPrimaryEmailUpdateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptPrimaryEmailUpdateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptPrimaryEmailUpdateResponseUnmarshaller.Instance;

            return Invoke<AcceptPrimaryEmailUpdateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts the request that originated from <a>StartPrimaryEmailUpdate</a> to update
        /// the primary email address (also known as the root user email address) for the specified
        /// account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptPrimaryEmailUpdate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptPrimaryEmailUpdate service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/AcceptPrimaryEmailUpdate">REST API Reference for AcceptPrimaryEmailUpdate Operation</seealso>
        public virtual Task<AcceptPrimaryEmailUpdateResponse> AcceptPrimaryEmailUpdateAsync(AcceptPrimaryEmailUpdateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptPrimaryEmailUpdateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptPrimaryEmailUpdateResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptPrimaryEmailUpdateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified alternate contact from an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the alternate contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-alternate.html">Update
        /// the alternate contacts for your Amazon Web Services account</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Before you can update the alternate contact information for an Amazon Web Services
        /// account that is managed by Organizations, you must first enable integration between
        /// Amazon Web Services Account Management and Organizations. For more information, see
        /// <a href="https://docs.aws.amazon.com/accounts/latest/reference/using-orgs-trusted-access.html">Enable
        /// trusted access for Amazon Web Services Account Management</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAlternateContact service method.</param>
        /// <returns>The response from the DeleteAlternateContact service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/DeleteAlternateContact">REST API Reference for DeleteAlternateContact Operation</seealso>
        public virtual DeleteAlternateContactResponse DeleteAlternateContact(DeleteAlternateContactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAlternateContactResponseUnmarshaller.Instance;

            return Invoke<DeleteAlternateContactResponse>(request, options);
        }
#else
        internal virtual DeleteAlternateContactResponse DeleteAlternateContact(DeleteAlternateContactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAlternateContactResponseUnmarshaller.Instance;

            return Invoke<DeleteAlternateContactResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified alternate contact from an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the alternate contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-alternate.html">Update
        /// the alternate contacts for your Amazon Web Services account</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Before you can update the alternate contact information for an Amazon Web Services
        /// account that is managed by Organizations, you must first enable integration between
        /// Amazon Web Services Account Management and Organizations. For more information, see
        /// <a href="https://docs.aws.amazon.com/accounts/latest/reference/using-orgs-trusted-access.html">Enable
        /// trusted access for Amazon Web Services Account Management</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAlternateContact service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAlternateContact service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/DeleteAlternateContact">REST API Reference for DeleteAlternateContact Operation</seealso>
        public virtual Task<DeleteAlternateContactResponse> DeleteAlternateContactAsync(DeleteAlternateContactRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAlternateContactResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAlternateContactResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes multi-party approval from the calling management account. This operation starts
        /// an approval session for the currently associated team and returns an HTTP 202 response.
        /// Multi-party approval stays in effect for your account until the team approves the
        /// session.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteMpaConfiguration service method.</param>
        /// <returns>The response from the DeleteMpaConfiguration service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/DeleteMpaConfiguration">REST API Reference for DeleteMpaConfiguration Operation</seealso>
        public virtual DeleteMpaConfigurationResponse DeleteMpaConfiguration(DeleteMpaConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteMpaConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteMpaConfigurationResponse>(request, options);
        }
#else
        internal virtual DeleteMpaConfigurationResponse DeleteMpaConfiguration(DeleteMpaConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteMpaConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteMpaConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes multi-party approval from the calling management account. This operation starts
        /// an approval session for the currently associated team and returns an HTTP 202 response.
        /// Multi-party approval stays in effect for your account until the team approves the
        /// session.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteMpaConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteMpaConfiguration service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/DeleteMpaConfiguration">REST API Reference for DeleteMpaConfiguration Operation</seealso>
        public virtual Task<DeleteMpaConfigurationResponse> DeleteMpaConfigurationAsync(DeleteMpaConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteMpaConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteMpaConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disables (opts-out) a particular Region for an account.
        /// 
        ///  <note> 
        /// <para>
        /// The act of disabling a Region will remove all IAM access to any resources that reside
        /// in that Region.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableRegion service method.</param>
        /// <returns>The response from the DisableRegion service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/DisableRegion">REST API Reference for DisableRegion Operation</seealso>
        public virtual DisableRegionResponse DisableRegion(DisableRegionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableRegionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableRegionResponseUnmarshaller.Instance;

            return Invoke<DisableRegionResponse>(request, options);
        }
#else
        internal virtual DisableRegionResponse DisableRegion(DisableRegionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableRegionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableRegionResponseUnmarshaller.Instance;

            return Invoke<DisableRegionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disables (opts-out) a particular Region for an account.
        /// 
        ///  <note> 
        /// <para>
        /// The act of disabling a Region will remove all IAM access to any resources that reside
        /// in that Region.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisableRegion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisableRegion service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/DisableRegion">REST API Reference for DisableRegion Operation</seealso>
        public virtual Task<DisableRegionResponse> DisableRegionAsync(DisableRegionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisableRegionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisableRegionResponseUnmarshaller.Instance;

            return InvokeAsync<DisableRegionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables (opts-in) a particular Region for an account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableRegion service method.</param>
        /// <returns>The response from the EnableRegion service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/EnableRegion">REST API Reference for EnableRegion Operation</seealso>
        public virtual EnableRegionResponse EnableRegion(EnableRegionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableRegionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableRegionResponseUnmarshaller.Instance;

            return Invoke<EnableRegionResponse>(request, options);
        }
#else
        internal virtual EnableRegionResponse EnableRegion(EnableRegionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableRegionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableRegionResponseUnmarshaller.Instance;

            return Invoke<EnableRegionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables (opts-in) a particular Region for an account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the EnableRegion service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the EnableRegion service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/EnableRegion">REST API Reference for EnableRegion Operation</seealso>
        public virtual Task<EnableRegionResponse> EnableRegionAsync(EnableRegionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = EnableRegionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = EnableRegionResponseUnmarshaller.Instance;

            return InvokeAsync<EnableRegionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves information about the specified account including its account name, account
        /// ID, account creation date and time, and account state. To use this API, an IAM user
        /// or role must have the <c>account:GetAccountInformation</c> IAM permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccountInformation service method.</param>
        /// <returns>The response from the GetAccountInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetAccountInformation">REST API Reference for GetAccountInformation Operation</seealso>
        public virtual GetAccountInformationResponse GetAccountInformation(GetAccountInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccountInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccountInformationResponseUnmarshaller.Instance;

            return Invoke<GetAccountInformationResponse>(request, options);
        }
#else
        internal virtual GetAccountInformationResponse GetAccountInformation(GetAccountInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccountInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccountInformationResponseUnmarshaller.Instance;

            return Invoke<GetAccountInformationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves information about the specified account including its account name, account
        /// ID, account creation date and time, and account state. To use this API, an IAM user
        /// or role must have the <c>account:GetAccountInformation</c> IAM permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccountInformation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccountInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetAccountInformation">REST API Reference for GetAccountInformation Operation</seealso>
        public virtual Task<GetAccountInformationResponse> GetAccountInformationAsync(GetAccountInformationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccountInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccountInformationResponseUnmarshaller.Instance;

            return InvokeAsync<GetAccountInformationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the specified alternate contact attached to an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the alternate contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-alternate.html">Update
        /// the alternate contacts for your Amazon Web Services account</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Before you can update the alternate contact information for an Amazon Web Services
        /// account that is managed by Organizations, you must first enable integration between
        /// Amazon Web Services Account Management and Organizations. For more information, see
        /// <a href="https://docs.aws.amazon.com/accounts/latest/reference/using-orgs-trusted-access.html">Enable
        /// trusted access for Amazon Web Services Account Management</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAlternateContact service method.</param>
        /// <returns>The response from the GetAlternateContact service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetAlternateContact">REST API Reference for GetAlternateContact Operation</seealso>
        public virtual GetAlternateContactResponse GetAlternateContact(GetAlternateContactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAlternateContactResponseUnmarshaller.Instance;

            return Invoke<GetAlternateContactResponse>(request, options);
        }
#else
        internal virtual GetAlternateContactResponse GetAlternateContact(GetAlternateContactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAlternateContactResponseUnmarshaller.Instance;

            return Invoke<GetAlternateContactResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the specified alternate contact attached to an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the alternate contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-alternate.html">Update
        /// the alternate contacts for your Amazon Web Services account</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Before you can update the alternate contact information for an Amazon Web Services
        /// account that is managed by Organizations, you must first enable integration between
        /// Amazon Web Services Account Management and Organizations. For more information, see
        /// <a href="https://docs.aws.amazon.com/accounts/latest/reference/using-orgs-trusted-access.html">Enable
        /// trusted access for Amazon Web Services Account Management</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAlternateContact service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAlternateContact service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetAlternateContact">REST API Reference for GetAlternateContact Operation</seealso>
        public virtual Task<GetAlternateContactResponse> GetAlternateContactAsync(GetAlternateContactRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAlternateContactResponseUnmarshaller.Instance;

            return InvokeAsync<GetAlternateContactResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the primary contact information of an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetContactInformation service method.</param>
        /// <returns>The response from the GetContactInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetContactInformation">REST API Reference for GetContactInformation Operation</seealso>
        public virtual GetContactInformationResponse GetContactInformation(GetContactInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetContactInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetContactInformationResponseUnmarshaller.Instance;

            return Invoke<GetContactInformationResponse>(request, options);
        }
#else
        internal virtual GetContactInformationResponse GetContactInformation(GetContactInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetContactInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetContactInformationResponseUnmarshaller.Instance;

            return Invoke<GetContactInformationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the primary contact information of an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetContactInformation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetContactInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetContactInformation">REST API Reference for GetContactInformation Operation</seealso>
        public virtual Task<GetContactInformationResponse> GetContactInformationAsync(GetContactInformationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetContactInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetContactInformationResponseUnmarshaller.Instance;

            return InvokeAsync<GetContactInformationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves information about the GovCloud account linked to the specified standard
        /// account (if it exists) including the GovCloud account ID and state. To use this API,
        /// an IAM user or role must have the <c>account:GetGovCloudAccountInformation</c> IAM
        /// permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetGovCloudAccountInformation service method.</param>
        /// <returns>The response from the GetGovCloudAccountInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceUnavailableException">
        /// The operation failed because it specified a resource that is not currently available.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetGovCloudAccountInformation">REST API Reference for GetGovCloudAccountInformation Operation</seealso>
        public virtual GetGovCloudAccountInformationResponse GetGovCloudAccountInformation(GetGovCloudAccountInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetGovCloudAccountInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetGovCloudAccountInformationResponseUnmarshaller.Instance;

            return Invoke<GetGovCloudAccountInformationResponse>(request, options);
        }
#else
        internal virtual GetGovCloudAccountInformationResponse GetGovCloudAccountInformation(GetGovCloudAccountInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetGovCloudAccountInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetGovCloudAccountInformationResponseUnmarshaller.Instance;

            return Invoke<GetGovCloudAccountInformationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves information about the GovCloud account linked to the specified standard
        /// account (if it exists) including the GovCloud account ID and state. To use this API,
        /// an IAM user or role must have the <c>account:GetGovCloudAccountInformation</c> IAM
        /// permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetGovCloudAccountInformation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetGovCloudAccountInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceUnavailableException">
        /// The operation failed because it specified a resource that is not currently available.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetGovCloudAccountInformation">REST API Reference for GetGovCloudAccountInformation Operation</seealso>
        public virtual Task<GetGovCloudAccountInformationResponse> GetGovCloudAccountInformationAsync(GetGovCloudAccountInformationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetGovCloudAccountInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetGovCloudAccountInformationResponseUnmarshaller.Instance;

            return InvokeAsync<GetGovCloudAccountInformationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the multi-party approval configuration of the calling account, which must
        /// be the management account of an organization. A call from any other account returns
        /// an <c>AccessDeniedException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMpaConfiguration service method.</param>
        /// <returns>The response from the GetMpaConfiguration service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetMpaConfiguration">REST API Reference for GetMpaConfiguration Operation</seealso>
        public virtual GetMpaConfigurationResponse GetMpaConfiguration(GetMpaConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMpaConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetMpaConfigurationResponse>(request, options);
        }
#else
        internal virtual GetMpaConfigurationResponse GetMpaConfiguration(GetMpaConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMpaConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetMpaConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the multi-party approval configuration of the calling account, which must
        /// be the management account of an organization. A call from any other account returns
        /// an <c>AccessDeniedException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetMpaConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetMpaConfiguration service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetMpaConfiguration">REST API Reference for GetMpaConfiguration Operation</seealso>
        public virtual Task<GetMpaConfigurationResponse> GetMpaConfigurationAsync(GetMpaConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetMpaConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetMpaConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the primary email address for the specified account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrimaryEmail service method.</param>
        /// <returns>The response from the GetPrimaryEmail service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetPrimaryEmail">REST API Reference for GetPrimaryEmail Operation</seealso>
        public virtual GetPrimaryEmailResponse GetPrimaryEmail(GetPrimaryEmailRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrimaryEmailRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrimaryEmailResponseUnmarshaller.Instance;

            return Invoke<GetPrimaryEmailResponse>(request, options);
        }
#else
        internal virtual GetPrimaryEmailResponse GetPrimaryEmail(GetPrimaryEmailRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrimaryEmailRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrimaryEmailResponseUnmarshaller.Instance;

            return Invoke<GetPrimaryEmailResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the primary email address for the specified account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrimaryEmail service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPrimaryEmail service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetPrimaryEmail">REST API Reference for GetPrimaryEmail Operation</seealso>
        public virtual Task<GetPrimaryEmailResponse> GetPrimaryEmailAsync(GetPrimaryEmailRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrimaryEmailRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrimaryEmailResponseUnmarshaller.Instance;

            return InvokeAsync<GetPrimaryEmailResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the status of the most recent primary email update for the specified account.
        /// For more information about updating the primary email address, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-root-user-email.html">Update
        /// the primary email address for your AWS account</a>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrimaryEmailUpdateStatus service method.</param>
        /// <returns>The response from the GetPrimaryEmailUpdateStatus service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetPrimaryEmailUpdateStatus">REST API Reference for GetPrimaryEmailUpdateStatus Operation</seealso>
        public virtual GetPrimaryEmailUpdateStatusResponse GetPrimaryEmailUpdateStatus(GetPrimaryEmailUpdateStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrimaryEmailUpdateStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrimaryEmailUpdateStatusResponseUnmarshaller.Instance;

            return Invoke<GetPrimaryEmailUpdateStatusResponse>(request, options);
        }
#else
        internal virtual GetPrimaryEmailUpdateStatusResponse GetPrimaryEmailUpdateStatus(GetPrimaryEmailUpdateStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrimaryEmailUpdateStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrimaryEmailUpdateStatusResponseUnmarshaller.Instance;

            return Invoke<GetPrimaryEmailUpdateStatusResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the status of the most recent primary email update for the specified account.
        /// For more information about updating the primary email address, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-root-user-email.html">Update
        /// the primary email address for your AWS account</a>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPrimaryEmailUpdateStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPrimaryEmailUpdateStatus service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetPrimaryEmailUpdateStatus">REST API Reference for GetPrimaryEmailUpdateStatus Operation</seealso>
        public virtual Task<GetPrimaryEmailUpdateStatusResponse> GetPrimaryEmailUpdateStatusAsync(GetPrimaryEmailUpdateStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPrimaryEmailUpdateStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPrimaryEmailUpdateStatusResponseUnmarshaller.Instance;

            return InvokeAsync<GetPrimaryEmailUpdateStatusResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the opt-in status of a particular Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRegionOptStatus service method.</param>
        /// <returns>The response from the GetRegionOptStatus service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetRegionOptStatus">REST API Reference for GetRegionOptStatus Operation</seealso>
        public virtual GetRegionOptStatusResponse GetRegionOptStatus(GetRegionOptStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRegionOptStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRegionOptStatusResponseUnmarshaller.Instance;

            return Invoke<GetRegionOptStatusResponse>(request, options);
        }
#else
        internal virtual GetRegionOptStatusResponse GetRegionOptStatus(GetRegionOptStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRegionOptStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRegionOptStatusResponseUnmarshaller.Instance;

            return Invoke<GetRegionOptStatusResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the opt-in status of a particular Region.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetRegionOptStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetRegionOptStatus service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/GetRegionOptStatus">REST API Reference for GetRegionOptStatus Operation</seealso>
        public virtual Task<GetRegionOptStatusResponse> GetRegionOptStatusAsync(GetRegionOptStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetRegionOptStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetRegionOptStatusResponseUnmarshaller.Instance;

            return InvokeAsync<GetRegionOptStatusResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all the Regions for a given account and their respective opt-in statuses. Optionally,
        /// this list can be filtered by the <c>region-opt-status-contains</c> parameter.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRegions service method.</param>
        /// <returns>The response from the ListRegions service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/ListRegions">REST API Reference for ListRegions Operation</seealso>
        public virtual ListRegionsResponse ListRegions(ListRegionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListRegionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListRegionsResponseUnmarshaller.Instance;

            return Invoke<ListRegionsResponse>(request, options);
        }
#else
        internal virtual ListRegionsResponse ListRegions(ListRegionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListRegionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListRegionsResponseUnmarshaller.Instance;

            return Invoke<ListRegionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists all the Regions for a given account and their respective opt-in statuses. Optionally,
        /// this list can be filtered by the <c>region-opt-status-contains</c> parameter.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListRegions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListRegions service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/ListRegions">REST API Reference for ListRegions Operation</seealso>
        public virtual Task<ListRegionsResponse> ListRegionsAsync(ListRegionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListRegionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListRegionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListRegionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the account name of the specified account. To use this API, IAM principals
        /// must have the <c>account:PutAccountName</c> IAM permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAccountName service method.</param>
        /// <returns>The response from the PutAccountName service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutAccountName">REST API Reference for PutAccountName Operation</seealso>
        public virtual PutAccountNameResponse PutAccountName(PutAccountNameRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAccountNameRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAccountNameResponseUnmarshaller.Instance;

            return Invoke<PutAccountNameResponse>(request, options);
        }
#else
        internal virtual PutAccountNameResponse PutAccountName(PutAccountNameRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAccountNameRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAccountNameResponseUnmarshaller.Instance;

            return Invoke<PutAccountNameResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the account name of the specified account. To use this API, IAM principals
        /// must have the <c>account:PutAccountName</c> IAM permission.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAccountName service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAccountName service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutAccountName">REST API Reference for PutAccountName Operation</seealso>
        public virtual Task<PutAccountNameResponse> PutAccountNameAsync(PutAccountNameRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAccountNameRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAccountNameResponseUnmarshaller.Instance;

            return InvokeAsync<PutAccountNameResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Modifies the specified alternate contact attached to an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the alternate contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-alternate.html">Update
        /// the alternate contacts for your Amazon Web Services account</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Before you can update the alternate contact information for an Amazon Web Services
        /// account that is managed by Organizations, you must first enable integration between
        /// Amazon Web Services Account Management and Organizations. For more information, see
        /// <a href="https://docs.aws.amazon.com/accounts/latest/reference/using-orgs-trusted-access.html">Enable
        /// trusted access for Amazon Web Services Account Management</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAlternateContact service method.</param>
        /// <returns>The response from the PutAlternateContact service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutAlternateContact">REST API Reference for PutAlternateContact Operation</seealso>
        public virtual PutAlternateContactResponse PutAlternateContact(PutAlternateContactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAlternateContactResponseUnmarshaller.Instance;

            return Invoke<PutAlternateContactResponse>(request, options);
        }
#else
        internal virtual PutAlternateContactResponse PutAlternateContact(PutAlternateContactRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAlternateContactResponseUnmarshaller.Instance;

            return Invoke<PutAlternateContactResponse>(request, options);
        }
#endif

        /// <summary>
        /// Modifies the specified alternate contact attached to an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the alternate contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-alternate.html">Update
        /// the alternate contacts for your Amazon Web Services account</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Before you can update the alternate contact information for an Amazon Web Services
        /// account that is managed by Organizations, you must first enable integration between
        /// Amazon Web Services Account Management and Organizations. For more information, see
        /// <a href="https://docs.aws.amazon.com/accounts/latest/reference/using-orgs-trusted-access.html">Enable
        /// trusted access for Amazon Web Services Account Management</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAlternateContact service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAlternateContact service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutAlternateContact">REST API Reference for PutAlternateContact Operation</seealso>
        public virtual Task<PutAlternateContactResponse> PutAlternateContactAsync(PutAlternateContactRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAlternateContactRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAlternateContactResponseUnmarshaller.Instance;

            return InvokeAsync<PutAlternateContactResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the primary contact information of an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// Changing the phone number doesn't send a verification code. To verify the new phone
        /// number, call <a>SendPhoneNumberVerification</a>.
        /// </para>
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutContactInformation service method.</param>
        /// <returns>The response from the PutContactInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutContactInformation">REST API Reference for PutContactInformation Operation</seealso>
        public virtual PutContactInformationResponse PutContactInformation(PutContactInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutContactInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutContactInformationResponseUnmarshaller.Instance;

            return Invoke<PutContactInformationResponse>(request, options);
        }
#else
        internal virtual PutContactInformationResponse PutContactInformation(PutContactInformationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutContactInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutContactInformationResponseUnmarshaller.Instance;

            return Invoke<PutContactInformationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the primary contact information of an Amazon Web Services account.
        /// 
        ///  
        /// <para>
        /// Changing the phone number doesn't send a verification code. To verify the new phone
        /// number, call <a>SendPhoneNumberVerification</a>.
        /// </para>
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutContactInformation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutContactInformation service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutContactInformation">REST API Reference for PutContactInformation Operation</seealso>
        public virtual Task<PutContactInformationResponse> PutContactInformationAsync(PutContactInformationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutContactInformationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutContactInformationResponseUnmarshaller.Instance;

            return InvokeAsync<PutContactInformationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Enables multi-party approval for the calling management account, or changes its approval
        /// team. The operation starts the required approval sessions and returns an HTTP 202
        /// response. The change takes effect only after every session is approved.
        /// 
        ///  
        /// <para>
        /// To enable multi-party approval, the new team must approve. To change the team, both
        /// the new team and the currently associated team must approve.
        /// </para>
        ///  
        /// <para>
        /// Each approval session lasts 24 hours. If a session is rejected or expires, the configuration
        /// doesn't change. The account can have only one pending configuration request at a time.
        /// </para>
        ///  
        /// <para>
        /// When multi-party approval isn't yet enabled, the request must come from the root user
        /// of the management account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMpaConfiguration service method.</param>
        /// <returns>The response from the PutMpaConfiguration service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutMpaConfiguration">REST API Reference for PutMpaConfiguration Operation</seealso>
        public virtual PutMpaConfigurationResponse PutMpaConfiguration(PutMpaConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMpaConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutMpaConfigurationResponse>(request, options);
        }
#else
        internal virtual PutMpaConfigurationResponse PutMpaConfiguration(PutMpaConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMpaConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutMpaConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Enables multi-party approval for the calling management account, or changes its approval
        /// team. The operation starts the required approval sessions and returns an HTTP 202
        /// response. The change takes effect only after every session is approved.
        /// 
        ///  
        /// <para>
        /// To enable multi-party approval, the new team must approve. To change the team, both
        /// the new team and the currently associated team must approve.
        /// </para>
        ///  
        /// <para>
        /// Each approval session lasts 24 hours. If a session is rejected or expires, the configuration
        /// doesn't change. The account can have only one pending configuration request at a time.
        /// </para>
        ///  
        /// <para>
        /// When multi-party approval isn't yet enabled, the request must come from the root user
        /// of the management account.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutMpaConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutMpaConfiguration service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/PutMpaConfiguration">REST API Reference for PutMpaConfiguration Operation</seealso>
        public virtual Task<PutMpaConfigurationResponse> PutMpaConfigurationAsync(PutMpaConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutMpaConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutMpaConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutMpaConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sends a one-time passcode (OTP) by SMS to the primary contact phone number that is
        /// currently associated with the specified Amazon Web Services account, to begin verifying
        /// that phone number. You do not supply a phone number in the request; the operation
        /// uses the number currently on file for the account. To use this operation, you must
        /// have the <c>account:SendPhoneNumberVerification</c> IAM permission. After the code
        /// is delivered, call <a>VerifyPhoneNumber</a> with that code to complete verification.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendPhoneNumberVerification service method.</param>
        /// <returns>The response from the SendPhoneNumberVerification service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/SendPhoneNumberVerification">REST API Reference for SendPhoneNumberVerification Operation</seealso>
        public virtual SendPhoneNumberVerificationResponse SendPhoneNumberVerification(SendPhoneNumberVerificationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendPhoneNumberVerificationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendPhoneNumberVerificationResponseUnmarshaller.Instance;

            return Invoke<SendPhoneNumberVerificationResponse>(request, options);
        }
#else
        internal virtual SendPhoneNumberVerificationResponse SendPhoneNumberVerification(SendPhoneNumberVerificationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendPhoneNumberVerificationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendPhoneNumberVerificationResponseUnmarshaller.Instance;

            return Invoke<SendPhoneNumberVerificationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sends a one-time passcode (OTP) by SMS to the primary contact phone number that is
        /// currently associated with the specified Amazon Web Services account, to begin verifying
        /// that phone number. You do not supply a phone number in the request; the operation
        /// uses the number currently on file for the account. To use this operation, you must
        /// have the <c>account:SendPhoneNumberVerification</c> IAM permission. After the code
        /// is delivered, call <a>VerifyPhoneNumber</a> with that code to complete verification.
        /// 
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SendPhoneNumberVerification service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SendPhoneNumberVerification service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/SendPhoneNumberVerification">REST API Reference for SendPhoneNumberVerification Operation</seealso>
        public virtual Task<SendPhoneNumberVerificationResponse> SendPhoneNumberVerificationAsync(SendPhoneNumberVerificationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SendPhoneNumberVerificationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SendPhoneNumberVerificationResponseUnmarshaller.Instance;

            return InvokeAsync<SendPhoneNumberVerificationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts the process to update the primary email address for the specified account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartPrimaryEmailUpdate service method.</param>
        /// <returns>The response from the StartPrimaryEmailUpdate service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/StartPrimaryEmailUpdate">REST API Reference for StartPrimaryEmailUpdate Operation</seealso>
        public virtual StartPrimaryEmailUpdateResponse StartPrimaryEmailUpdate(StartPrimaryEmailUpdateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartPrimaryEmailUpdateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartPrimaryEmailUpdateResponseUnmarshaller.Instance;

            return Invoke<StartPrimaryEmailUpdateResponse>(request, options);
        }
#else
        internal virtual StartPrimaryEmailUpdateResponse StartPrimaryEmailUpdate(StartPrimaryEmailUpdateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartPrimaryEmailUpdateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartPrimaryEmailUpdateResponseUnmarshaller.Instance;

            return Invoke<StartPrimaryEmailUpdateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts the process to update the primary email address for the specified account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartPrimaryEmailUpdate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartPrimaryEmailUpdate service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/StartPrimaryEmailUpdate">REST API Reference for StartPrimaryEmailUpdate Operation</seealso>
        public virtual Task<StartPrimaryEmailUpdateResponse> StartPrimaryEmailUpdateAsync(StartPrimaryEmailUpdateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartPrimaryEmailUpdateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartPrimaryEmailUpdateResponseUnmarshaller.Instance;

            return InvokeAsync<StartPrimaryEmailUpdateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Completes verification of the primary contact phone number for the specified Amazon
        /// Web Services account by submitting the one-time passcode (OTP) that was delivered
        /// by <a>SendPhoneNumberVerification</a>. You do not supply a phone number in the request;
        /// the operation verifies the number that the code was sent to. To use this operation,
        /// you must have the <c>account:VerifyPhoneNumber</c> IAM permission.
        /// 
        ///  
        /// <para>
        /// If the primary contact phone number changes after you call <a>SendPhoneNumberVerification</a>,
        /// this operation returns a <c>ConflictException</c>. Call <a>SendPhoneNumberVerification</a>
        /// again to send a code to the current phone number. If the code is incorrect or has
        /// expired, request a new code and try again.
        /// </para>
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the VerifyPhoneNumber service method.</param>
        /// <returns>The response from the VerifyPhoneNumber service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/VerifyPhoneNumber">REST API Reference for VerifyPhoneNumber Operation</seealso>
        public virtual VerifyPhoneNumberResponse VerifyPhoneNumber(VerifyPhoneNumberRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyPhoneNumberRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyPhoneNumberResponseUnmarshaller.Instance;

            return Invoke<VerifyPhoneNumberResponse>(request, options);
        }
#else
        internal virtual VerifyPhoneNumberResponse VerifyPhoneNumber(VerifyPhoneNumberRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyPhoneNumberRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyPhoneNumberResponseUnmarshaller.Instance;

            return Invoke<VerifyPhoneNumberResponse>(request, options);
        }
#endif

        /// <summary>
        /// Completes verification of the primary contact phone number for the specified Amazon
        /// Web Services account by submitting the one-time passcode (OTP) that was delivered
        /// by <a>SendPhoneNumberVerification</a>. You do not supply a phone number in the request;
        /// the operation verifies the number that the code was sent to. To use this operation,
        /// you must have the <c>account:VerifyPhoneNumber</c> IAM permission.
        /// 
        ///  
        /// <para>
        /// If the primary contact phone number changes after you call <a>SendPhoneNumberVerification</a>,
        /// this operation returns a <c>ConflictException</c>. Call <a>SendPhoneNumberVerification</a>
        /// again to send a code to the current phone number. If the code is incorrect or has
        /// expired, request a new code and try again.
        /// </para>
        ///  
        /// <para>
        /// For complete details about how to use the primary contact operations, see <a href="https://docs.aws.amazon.com/accounts/latest/reference/manage-acct-update-contact-primary.html">Update
        /// the primary contact for your Amazon Web Services account</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the VerifyPhoneNumber service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the VerifyPhoneNumber service method, as returned by Account.</returns>
        /// <exception cref="Amazon.Account.Model.AccessDeniedException">
        /// The operation failed because the calling identity doesn't have the minimum required
        /// permissions.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ConflictException">
        /// The request could not be processed because of a conflict in the current status of
        /// the resource. This happens in cases such as the following:
        /// 
        ///  <ul> <li> 
        /// <para>
        /// You try to enable a Region that is currently being disabled (in a status of DISABLING).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You try to change an account’s root user email to an email address that is already
        /// in use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The primary contact phone number changes after you call <c>SendPhoneNumberVerification</c>
        /// and before you call <c>VerifyPhoneNumber</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You call <c>PutMpaConfiguration</c> or <c>DeleteMpaConfiguration</c> while the account
        /// has a pending multi-party approval configuration request.
        /// </para>
        ///  </li> </ul>
        /// </exception>
        /// <exception cref="Amazon.Account.Model.InternalServerException">
        /// The operation failed because of an error internal to Amazon Web Services. Try your
        /// operation again later.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ResourceNotFoundException">
        /// The operation failed because it specified a resource that can't be found.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.TooManyRequestsException">
        /// The operation failed because it was called too frequently and exceeded a throttle
        /// limit.
        /// </exception>
        /// <exception cref="Amazon.Account.Model.ValidationException">
        /// The operation failed because one of the input parameters was invalid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/account-2021-02-01/VerifyPhoneNumber">REST API Reference for VerifyPhoneNumber Operation</seealso>
        public virtual Task<VerifyPhoneNumberResponse> VerifyPhoneNumberAsync(VerifyPhoneNumberRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = VerifyPhoneNumberRequestMarshaller.Instance;
            options.ResponseUnmarshaller = VerifyPhoneNumberResponseUnmarshaller.Instance;

            return InvokeAsync<VerifyPhoneNumberResponse>(request, options, cancellationToken);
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
