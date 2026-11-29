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
using Amazon.CredentialBrokerControl.Model;
using Amazon.CredentialBrokerControl.Model.Internal.MarshallTransformations;
using Amazon.CredentialBrokerControl.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.CredentialBrokerControl
{
    /// <summary>
    /// <para>Implementation for accessing CredentialBrokerControl</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// AWS IAM CredentialBroker Control 
    /// <para>
    /// AWS IAM CredentialBroker obtains, refreshes, authorizes and vaults credentials issued
    /// by external identity providers and authorization servers on behalf of your workloads,
    /// so the workloads never handle long-lived secrets directly.
    /// </para>
    /// </summary>
    public partial class AmazonCredentialBrokerControlClient : AmazonServiceClient, IAmazonCredentialBrokerControl
    {
        private static IServiceMetadata serviceMetadata = new AmazonCredentialBrokerControlMetadata();
        private ICredentialBrokerControlPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public ICredentialBrokerControlPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new CredentialBrokerControlPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with the credentials loaded from the application's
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
        public AmazonCredentialBrokerControlClient() : base(new AmazonCredentialBrokerControlConfig()) { }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with the credentials loaded from the application's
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
        public AmazonCredentialBrokerControlClient(RegionEndpoint region) : base(new AmazonCredentialBrokerControlConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonCredentialBrokerControlClient Configuration Object</param>
        public AmazonCredentialBrokerControlClient(AmazonCredentialBrokerControlConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonCredentialBrokerControlClient(AWSCredentials credentials)
            : this(credentials, new AmazonCredentialBrokerControlConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCredentialBrokerControlClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonCredentialBrokerControlConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Credentials and an
        /// AmazonCredentialBrokerControlClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonCredentialBrokerControlClient Configuration Object</param>
        public AmazonCredentialBrokerControlClient(AWSCredentials credentials, AmazonCredentialBrokerControlConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonCredentialBrokerControlClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCredentialBrokerControlConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCredentialBrokerControlClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCredentialBrokerControlConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCredentialBrokerControlClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonCredentialBrokerControlClient Configuration Object</param>
        public AmazonCredentialBrokerControlClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonCredentialBrokerControlConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonCredentialBrokerControlClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCredentialBrokerControlConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCredentialBrokerControlClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCredentialBrokerControlConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCredentialBrokerControlClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCredentialBrokerControlClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonCredentialBrokerControlClient Configuration Object</param>
        public AmazonCredentialBrokerControlClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonCredentialBrokerControlConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCredentialBrokerControlEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCredentialBrokerControlAuthSchemeHandler());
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
        /// Creates a CredentialProvider under a parent CredentialProviderPool. The provider type
        /// is determined by which member of <c>providerConfigurationInput</c> you set: <c>oauthConfiguration</c>
        /// creates an <c>OAUTH</c> provider, <c>apiKeyConfiguration</c> an <c>API_KEY</c> provider.
        /// Set exactly one. The operation always returns 202 Accepted.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The provider is returned with a transitional <c>status</c>
        /// and reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProvider</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// Credentials this provider caches are encrypted under the parent pool's encryption
        /// configuration unless the provider overrides it. Within <c>oauthConfiguration</c>,
        /// set <c>providerEncryptionConfiguration</c> to a customer managed key to use that key
        /// in place of the pool's, or to <c>inheritFromPool</c> to follow the pool. A provider
        /// cannot select service-managed encryption on its own, the only way to use the service-owned
        /// key is to inherit it from a pool configured that way. An OAuth provider's response
        /// reports which applies in <c>encryptionSource</c>, as <c>INHERITED</c> or <c>PROVIDER_OVERRIDE</c>,
        /// alongside the resolved <c>encryptionConfiguration</c>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> when you supply the credential value instead,
        /// so that the service stores it in a secret it creates; and <c>kms:CreateGrant</c>,
        /// <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>,
        /// <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer
        /// managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProvider service method.</param>
        /// <returns>The response from the CreateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProvider">REST API Reference for CreateCredentialProvider Operation</seealso>
        public virtual CreateCredentialProviderResponse CreateCredentialProvider(CreateCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<CreateCredentialProviderResponse>(request, options);
        }
#else
        internal virtual CreateCredentialProviderResponse CreateCredentialProvider(CreateCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<CreateCredentialProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a CredentialProvider under a parent CredentialProviderPool. The provider type
        /// is determined by which member of <c>providerConfigurationInput</c> you set: <c>oauthConfiguration</c>
        /// creates an <c>OAUTH</c> provider, <c>apiKeyConfiguration</c> an <c>API_KEY</c> provider.
        /// Set exactly one. The operation always returns 202 Accepted.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The provider is returned with a transitional <c>status</c>
        /// and reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProvider</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// Credentials this provider caches are encrypted under the parent pool's encryption
        /// configuration unless the provider overrides it. Within <c>oauthConfiguration</c>,
        /// set <c>providerEncryptionConfiguration</c> to a customer managed key to use that key
        /// in place of the pool's, or to <c>inheritFromPool</c> to follow the pool. A provider
        /// cannot select service-managed encryption on its own, the only way to use the service-owned
        /// key is to inherit it from a pool configured that way. An OAuth provider's response
        /// reports which applies in <c>encryptionSource</c>, as <c>INHERITED</c> or <c>PROVIDER_OVERRIDE</c>,
        /// alongside the resolved <c>encryptionConfiguration</c>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> when you supply the credential value instead,
        /// so that the service stores it in a secret it creates; and <c>kms:CreateGrant</c>,
        /// <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>,
        /// <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer
        /// managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProvider">REST API Reference for CreateCredentialProvider Operation</seealso>
        public virtual Task<CreateCredentialProviderResponse> CreateCredentialProviderAsync(CreateCredentialProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCredentialProviderResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCredentialProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a CredentialProviderPool. The customer provides the pool name; the service
        /// generates the pool id and ARN.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The operation returns the pool with a transitional <c>status</c>,
        /// and the pool reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// The encryption configuration you set here governs every credential provider in the
        /// pool: a provider encrypts the credentials it caches under the pool's configuration
        /// unless it overrides that with a customer managed key of its own. A provider that inherits
        /// follows the pool, so setting or changing the pool's key later moves those providers
        /// onto the new key, while a provider that set its own key is unaffected.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> this operation needs additional permissions depending
        /// on how you configure the pool. If you associate an IAM Identity Center instance, you
        /// also need <c>sso:CreateApplication</c>, <c>sso:PutApplicationAuthenticationMethod</c>,
        /// <c>sso:PutApplicationGrant</c>, and <c>sso:PutApplicationAssignmentConfiguration</c>.
        /// If you encrypt with a customer managed KMS key, you also need <c>kms:CreateGrant</c>
        /// and <c>kms:DescribeKey</c> on that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProviderPool service method.</param>
        /// <returns>The response from the CreateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProviderPool">REST API Reference for CreateCredentialProviderPool Operation</seealso>
        public virtual CreateCredentialProviderPoolResponse CreateCredentialProviderPool(CreateCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<CreateCredentialProviderPoolResponse>(request, options);
        }
#else
        internal virtual CreateCredentialProviderPoolResponse CreateCredentialProviderPool(CreateCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<CreateCredentialProviderPoolResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a CredentialProviderPool. The customer provides the pool name; the service
        /// generates the pool id and ARN.
        /// 
        ///  
        /// <para>
        /// Creation is asynchronous. The operation returns the pool with a transitional <c>status</c>,
        /// and the pool reaches <c>READY</c> or <c>FAILED</c> on its own; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        /// The encryption configuration you set here governs every credential provider in the
        /// pool: a provider encrypts the credentials it caches under the pool's configuration
        /// unless it overrides that with a customer managed key of its own. A provider that inherits
        /// follows the pool, so setting or changing the pool's key later moves those providers
        /// onto the new key, while a provider that set its own key is unaffected.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> this operation needs additional permissions depending
        /// on how you configure the pool. If you associate an IAM Identity Center instance, you
        /// also need <c>sso:CreateApplication</c>, <c>sso:PutApplicationAuthenticationMethod</c>,
        /// <c>sso:PutApplicationGrant</c>, and <c>sso:PutApplicationAssignmentConfiguration</c>.
        /// If you encrypt with a customer managed KMS key, you also need <c>kms:CreateGrant</c>
        /// and <c>kms:DescribeKey</c> on that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/CreateCredentialProviderPool">REST API Reference for CreateCredentialProviderPool Operation</seealso>
        public virtual Task<CreateCredentialProviderPoolResponse> CreateCredentialProviderPoolAsync(CreateCredentialProviderPoolRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCredentialProviderPoolResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCredentialProviderPoolResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts an asynchronous request to delete a CredentialProvider of any provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProvider</c> until it returns a
        /// resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>secretsmanager:DeleteSecret</c> on your behalf, but only when the provider's
        /// credential is held in a secret the service created. A provider that references a secret
        /// you own leaves that secret untouched.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProvider service method.</param>
        /// <returns>The response from the DeleteCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProvider">REST API Reference for DeleteCredentialProvider Operation</seealso>
        public virtual DeleteCredentialProviderResponse DeleteCredentialProvider(DeleteCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<DeleteCredentialProviderResponse>(request, options);
        }
#else
        internal virtual DeleteCredentialProviderResponse DeleteCredentialProvider(DeleteCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<DeleteCredentialProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts an asynchronous request to delete a CredentialProvider of any provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProvider</c> until it returns a
        /// resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>secretsmanager:DeleteSecret</c> on your behalf, but only when the provider's
        /// credential is held in a secret the service created. A provider that references a secret
        /// you own leaves that secret untouched.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProvider">REST API Reference for DeleteCredentialProvider Operation</seealso>
        public virtual Task<DeleteCredentialProviderResponse> DeleteCredentialProviderAsync(DeleteCredentialProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCredentialProviderResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCredentialProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a CredentialProviderPool. Deletion is asynchronous; the pool transitions to
        /// DELETING.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProviderPool</c> until it returns
        /// a resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>sso:DeleteApplication</c> on your behalf, but only when the pool is associated
        /// with an IAM Identity Center instance.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProviderPool service method.</param>
        /// <returns>The response from the DeleteCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProviderPool">REST API Reference for DeleteCredentialProviderPool Operation</seealso>
        public virtual DeleteCredentialProviderPoolResponse DeleteCredentialProviderPool(DeleteCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<DeleteCredentialProviderPoolResponse>(request, options);
        }
#else
        internal virtual DeleteCredentialProviderPoolResponse DeleteCredentialProviderPool(DeleteCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<DeleteCredentialProviderPoolResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a CredentialProviderPool. Deletion is asynchronous; the pool transitions to
        /// DELETING.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. Poll <c>GetCredentialProviderPool</c> until it returns
        /// a resource-not-found error to observe that deletion has finished.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs <c>sso:DeleteApplication</c> on your behalf, but only when the pool is associated
        /// with an IAM Identity Center instance.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/DeleteCredentialProviderPool">REST API Reference for DeleteCredentialProviderPool Operation</seealso>
        public virtual Task<DeleteCredentialProviderPoolResponse> DeleteCredentialProviderPoolAsync(DeleteCredentialProviderPoolRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCredentialProviderPoolResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCredentialProviderPoolResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a CredentialProvider of any provider type. Credential material is never
        /// returned: the response reports the Amazon Resource Name of the secret holding each
        /// credential, not its value. Nor does the response include the provider's tags; call
        /// <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the provider
        /// no longer exists, so this operation returns <c>ResourceNotFoundException</c> rather
        /// than a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProvider service method.</param>
        /// <returns>The response from the GetCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProvider">REST API Reference for GetCredentialProvider Operation</seealso>
        public virtual GetCredentialProviderResponse GetCredentialProvider(GetCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<GetCredentialProviderResponse>(request, options);
        }
#else
        internal virtual GetCredentialProviderResponse GetCredentialProvider(GetCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<GetCredentialProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a CredentialProvider of any provider type. Credential material is never
        /// returned: the response reports the Amazon Resource Name of the secret holding each
        /// credential, not its value. Nor does the response include the provider's tags; call
        /// <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the provider
        /// no longer exists, so this operation returns <c>ResourceNotFoundException</c> rather
        /// than a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProvider">REST API Reference for GetCredentialProvider Operation</seealso>
        public virtual Task<GetCredentialProviderResponse> GetCredentialProviderAsync(GetCredentialProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCredentialProviderResponseUnmarshaller.Instance;

            return InvokeAsync<GetCredentialProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a CredentialProviderPool by identifier. The response does not include the
        /// pool's tags; call <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the pool no
        /// longer exists, so this operation returns <c>ResourceNotFoundException</c> rather than
        /// a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProviderPool service method.</param>
        /// <returns>The response from the GetCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProviderPool">REST API Reference for GetCredentialProviderPool Operation</seealso>
        public virtual GetCredentialProviderPoolResponse GetCredentialProviderPool(GetCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<GetCredentialProviderPoolResponse>(request, options);
        }
#else
        internal virtual GetCredentialProviderPoolResponse GetCredentialProviderPool(GetCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<GetCredentialProviderPoolResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves a CredentialProviderPool by identifier. The response does not include the
        /// pool's tags; call <c>ListTagsForResource</c> for those.
        /// 
        ///  
        /// <para>
        /// This is also the operation to poll while an asynchronous create, update, or delete
        /// settles: <c>status</c> reports the transition. Once a delete finishes the pool no
        /// longer exists, so this operation returns <c>ResourceNotFoundException</c> rather than
        /// a deleted status.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/GetCredentialProviderPool">REST API Reference for GetCredentialProviderPool Operation</seealso>
        public virtual Task<GetCredentialProviderPoolResponse> GetCredentialProviderPoolAsync(GetCredentialProviderPoolRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCredentialProviderPoolResponseUnmarshaller.Instance;

            return InvokeAsync<GetCredentialProviderPoolResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the CredentialProviderPools in your account, optionally filtered by name substring.
        /// Each entry is a summary that omits the pool's encryption and IAM Identity Center configuration;
        /// call <c>GetCredentialProviderPool</c> for a single pool's full detail.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviderPools service method.</param>
        /// <returns>The response from the ListCredentialProviderPools service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviderPools">REST API Reference for ListCredentialProviderPools Operation</seealso>
        public virtual ListCredentialProviderPoolsResponse ListCredentialProviderPools(ListCredentialProviderPoolsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCredentialProviderPoolsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCredentialProviderPoolsResponseUnmarshaller.Instance;

            return Invoke<ListCredentialProviderPoolsResponse>(request, options);
        }
#else
        internal virtual ListCredentialProviderPoolsResponse ListCredentialProviderPools(ListCredentialProviderPoolsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCredentialProviderPoolsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCredentialProviderPoolsResponseUnmarshaller.Instance;

            return Invoke<ListCredentialProviderPoolsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the CredentialProviderPools in your account, optionally filtered by name substring.
        /// Each entry is a summary that omits the pool's encryption and IAM Identity Center configuration;
        /// call <c>GetCredentialProviderPool</c> for a single pool's full detail.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviderPools service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCredentialProviderPools service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviderPools">REST API Reference for ListCredentialProviderPools Operation</seealso>
        public virtual Task<ListCredentialProviderPoolsResponse> ListCredentialProviderPoolsAsync(ListCredentialProviderPoolsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCredentialProviderPoolsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCredentialProviderPoolsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCredentialProviderPoolsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the CredentialProviders in a pool, optionally filtered by name substring and
        /// provider type. Each entry is a summary that omits the provider's type-specific configuration;
        /// call <c>GetCredentialProvider</c> for a single provider's full detail.
        /// 
        ///  
        /// <para>
        /// Results are returned in no particular order, and the order may change between calls.
        /// Do not rely on it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviders service method.</param>
        /// <returns>The response from the ListCredentialProviders service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviders">REST API Reference for ListCredentialProviders Operation</seealso>
        public virtual ListCredentialProvidersResponse ListCredentialProviders(ListCredentialProvidersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCredentialProvidersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCredentialProvidersResponseUnmarshaller.Instance;

            return Invoke<ListCredentialProvidersResponse>(request, options);
        }
#else
        internal virtual ListCredentialProvidersResponse ListCredentialProviders(ListCredentialProvidersRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCredentialProvidersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCredentialProvidersResponseUnmarshaller.Instance;

            return Invoke<ListCredentialProvidersResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the CredentialProviders in a pool, optionally filtered by name substring and
        /// provider type. Each entry is a summary that omits the provider's type-specific configuration;
        /// call <c>GetCredentialProvider</c> for a single provider's full detail.
        /// 
        ///  
        /// <para>
        /// Results are returned in no particular order, and the order may change between calls.
        /// Do not rely on it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCredentialProviders service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCredentialProviders service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListCredentialProviders">REST API Reference for ListCredentialProviders Operation</seealso>
        public virtual Task<ListCredentialProvidersResponse> ListCredentialProvidersAsync(ListCredentialProvidersRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCredentialProvidersRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCredentialProvidersResponseUnmarshaller.Instance;

            return InvokeAsync<ListCredentialProvidersResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags attached to a credential provider pool or a credential provider. Returns
        /// an empty map when the resource has no tags.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Lists the tags attached to a credential provider pool or a credential provider. Returns
        /// an empty map when the resource has no tags.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or replaces tags on a credential provider pool or a credential provider. A key
        /// that is already present on the resource has its value overwritten; keys that are not
        /// named are left alone. Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds or replaces tags on a credential provider pool or a credential provider. A key
        /// that is already present on the resource has its value overwritten; keys that are not
        /// named are left alone. Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes tags from a credential provider pool or a credential provider. Keys that are
        /// not present on the resource are ignored, so removing the same keys twice succeeds.
        /// Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes tags from a credential provider pool or a credential provider. Keys that are
        /// not present on the resource are ignored, so removing the same keys twice succeeds.
        /// Takes effect immediately.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a CredentialProvider asynchronously. Supply only the fields to change; omitted
        /// fields are left unchanged (partial update). The configuration member you set must
        /// match the provider's existing type — an update cannot change the provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. It returns the provider with a transitional <c>status</c>;
        /// poll <c>GetCredentialProvider</c> to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> and <c>secretsmanager:PutSecretValue</c> when
        /// you supply the credential value instead, so that the service stores it in a secret
        /// it creates or updates; <c>secretsmanager:DeleteSecret</c> when an update leaves a
        /// service-created secret no longer needed; and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>,
        /// <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>,
        /// <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProvider service method.</param>
        /// <returns>The response from the UpdateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProvider">REST API Reference for UpdateCredentialProvider Operation</seealso>
        public virtual UpdateCredentialProviderResponse UpdateCredentialProvider(UpdateCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<UpdateCredentialProviderResponse>(request, options);
        }
#else
        internal virtual UpdateCredentialProviderResponse UpdateCredentialProvider(UpdateCredentialProviderRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCredentialProviderResponseUnmarshaller.Instance;

            return Invoke<UpdateCredentialProviderResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a CredentialProvider asynchronously. Supply only the fields to change; omitted
        /// fields are left unchanged (partial update). The configuration member you set must
        /// match the provider's existing type — an update cannot change the provider type.
        /// 
        ///  
        /// <para>
        /// The operation is idempotent. It returns the provider with a transitional <c>status</c>;
        /// poll <c>GetCredentialProvider</c> to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
        /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
        /// own; <c>secretsmanager:CreateSecret</c> and <c>secretsmanager:PutSecretValue</c> when
        /// you supply the credential value instead, so that the service stores it in a secret
        /// it creates or updates; <c>secretsmanager:DeleteSecret</c> when an update leaves a
        /// service-created secret no longer needed; and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>,
        /// <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>,
        /// <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer managed KMS key is in use.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProvider service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCredentialProvider service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProvider">REST API Reference for UpdateCredentialProvider Operation</seealso>
        public virtual Task<UpdateCredentialProviderResponse> UpdateCredentialProviderAsync(UpdateCredentialProviderRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCredentialProviderRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCredentialProviderResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateCredentialProviderResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates a CredentialProviderPool. Partial update, only provided fields are modified;
        /// omitted fields are left unchanged.
        /// 
        ///  
        /// <para>
        /// The update is applied asynchronously and the operation is idempotent. The operation
        /// returns the pool with a transitional <c>status</c>; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>sso:CreateApplication</c>,
        /// <c>sso:PutApplicationAuthenticationMethod</c>, <c>sso:PutApplicationGrant</c>, and
        /// <c>sso:PutApplicationAssignmentConfiguration</c> when the request associates an IAM
        /// Identity Center instance; <c>sso:DeleteApplication</c> when it disassociates one;
        /// and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
        /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
        /// when it sets or changes a customer managed KMS key, which re-encrypts the pool's stored
        /// credentials under that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProviderPool service method.</param>
        /// <returns>The response from the UpdateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProviderPool">REST API Reference for UpdateCredentialProviderPool Operation</seealso>
        public virtual UpdateCredentialProviderPoolResponse UpdateCredentialProviderPool(UpdateCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<UpdateCredentialProviderPoolResponse>(request, options);
        }
#else
        internal virtual UpdateCredentialProviderPoolResponse UpdateCredentialProviderPool(UpdateCredentialProviderPoolRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCredentialProviderPoolResponseUnmarshaller.Instance;

            return Invoke<UpdateCredentialProviderPoolResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates a CredentialProviderPool. Partial update, only provided fields are modified;
        /// omitted fields are left unchanged.
        /// 
        ///  
        /// <para>
        /// The update is applied asynchronously and the operation is idempotent. The operation
        /// returns the pool with a transitional <c>status</c>; poll <c>GetCredentialProviderPool</c>
        /// to observe the transition.
        /// </para>
        ///  
        /// <para>
        ///  <b>Required permissions:</b> in addition to permission for this operation, the service
        /// performs these actions on your behalf, each only when the request calls for it: <c>sso:CreateApplication</c>,
        /// <c>sso:PutApplicationAuthenticationMethod</c>, <c>sso:PutApplicationGrant</c>, and
        /// <c>sso:PutApplicationAssignmentConfiguration</c> when the request associates an IAM
        /// Identity Center instance; <c>sso:DeleteApplication</c> when it disassociates one;
        /// and <c>kms:CreateGrant</c>, <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>,
        /// <c>kms:ReEncryptFrom</c>, <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c>
        /// when it sets or changes a customer managed KMS key, which re-encrypts the pool's stored
        /// credentials under that key.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCredentialProviderPool service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCredentialProviderPool service method, as returned by CredentialBrokerControl.</returns>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.AccessDeniedException">
        /// The caller is not authorized to perform the request, or a resource the request depends
        /// on refused access. <c>reason</c> distinguishes a denial by this service from a denial
        /// reported by a dependency the caller configured, such as a customer-owned secret, KMS
        /// key, or external identity provider, which usually points at a permission or configuration
        /// fix outside this API.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ConflictException">
        /// The request conflicts with the current state of the resource. Nothing was changed.
        /// Depending on <c>reason</c>, the request may succeed if retried once the resource reaches
        /// a settled state, or it may require different input (for example a name that is not
        /// already taken).
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.InternalServerException">
        /// The request failed because of an unexpected error in the service. Whether the request
        /// took effect is undefined, so for a create or update, read the resource back before
        /// retrying. Retryable: the same request may succeed later.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ResourceNotFoundException">
        /// The requested resource does not exist, or the caller is not permitted to know that
        /// it exists. A resource that was deleted, or that is still being created, can also be
        /// reported this way.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ServiceQuotaExceededException">
        /// The request would exceed a service quota, so it was rejected and nothing was created
        /// or changed. Delete resources that are no longer needed, or request a quota increase
        /// in Service Quotas using <c>serviceCode</c> and <c>quotaCode</c>, then retry.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ThrottlingException">
        /// The request was denied because the caller exceeded a request rate limit. Nothing was
        /// changed. Retry with exponential backoff, honoring <c>retryAfterSeconds</c> when it
        /// is present.
        /// </exception>
        /// <exception cref="Amazon.CredentialBrokerControl.Model.ValidationException">
        /// The request is not valid. The request was rejected before any change was made, so
        /// it is safe to correct the input and retry. Use <c>reason</c> to branch in code and
        /// <c>message</c> for the human-readable detail of which field or combination of fields
        /// was at fault.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/credentialbroker-control-2026-09-30/UpdateCredentialProviderPool">REST API Reference for UpdateCredentialProviderPool Operation</seealso>
        public virtual Task<UpdateCredentialProviderPoolResponse> UpdateCredentialProviderPoolAsync(UpdateCredentialProviderPoolRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCredentialProviderPoolRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCredentialProviderPoolResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateCredentialProviderPoolResponse>(request, options, cancellationToken);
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
