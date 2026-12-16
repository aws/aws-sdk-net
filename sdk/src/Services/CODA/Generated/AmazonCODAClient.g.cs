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
using Amazon.CODA.Model;
using Amazon.CODA.Model.Internal.MarshallTransformations;
using Amazon.CODA.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.CODA
{
    /// <summary>
    /// <para>Implementation for accessing CODA</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// Amazon Web Services IAM CODA lets a service provider obtain scoped access to a customer's
    /// Amazon Web Services accounts with the customer's approval. A service provider uses
    /// this API to define capabilities (permission templates, or entitlements that provision
    /// no IAM role), bundle them into packages, and offer a package as a delegation to a
    /// customer account, or to an organization or organizational units (OUs) in Organizations.
    /// The customer uses the same API to accept or reject the delegation. After acceptance,
    /// IAM CODA creates a capability grant for each capability in the package in each account
    /// that the delegation covers (a linked account), and associates the grants with an access
    /// group. An operator is a principal that the access group's resource policy allows to
    /// use the grants. To use a grant, an operator calls the IssueGrantContext operation
    /// of IAM CODA Access and presents the returned grant context to the STS AssumeRole operation.
    /// IAM CODA does not issue credentials.
    /// </summary>
    public partial class AmazonCODAClient : AmazonServiceClient, IAmazonCODA
    {
        private static IServiceMetadata serviceMetadata = new AmazonCODAMetadata();
        private ICODAPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public ICODAPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new CODAPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonCODAClient with the credentials loaded from the application's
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
        public AmazonCODAClient() : base(new AmazonCODAConfig()) { }

        /// <summary>
        /// Constructs AmazonCODAClient with the credentials loaded from the application's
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
        public AmazonCODAClient(RegionEndpoint region) : base(new AmazonCODAConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonCODAClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonCODAClient Configuration Object</param>
        public AmazonCODAClient(AmazonCODAConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonCODAClient(AWSCredentials credentials)
            : this(credentials, new AmazonCODAConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCODAClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonCODAConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Credentials and an
        /// AmazonCODAClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonCODAClient Configuration Object</param>
        public AmazonCODAClient(AWSCredentials credentials, AmazonCODAConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonCODAClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCODAConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCODAClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonCODAConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCODAClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonCODAClient Configuration Object</param>
        public AmazonCODAClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonCODAConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonCODAClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCODAConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonCODAClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonCODAConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonCODAClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonCODAClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonCODAClient Configuration Object</param>
        public AmazonCODAClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonCODAConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCODAEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonCODAAuthSchemeHandler());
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
        /// Accepts a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>ACCEPTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// You must have permission to create and view CloudFormation stacks and stack sets and
        /// to create the IAM CODA service-linked role in the target account. For an organization
        /// or OU target, you must call from the organization's management account and have permission
        /// to view the organization, list the accounts in each OU, and activate trusted access
        /// for CloudFormation StackSets, which this operation activates if it is not active.
        /// If provisioning cannot start, the operation fails with <c>ValidationException</c>
        /// or <c>ConflictException</c>. If acceptance would exceed the service provider's quota
        /// for active delegations, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// In all cases, the delegation remains <c>REQUESTED</c>.
        /// </para>
        ///  
        /// <para>
        /// After acceptance, IAM CODA creates a capability grant for each capability in the delegated
        /// package in each account that the delegation covers, and associates the grants with
        /// the delegation's default access group.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegation service method.</param>
        /// <returns>The response from the AcceptDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegation">REST API Reference for AcceptDelegation Operation</seealso>
        public virtual AcceptDelegationResponse AcceptDelegation(AcceptDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptDelegationResponseUnmarshaller.Instance;

            return Invoke<AcceptDelegationResponse>(request, options);
        }
#else
        internal virtual AcceptDelegationResponse AcceptDelegation(AcceptDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptDelegationResponseUnmarshaller.Instance;

            return Invoke<AcceptDelegationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>ACCEPTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// You must have permission to create and view CloudFormation stacks and stack sets and
        /// to create the IAM CODA service-linked role in the target account. For an organization
        /// or OU target, you must call from the organization's management account and have permission
        /// to view the organization, list the accounts in each OU, and activate trusted access
        /// for CloudFormation StackSets, which this operation activates if it is not active.
        /// If provisioning cannot start, the operation fails with <c>ValidationException</c>
        /// or <c>ConflictException</c>. If acceptance would exceed the service provider's quota
        /// for active delegations, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// In all cases, the delegation remains <c>REQUESTED</c>.
        /// </para>
        ///  
        /// <para>
        /// After acceptance, IAM CODA creates a capability grant for each capability in the delegated
        /// package in each account that the delegation covers, and associates the grants with
        /// the delegation's default access group.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegation">REST API Reference for AcceptDelegation Operation</seealso>
        public virtual Task<AcceptDelegationResponse> AcceptDelegationAsync(AcceptDelegationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptDelegationResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptDelegationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Accepts a pending renewal and changes the delegation's expiration to its <c>ProposedExpiresAt</c>
        /// value. Only the customer that the delegation targets can call this operation, and
        /// only while the delegation is <c>ACCEPTED</c>, has not expired, and has a pending renewal.
        /// Otherwise, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegationRenewal service method.</param>
        /// <returns>The response from the AcceptDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegationRenewal">REST API Reference for AcceptDelegationRenewal Operation</seealso>
        public virtual AcceptDelegationRenewalResponse AcceptDelegationRenewal(AcceptDelegationRenewalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptDelegationRenewalResponseUnmarshaller.Instance;

            return Invoke<AcceptDelegationRenewalResponse>(request, options);
        }
#else
        internal virtual AcceptDelegationRenewalResponse AcceptDelegationRenewal(AcceptDelegationRenewalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptDelegationRenewalResponseUnmarshaller.Instance;

            return Invoke<AcceptDelegationRenewalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Accepts a pending renewal and changes the delegation's expiration to its <c>ProposedExpiresAt</c>
        /// value. Only the customer that the delegation targets can call this operation, and
        /// only while the delegation is <c>ACCEPTED</c>, has not expired, and has a pending renewal.
        /// Otherwise, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AcceptDelegationRenewal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AcceptDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AcceptDelegationRenewal">REST API Reference for AcceptDelegationRenewal Operation</seealso>
        public virtual Task<AcceptDelegationRenewalResponse> AcceptDelegationRenewalAsync(AcceptDelegationRenewalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AcceptDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AcceptDelegationRenewalResponseUnmarshaller.Instance;

            return InvokeAsync<AcceptDelegationRenewalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Associates a capability grant with an access group. The capability grant must be <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCapabilityGrant service method.</param>
        /// <returns>The response from the AssociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AssociateCapabilityGrant">REST API Reference for AssociateCapabilityGrant Operation</seealso>
        public virtual AssociateCapabilityGrantResponse AssociateCapabilityGrant(AssociateCapabilityGrantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCapabilityGrantResponseUnmarshaller.Instance;

            return Invoke<AssociateCapabilityGrantResponse>(request, options);
        }
#else
        internal virtual AssociateCapabilityGrantResponse AssociateCapabilityGrant(AssociateCapabilityGrantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCapabilityGrantResponseUnmarshaller.Instance;

            return Invoke<AssociateCapabilityGrantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates a capability grant with an access group. The capability grant must be <c>ACTIVE</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the AssociateCapabilityGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the AssociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/AssociateCapabilityGrant">REST API Reference for AssociateCapabilityGrant Operation</seealso>
        public virtual Task<AssociateCapabilityGrantResponse> AssociateCapabilityGrantAsync(AssociateCapabilityGrantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = AssociateCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = AssociateCapabilityGrantResponseUnmarshaller.Instance;

            return InvokeAsync<AssociateCapabilityGrantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Cancels a delegation that you offered. Only the service provider that created the
        /// delegation can call this operation, and only while the delegation is <c>REQUESTED</c>.
        /// If the delegation is already <c>CANCELLED</c>, the operation returns it unchanged.
        /// For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelDelegation service method.</param>
        /// <returns>The response from the CancelDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CancelDelegation">REST API Reference for CancelDelegation Operation</seealso>
        public virtual CancelDelegationResponse CancelDelegation(CancelDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelDelegationResponseUnmarshaller.Instance;

            return Invoke<CancelDelegationResponse>(request, options);
        }
#else
        internal virtual CancelDelegationResponse CancelDelegation(CancelDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelDelegationResponseUnmarshaller.Instance;

            return Invoke<CancelDelegationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Cancels a delegation that you offered. Only the service provider that created the
        /// delegation can call this operation, and only while the delegation is <c>REQUESTED</c>.
        /// If the delegation is already <c>CANCELLED</c>, the operation returns it unchanged.
        /// For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CancelDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CancelDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CancelDelegation">REST API Reference for CancelDelegation Operation</seealso>
        public virtual Task<CancelDelegationResponse> CancelDelegationAsync(CancelDelegationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CancelDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CancelDelegationResponseUnmarshaller.Instance;

            return InvokeAsync<CancelDelegationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an access group. The default resource policy of the access group allows principals
        /// in your account to call the IssueGrantContext operation of IAM CODA Access if their
        /// identity-based policies also allow it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessGroup service method.</param>
        /// <returns>The response from the CreateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateAccessGroup">REST API Reference for CreateAccessGroup Operation</seealso>
        public virtual CreateAccessGroupResponse CreateAccessGroup(CreateAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAccessGroupResponseUnmarshaller.Instance;

            return Invoke<CreateAccessGroupResponse>(request, options);
        }
#else
        internal virtual CreateAccessGroupResponse CreateAccessGroup(CreateAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAccessGroupResponseUnmarshaller.Instance;

            return Invoke<CreateAccessGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an access group. The default resource policy of the access group allows principals
        /// in your account to call the IssueGrantContext operation of IAM CODA Access if their
        /// identity-based policies also allow it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateAccessGroup">REST API Reference for CreateAccessGroup Operation</seealso>
        public virtual Task<CreateAccessGroupResponse> CreateAccessGroupAsync(CreateAccessGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateAccessGroupResponseUnmarshaller.Instance;

            return InvokeAsync<CreateAccessGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a capability: a permission template that you can bundle in a package and delegate.
        /// If the request would exceed your quota for capabilities, the operation fails with
        /// <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCapability service method.</param>
        /// <returns>The response from the CreateCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateCapability">REST API Reference for CreateCapability Operation</seealso>
        public virtual CreateCapabilityResponse CreateCapability(CreateCapabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCapabilityResponseUnmarshaller.Instance;

            return Invoke<CreateCapabilityResponse>(request, options);
        }
#else
        internal virtual CreateCapabilityResponse CreateCapability(CreateCapabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCapabilityResponseUnmarshaller.Instance;

            return Invoke<CreateCapabilityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a capability: a permission template that you can bundle in a package and delegate.
        /// If the request would exceed your quota for capabilities, the operation fails with
        /// <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCapability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateCapability">REST API Reference for CreateCapability Operation</seealso>
        public virtual Task<CreateCapabilityResponse> CreateCapabilityAsync(CreateCapabilityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCapabilityResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCapabilityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Offers a package of capabilities to a customer account, or to an organization or organizational
        /// units (OUs) in Organizations. Your account must have an eligible Amazon Web Services
        /// Support plan; otherwise, the operation fails with <c>AccessDeniedException</c>. The
        /// delegation starts in <c>REQUESTED</c> status. If the customer does not accept or reject
        /// it within 7 days, it moves to <c>REQUEST_EXPIRED</c>. If the request would exceed
        /// your quota for pending delegations, or for the rate of delegations offered to the
        /// same target account, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegation service method.</param>
        /// <returns>The response from the CreateDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegation">REST API Reference for CreateDelegation Operation</seealso>
        public virtual CreateDelegationResponse CreateDelegation(CreateDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDelegationResponseUnmarshaller.Instance;

            return Invoke<CreateDelegationResponse>(request, options);
        }
#else
        internal virtual CreateDelegationResponse CreateDelegation(CreateDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDelegationResponseUnmarshaller.Instance;

            return Invoke<CreateDelegationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Offers a package of capabilities to a customer account, or to an organization or organizational
        /// units (OUs) in Organizations. Your account must have an eligible Amazon Web Services
        /// Support plan; otherwise, the operation fails with <c>AccessDeniedException</c>. The
        /// delegation starts in <c>REQUESTED</c> status. If the customer does not accept or reject
        /// it within 7 days, it moves to <c>REQUEST_EXPIRED</c>. If the request would exceed
        /// your quota for pending delegations, or for the rate of delegations offered to the
        /// same target account, the operation fails with <c>ServiceQuotaExceededException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegation">REST API Reference for CreateDelegation Operation</seealso>
        public virtual Task<CreateDelegationResponse> CreateDelegationAsync(CreateDelegationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDelegationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateDelegationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Proposes a new expiration date for a delegation. Only the service provider that created
        /// the delegation can call this operation, and only while the delegation is <c>ACCEPTED</c>,
        /// has not expired, and has no pending renewal. Otherwise, the operation fails with <c>ConflictException</c>.
        /// Your account must have an eligible Amazon Web Services Support plan; otherwise, the
        /// operation fails with <c>AccessDeniedException</c>.
        /// 
        ///  
        /// <para>
        /// The customer responds with AcceptDelegationRenewal or RejectDelegationRenewal. While
        /// the renewal is pending, the delegation's <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c>
        /// and its <c>Status</c> does not change. You cannot replace a pending renewal; propose
        /// a new one after the customer accepts or rejects it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegationRenewal service method.</param>
        /// <returns>The response from the CreateDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegationRenewal">REST API Reference for CreateDelegationRenewal Operation</seealso>
        public virtual CreateDelegationRenewalResponse CreateDelegationRenewal(CreateDelegationRenewalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDelegationRenewalResponseUnmarshaller.Instance;

            return Invoke<CreateDelegationRenewalResponse>(request, options);
        }
#else
        internal virtual CreateDelegationRenewalResponse CreateDelegationRenewal(CreateDelegationRenewalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDelegationRenewalResponseUnmarshaller.Instance;

            return Invoke<CreateDelegationRenewalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Proposes a new expiration date for a delegation. Only the service provider that created
        /// the delegation can call this operation, and only while the delegation is <c>ACCEPTED</c>,
        /// has not expired, and has no pending renewal. Otherwise, the operation fails with <c>ConflictException</c>.
        /// Your account must have an eligible Amazon Web Services Support plan; otherwise, the
        /// operation fails with <c>AccessDeniedException</c>.
        /// 
        ///  
        /// <para>
        /// The customer responds with AcceptDelegationRenewal or RejectDelegationRenewal. While
        /// the renewal is pending, the delegation's <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c>
        /// and its <c>Status</c> does not change. You cannot replace a pending renewal; propose
        /// a new one after the customer accepts or rejects it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateDelegationRenewal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreateDelegationRenewal">REST API Reference for CreateDelegationRenewal Operation</seealso>
        public virtual Task<CreateDelegationRenewalResponse> CreateDelegationRenewalAsync(CreateDelegationRenewalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateDelegationRenewalResponseUnmarshaller.Instance;

            return InvokeAsync<CreateDelegationRenewalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a package bundling one or more capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePackage service method.</param>
        /// <returns>The response from the CreatePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreatePackage">REST API Reference for CreatePackage Operation</seealso>
        public virtual CreatePackageResponse CreatePackage(CreatePackageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePackageResponseUnmarshaller.Instance;

            return Invoke<CreatePackageResponse>(request, options);
        }
#else
        internal virtual CreatePackageResponse CreatePackage(CreatePackageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePackageResponseUnmarshaller.Instance;

            return Invoke<CreatePackageResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a package bundling one or more capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePackage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ServiceQuotaExceededException">
        /// The request was rejected because it would exceed a service quota.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/CreatePackage">REST API Reference for CreatePackage Operation</seealso>
        public virtual Task<CreatePackageResponse> CreatePackageAsync(CreatePackageRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePackageResponseUnmarshaller.Instance;

            return InvokeAsync<CreatePackageResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified access group. If capability grants are associated with the access
        /// group, or a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status
        /// references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessGroup service method.</param>
        /// <returns>The response from the DeleteAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteAccessGroup">REST API Reference for DeleteAccessGroup Operation</seealso>
        public virtual DeleteAccessGroupResponse DeleteAccessGroup(DeleteAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAccessGroupResponseUnmarshaller.Instance;

            return Invoke<DeleteAccessGroupResponse>(request, options);
        }
#else
        internal virtual DeleteAccessGroupResponse DeleteAccessGroup(DeleteAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAccessGroupResponseUnmarshaller.Instance;

            return Invoke<DeleteAccessGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified access group. If capability grants are associated with the access
        /// group, or a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status
        /// references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteAccessGroup">REST API Reference for DeleteAccessGroup Operation</seealso>
        public virtual Task<DeleteAccessGroupResponse> DeleteAccessGroupAsync(DeleteAccessGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteAccessGroupResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteAccessGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified capability. If a package includes the capability, or a delegation
        /// in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status references it, the
        /// operation fails with <c>ConflictException</c>. You cannot delete an Amazon Web Services
        /// managed capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCapability service method.</param>
        /// <returns>The response from the DeleteCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteCapability">REST API Reference for DeleteCapability Operation</seealso>
        public virtual DeleteCapabilityResponse DeleteCapability(DeleteCapabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCapabilityResponseUnmarshaller.Instance;

            return Invoke<DeleteCapabilityResponse>(request, options);
        }
#else
        internal virtual DeleteCapabilityResponse DeleteCapability(DeleteCapabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCapabilityResponseUnmarshaller.Instance;

            return Invoke<DeleteCapabilityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified capability. If a package includes the capability, or a delegation
        /// in <c>REQUESTED</c>, <c>ACCEPTED</c>, or <c>SUSPENDED</c> status references it, the
        /// operation fails with <c>ConflictException</c>. You cannot delete an Amazon Web Services
        /// managed capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCapability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeleteCapability">REST API Reference for DeleteCapability Operation</seealso>
        public virtual Task<DeleteCapabilityResponse> DeleteCapabilityAsync(DeleteCapabilityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCapabilityResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCapabilityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the specified package. If a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>,
        /// or <c>SUSPENDED</c> status references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePackage service method.</param>
        /// <returns>The response from the DeletePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeletePackage">REST API Reference for DeletePackage Operation</seealso>
        public virtual DeletePackageResponse DeletePackage(DeletePackageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePackageResponseUnmarshaller.Instance;

            return Invoke<DeletePackageResponse>(request, options);
        }
#else
        internal virtual DeletePackageResponse DeletePackage(DeletePackageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePackageResponseUnmarshaller.Instance;

            return Invoke<DeletePackageResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the specified package. If a delegation in <c>REQUESTED</c>, <c>ACCEPTED</c>,
        /// or <c>SUSPENDED</c> status references it, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePackage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DeletePackage">REST API Reference for DeletePackage Operation</seealso>
        public virtual Task<DeletePackageResponse> DeletePackageAsync(DeletePackageRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePackageResponseUnmarshaller.Instance;

            return InvokeAsync<DeletePackageResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates a capability grant from an access group. If the capability grant is
        /// not associated with the access group, the operation fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCapabilityGrant service method.</param>
        /// <returns>The response from the DisassociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DisassociateCapabilityGrant">REST API Reference for DisassociateCapabilityGrant Operation</seealso>
        public virtual DisassociateCapabilityGrantResponse DisassociateCapabilityGrant(DisassociateCapabilityGrantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCapabilityGrantResponseUnmarshaller.Instance;

            return Invoke<DisassociateCapabilityGrantResponse>(request, options);
        }
#else
        internal virtual DisassociateCapabilityGrantResponse DisassociateCapabilityGrant(DisassociateCapabilityGrantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCapabilityGrantResponseUnmarshaller.Instance;

            return Invoke<DisassociateCapabilityGrantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disassociates a capability grant from an access group. If the capability grant is
        /// not associated with the access group, the operation fails with <c>ResourceNotFoundException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateCapabilityGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/DisassociateCapabilityGrant">REST API Reference for DisassociateCapabilityGrant Operation</seealso>
        public virtual Task<DisassociateCapabilityGrantResponse> DisassociateCapabilityGrantAsync(DisassociateCapabilityGrantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateCapabilityGrantResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateCapabilityGrantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroup service method.</param>
        /// <returns>The response from the GetAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroup">REST API Reference for GetAccessGroup Operation</seealso>
        public virtual GetAccessGroupResponse GetAccessGroup(GetAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessGroupResponseUnmarshaller.Instance;

            return Invoke<GetAccessGroupResponse>(request, options);
        }
#else
        internal virtual GetAccessGroupResponse GetAccessGroup(GetAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessGroupResponseUnmarshaller.Instance;

            return Invoke<GetAccessGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroup">REST API Reference for GetAccessGroup Operation</seealso>
        public virtual Task<GetAccessGroupResponse> GetAccessGroupAsync(GetAccessGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessGroupResponseUnmarshaller.Instance;

            return InvokeAsync<GetAccessGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the resource policy of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroupPolicy service method.</param>
        /// <returns>The response from the GetAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroupPolicy">REST API Reference for GetAccessGroupPolicy Operation</seealso>
        public virtual GetAccessGroupPolicyResponse GetAccessGroupPolicy(GetAccessGroupPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessGroupPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessGroupPolicyResponseUnmarshaller.Instance;

            return Invoke<GetAccessGroupPolicyResponse>(request, options);
        }
#else
        internal virtual GetAccessGroupPolicyResponse GetAccessGroupPolicy(GetAccessGroupPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessGroupPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessGroupPolicyResponseUnmarshaller.Instance;

            return Invoke<GetAccessGroupPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the resource policy of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetAccessGroupPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetAccessGroupPolicy">REST API Reference for GetAccessGroupPolicy Operation</seealso>
        public virtual Task<GetAccessGroupPolicyResponse> GetAccessGroupPolicyAsync(GetAccessGroupPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetAccessGroupPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetAccessGroupPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetAccessGroupPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapability service method.</param>
        /// <returns>The response from the GetCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapability">REST API Reference for GetCapability Operation</seealso>
        public virtual GetCapabilityResponse GetCapability(GetCapabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCapabilityResponseUnmarshaller.Instance;

            return Invoke<GetCapabilityResponse>(request, options);
        }
#else
        internal virtual GetCapabilityResponse GetCapability(GetCapabilityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCapabilityResponseUnmarshaller.Instance;

            return Invoke<GetCapabilityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the specified capability.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapability service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCapability service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapability">REST API Reference for GetCapability Operation</seealso>
        public virtual Task<GetCapabilityResponse> GetCapabilityAsync(GetCapabilityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCapabilityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCapabilityResponseUnmarshaller.Instance;

            return InvokeAsync<GetCapabilityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified capability grant.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapabilityGrant service method.</param>
        /// <returns>The response from the GetCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapabilityGrant">REST API Reference for GetCapabilityGrant Operation</seealso>
        public virtual GetCapabilityGrantResponse GetCapabilityGrant(GetCapabilityGrantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCapabilityGrantResponseUnmarshaller.Instance;

            return Invoke<GetCapabilityGrantResponse>(request, options);
        }
#else
        internal virtual GetCapabilityGrantResponse GetCapabilityGrant(GetCapabilityGrantRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCapabilityGrantResponseUnmarshaller.Instance;

            return Invoke<GetCapabilityGrantResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the specified capability grant.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCapabilityGrant service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCapabilityGrant service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetCapabilityGrant">REST API Reference for GetCapabilityGrant Operation</seealso>
        public virtual Task<GetCapabilityGrantResponse> GetCapabilityGrantAsync(GetCapabilityGrantRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCapabilityGrantRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCapabilityGrantResponseUnmarshaller.Instance;

            return InvokeAsync<GetCapabilityGrantResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified delegation, including the permissions that each capability provisions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDelegation service method.</param>
        /// <returns>The response from the GetDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetDelegation">REST API Reference for GetDelegation Operation</seealso>
        public virtual GetDelegationResponse GetDelegation(GetDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDelegationResponseUnmarshaller.Instance;

            return Invoke<GetDelegationResponse>(request, options);
        }
#else
        internal virtual GetDelegationResponse GetDelegation(GetDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDelegationResponseUnmarshaller.Instance;

            return Invoke<GetDelegationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the specified delegation, including the permissions that each capability provisions.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetDelegation">REST API Reference for GetDelegation Operation</seealso>
        public virtual Task<GetDelegationResponse> GetDelegationAsync(GetDelegationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetDelegationResponseUnmarshaller.Instance;

            return InvokeAsync<GetDelegationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLinkedAccount service method.</param>
        /// <returns>The response from the GetLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetLinkedAccount">REST API Reference for GetLinkedAccount Operation</seealso>
        public virtual GetLinkedAccountResponse GetLinkedAccount(GetLinkedAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetLinkedAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetLinkedAccountResponseUnmarshaller.Instance;

            return Invoke<GetLinkedAccountResponse>(request, options);
        }
#else
        internal virtual GetLinkedAccountResponse GetLinkedAccount(GetLinkedAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetLinkedAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetLinkedAccountResponseUnmarshaller.Instance;

            return Invoke<GetLinkedAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetLinkedAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetLinkedAccount">REST API Reference for GetLinkedAccount Operation</seealso>
        public virtual Task<GetLinkedAccountResponse> GetLinkedAccountAsync(GetLinkedAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetLinkedAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetLinkedAccountResponseUnmarshaller.Instance;

            return InvokeAsync<GetLinkedAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the specified package.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPackage service method.</param>
        /// <returns>The response from the GetPackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetPackage">REST API Reference for GetPackage Operation</seealso>
        public virtual GetPackageResponse GetPackage(GetPackageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPackageResponseUnmarshaller.Instance;

            return Invoke<GetPackageResponse>(request, options);
        }
#else
        internal virtual GetPackageResponse GetPackage(GetPackageRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPackageResponseUnmarshaller.Instance;

            return Invoke<GetPackageResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the specified package.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPackage service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPackage service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetPackage">REST API Reference for GetPackage Operation</seealso>
        public virtual Task<GetPackageResponse> GetPackageAsync(GetPackageRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPackageRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPackageResponseUnmarshaller.Instance;

            return InvokeAsync<GetPackageResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Returns the settings of your service provider account, including the session context
        /// mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSettings service method.</param>
        /// <returns>The response from the GetSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetSettings">REST API Reference for GetSettings Operation</seealso>
        public virtual GetSettingsResponse GetSettings(GetSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSettingsResponseUnmarshaller.Instance;

            return Invoke<GetSettingsResponse>(request, options);
        }
#else
        internal virtual GetSettingsResponse GetSettings(GetSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSettingsResponseUnmarshaller.Instance;

            return Invoke<GetSettingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Returns the settings of your service provider account, including the session context
        /// mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetSettings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/GetSettings">REST API Reference for GetSettings Operation</seealso>
        public virtual Task<GetSettingsResponse> GetSettingsAsync(GetSettingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetSettingsResponseUnmarshaller.Instance;

            return InvokeAsync<GetSettingsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists your access groups.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessGroups service method.</param>
        /// <returns>The response from the ListAccessGroups service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListAccessGroups">REST API Reference for ListAccessGroups Operation</seealso>
        public virtual ListAccessGroupsResponse ListAccessGroups(ListAccessGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAccessGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAccessGroupsResponseUnmarshaller.Instance;

            return Invoke<ListAccessGroupsResponse>(request, options);
        }
#else
        internal virtual ListAccessGroupsResponse ListAccessGroups(ListAccessGroupsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAccessGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAccessGroupsResponseUnmarshaller.Instance;

            return Invoke<ListAccessGroupsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists your access groups.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListAccessGroups service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListAccessGroups service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListAccessGroups">REST API Reference for ListAccessGroups Operation</seealso>
        public virtual Task<ListAccessGroupsResponse> ListAccessGroupsAsync(ListAccessGroupsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListAccessGroupsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListAccessGroupsResponseUnmarshaller.Instance;

            return InvokeAsync<ListAccessGroupsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists your capabilities or Amazon Web Services managed capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilities service method.</param>
        /// <returns>The response from the ListCapabilities service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilities">REST API Reference for ListCapabilities Operation</seealso>
        public virtual ListCapabilitiesResponse ListCapabilities(ListCapabilitiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCapabilitiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCapabilitiesResponseUnmarshaller.Instance;

            return Invoke<ListCapabilitiesResponse>(request, options);
        }
#else
        internal virtual ListCapabilitiesResponse ListCapabilities(ListCapabilitiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCapabilitiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCapabilitiesResponseUnmarshaller.Instance;

            return Invoke<ListCapabilitiesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists your capabilities or Amazon Web Services managed capabilities.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilities service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCapabilities service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilities">REST API Reference for ListCapabilities Operation</seealso>
        public virtual Task<ListCapabilitiesResponse> ListCapabilitiesAsync(ListCapabilitiesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCapabilitiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCapabilitiesResponseUnmarshaller.Instance;

            return InvokeAsync<ListCapabilitiesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists your capability grants. The target account of a delegation can list that delegation's
        /// grants; see <c>CapabilityArn</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilityGrants service method.</param>
        /// <returns>The response from the ListCapabilityGrants service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilityGrants">REST API Reference for ListCapabilityGrants Operation</seealso>
        public virtual ListCapabilityGrantsResponse ListCapabilityGrants(ListCapabilityGrantsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCapabilityGrantsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCapabilityGrantsResponseUnmarshaller.Instance;

            return Invoke<ListCapabilityGrantsResponse>(request, options);
        }
#else
        internal virtual ListCapabilityGrantsResponse ListCapabilityGrants(ListCapabilityGrantsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCapabilityGrantsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCapabilityGrantsResponseUnmarshaller.Instance;

            return Invoke<ListCapabilityGrantsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists your capability grants. The target account of a delegation can list that delegation's
        /// grants; see <c>CapabilityArn</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCapabilityGrants service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCapabilityGrants service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListCapabilityGrants">REST API Reference for ListCapabilityGrants Operation</seealso>
        public virtual Task<ListCapabilityGrantsResponse> ListCapabilityGrantsAsync(ListCapabilityGrantsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCapabilityGrantsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCapabilityGrantsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCapabilityGrantsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the delegations that you offered (<c>OUTGOING</c>) or that target your account
        /// (<c>INCOMING</c>).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDelegations service method.</param>
        /// <returns>The response from the ListDelegations service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListDelegations">REST API Reference for ListDelegations Operation</seealso>
        public virtual ListDelegationsResponse ListDelegations(ListDelegationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDelegationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDelegationsResponseUnmarshaller.Instance;

            return Invoke<ListDelegationsResponse>(request, options);
        }
#else
        internal virtual ListDelegationsResponse ListDelegations(ListDelegationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDelegationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDelegationsResponseUnmarshaller.Instance;

            return Invoke<ListDelegationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the delegations that you offered (<c>OUTGOING</c>) or that target your account
        /// (<c>INCOMING</c>).
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListDelegations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListDelegations service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListDelegations">REST API Reference for ListDelegations Operation</seealso>
        public virtual Task<ListDelegationsResponse> ListDelegationsAsync(ListDelegationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListDelegationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListDelegationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListDelegationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists your linked accounts, which are the accounts that you have capability grants
        /// for.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListLinkedAccounts service method.</param>
        /// <returns>The response from the ListLinkedAccounts service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListLinkedAccounts">REST API Reference for ListLinkedAccounts Operation</seealso>
        public virtual ListLinkedAccountsResponse ListLinkedAccounts(ListLinkedAccountsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListLinkedAccountsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListLinkedAccountsResponseUnmarshaller.Instance;

            return Invoke<ListLinkedAccountsResponse>(request, options);
        }
#else
        internal virtual ListLinkedAccountsResponse ListLinkedAccounts(ListLinkedAccountsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListLinkedAccountsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListLinkedAccountsResponseUnmarshaller.Instance;

            return Invoke<ListLinkedAccountsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists your linked accounts, which are the accounts that you have capability grants
        /// for.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListLinkedAccounts service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListLinkedAccounts service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListLinkedAccounts">REST API Reference for ListLinkedAccounts Operation</seealso>
        public virtual Task<ListLinkedAccountsResponse> ListLinkedAccountsAsync(ListLinkedAccountsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListLinkedAccountsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListLinkedAccountsResponseUnmarshaller.Instance;

            return InvokeAsync<ListLinkedAccountsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists your packages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPackages service method.</param>
        /// <returns>The response from the ListPackages service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListPackages">REST API Reference for ListPackages Operation</seealso>
        public virtual ListPackagesResponse ListPackages(ListPackagesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPackagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPackagesResponseUnmarshaller.Instance;

            return Invoke<ListPackagesResponse>(request, options);
        }
#else
        internal virtual ListPackagesResponse ListPackages(ListPackagesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPackagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPackagesResponseUnmarshaller.Instance;

            return Invoke<ListPackagesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists your packages.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPackages service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPackages service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListPackages">REST API Reference for ListPackages Operation</seealso>
        public virtual Task<ListPackagesResponse> ListPackagesAsync(ListPackagesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPackagesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPackagesResponseUnmarshaller.Instance;

            return InvokeAsync<ListPackagesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags attached to the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Lists the tags attached to the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets the resource policy of the specified access group. The change can take a short
        /// time to apply to calls to the IssueGrantContext operation of IAM CODA Access.
        /// 
        ///  
        /// <para>
        /// An empty policy document resets the access group to its default policy, which allows
        /// principals in the owning account to call that operation if their identity-based policies
        /// also allow it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAccessGroupPolicy service method.</param>
        /// <returns>The response from the PutAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/PutAccessGroupPolicy">REST API Reference for PutAccessGroupPolicy Operation</seealso>
        public virtual PutAccessGroupPolicyResponse PutAccessGroupPolicy(PutAccessGroupPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAccessGroupPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAccessGroupPolicyResponseUnmarshaller.Instance;

            return Invoke<PutAccessGroupPolicyResponse>(request, options);
        }
#else
        internal virtual PutAccessGroupPolicyResponse PutAccessGroupPolicy(PutAccessGroupPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAccessGroupPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAccessGroupPolicyResponseUnmarshaller.Instance;

            return Invoke<PutAccessGroupPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets the resource policy of the specified access group. The change can take a short
        /// time to apply to calls to the IssueGrantContext operation of IAM CODA Access.
        /// 
        ///  
        /// <para>
        /// An empty policy document resets the access group to its default policy, which allows
        /// principals in the owning account to call that operation if their identity-based policies
        /// also allow it.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutAccessGroupPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutAccessGroupPolicy service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/PutAccessGroupPolicy">REST API Reference for PutAccessGroupPolicy Operation</seealso>
        public virtual Task<PutAccessGroupPolicyResponse> PutAccessGroupPolicyAsync(PutAccessGroupPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutAccessGroupPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutAccessGroupPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<PutAccessGroupPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Rejects a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>REJECTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegation service method.</param>
        /// <returns>The response from the RejectDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegation">REST API Reference for RejectDelegation Operation</seealso>
        public virtual RejectDelegationResponse RejectDelegation(RejectDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectDelegationResponseUnmarshaller.Instance;

            return Invoke<RejectDelegationResponse>(request, options);
        }
#else
        internal virtual RejectDelegationResponse RejectDelegation(RejectDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectDelegationResponseUnmarshaller.Instance;

            return Invoke<RejectDelegationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Rejects a delegation that was offered to your account or organization. Only the customer
        /// that the delegation targets can call this operation, and only while the delegation
        /// is <c>REQUESTED</c>. If the delegation is already <c>REJECTED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegation">REST API Reference for RejectDelegation Operation</seealso>
        public virtual Task<RejectDelegationResponse> RejectDelegationAsync(RejectDelegationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectDelegationResponseUnmarshaller.Instance;

            return InvokeAsync<RejectDelegationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Rejects a pending renewal. The delegation keeps its current <c>ExpiresAt</c> value.
        /// Only the customer that the delegation targets can call this operation, and only while
        /// the delegation is <c>ACCEPTED</c> and has a pending renewal. Otherwise, the operation
        /// fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegationRenewal service method.</param>
        /// <returns>The response from the RejectDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegationRenewal">REST API Reference for RejectDelegationRenewal Operation</seealso>
        public virtual RejectDelegationRenewalResponse RejectDelegationRenewal(RejectDelegationRenewalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectDelegationRenewalResponseUnmarshaller.Instance;

            return Invoke<RejectDelegationRenewalResponse>(request, options);
        }
#else
        internal virtual RejectDelegationRenewalResponse RejectDelegationRenewal(RejectDelegationRenewalRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectDelegationRenewalResponseUnmarshaller.Instance;

            return Invoke<RejectDelegationRenewalResponse>(request, options);
        }
#endif

        /// <summary>
        /// Rejects a pending renewal. The delegation keeps its current <c>ExpiresAt</c> value.
        /// Only the customer that the delegation targets can call this operation, and only while
        /// the delegation is <c>ACCEPTED</c> and has a pending renewal. Otherwise, the operation
        /// fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RejectDelegationRenewal service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RejectDelegationRenewal service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RejectDelegationRenewal">REST API Reference for RejectDelegationRenewal Operation</seealso>
        public virtual Task<RejectDelegationRenewalResponse> RejectDelegationRenewalAsync(RejectDelegationRenewalRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RejectDelegationRenewalRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RejectDelegationRenewalResponseUnmarshaller.Instance;

            return InvokeAsync<RejectDelegationRenewalResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Revokes a delegation. Only the service provider that created the delegation or the
        /// customer that it targets can call this operation, and only while the delegation is
        /// <c>ACCEPTED</c>. If the delegation is already <c>REVOKED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeDelegation service method.</param>
        /// <returns>The response from the RevokeDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RevokeDelegation">REST API Reference for RevokeDelegation Operation</seealso>
        public virtual RevokeDelegationResponse RevokeDelegation(RevokeDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeDelegationResponseUnmarshaller.Instance;

            return Invoke<RevokeDelegationResponse>(request, options);
        }
#else
        internal virtual RevokeDelegationResponse RevokeDelegation(RevokeDelegationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeDelegationResponseUnmarshaller.Instance;

            return Invoke<RevokeDelegationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Revokes a delegation. Only the service provider that created the delegation or the
        /// customer that it targets can call this operation, and only while the delegation is
        /// <c>ACCEPTED</c>. If the delegation is already <c>REVOKED</c>, the operation returns
        /// it unchanged. For any other status, the operation fails with <c>ConflictException</c>.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeDelegation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RevokeDelegation service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/RevokeDelegation">REST API Reference for RevokeDelegation Operation</seealso>
        public virtual Task<RevokeDelegationResponse> RevokeDelegationAsync(RevokeDelegationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeDelegationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeDelegationResponseUnmarshaller.Instance;

            return InvokeAsync<RevokeDelegationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds or overwrites tags on the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Adds or overwrites tags on the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the specified tags from the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes the specified tags from the specified resource.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the name or description of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessGroup service method.</param>
        /// <returns>The response from the UpdateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateAccessGroup">REST API Reference for UpdateAccessGroup Operation</seealso>
        public virtual UpdateAccessGroupResponse UpdateAccessGroup(UpdateAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAccessGroupResponseUnmarshaller.Instance;

            return Invoke<UpdateAccessGroupResponse>(request, options);
        }
#else
        internal virtual UpdateAccessGroupResponse UpdateAccessGroup(UpdateAccessGroupRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAccessGroupResponseUnmarshaller.Instance;

            return Invoke<UpdateAccessGroupResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the name or description of the specified access group.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateAccessGroup service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateAccessGroup service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateAccessGroup">REST API Reference for UpdateAccessGroup Operation</seealso>
        public virtual Task<UpdateAccessGroupResponse> UpdateAccessGroupAsync(UpdateAccessGroupRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateAccessGroupRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateAccessGroupResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateAccessGroupResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the display name of the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateLinkedAccount service method.</param>
        /// <returns>The response from the UpdateLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateLinkedAccount">REST API Reference for UpdateLinkedAccount Operation</seealso>
        public virtual UpdateLinkedAccountResponse UpdateLinkedAccount(UpdateLinkedAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateLinkedAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateLinkedAccountResponseUnmarshaller.Instance;

            return Invoke<UpdateLinkedAccountResponse>(request, options);
        }
#else
        internal virtual UpdateLinkedAccountResponse UpdateLinkedAccount(UpdateLinkedAccountRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateLinkedAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateLinkedAccountResponseUnmarshaller.Instance;

            return Invoke<UpdateLinkedAccountResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the display name of the specified linked account.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateLinkedAccount service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateLinkedAccount service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ResourceNotFoundException">
        /// The request was rejected because it referenced a resource that does not exist.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateLinkedAccount">REST API Reference for UpdateLinkedAccount Operation</seealso>
        public virtual Task<UpdateLinkedAccountResponse> UpdateLinkedAccountAsync(UpdateLinkedAccountRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateLinkedAccountRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateLinkedAccountResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateLinkedAccountResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Replaces the session context mapping of your service provider account. The operation
        /// replaces the entire mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSettings service method.</param>
        /// <returns>The response from the UpdateSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateSettings">REST API Reference for UpdateSettings Operation</seealso>
        public virtual UpdateSettingsResponse UpdateSettings(UpdateSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSettingsResponseUnmarshaller.Instance;

            return Invoke<UpdateSettingsResponse>(request, options);
        }
#else
        internal virtual UpdateSettingsResponse UpdateSettings(UpdateSettingsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSettingsResponseUnmarshaller.Instance;

            return Invoke<UpdateSettingsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Replaces the session context mapping of your service provider account. The operation
        /// replaces the entire mapping.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateSettings service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateSettings service method, as returned by CODA.</returns>
        /// <exception cref="Amazon.CODA.Model.AccessDeniedException">
        /// You don't have permission to perform this action.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the resource.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.InternalServerException">
        /// The request failed because of an unexpected server-side error.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ThrottlingException">
        /// The request was rejected because of throttling.
        /// </exception>
        /// <exception cref="Amazon.CODA.Model.ValidationException">
        /// The request was rejected because the input is not valid.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/coda-2026-10-07/UpdateSettings">REST API Reference for UpdateSettings Operation</seealso>
        public virtual Task<UpdateSettingsResponse> UpdateSettingsAsync(UpdateSettingsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateSettingsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateSettingsResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateSettingsResponse>(request, options, cancellationToken);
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
