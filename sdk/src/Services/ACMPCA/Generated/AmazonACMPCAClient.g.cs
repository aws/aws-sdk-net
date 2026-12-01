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
using Amazon.ACMPCA.Model;
using Amazon.ACMPCA.Model.Internal.MarshallTransformations;
using Amazon.ACMPCA.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.ACMPCA
{
    /// <summary>
    /// <para>Implementation for accessing ACMPCA</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// This is the <i>Amazon Web Services Private Certificate Authority API Reference</i>.
    /// It provides descriptions, syntax, and usage examples for each of the actions and data
    /// types involved in creating and managing a private certificate authority (CA) for your
    /// organization.
    /// 
    ///  
    /// <para>
    /// The documentation for each action shows the API request parameters and the JSON response.
    /// Alternatively, you can use one of the Amazon Web Services SDKs to access an API that
    /// is tailored to the programming language or platform that you prefer. For more information,
    /// see <a href="https://aws.amazon.com/tools/#SDKs">Amazon Web Services SDKs</a>.
    /// </para>
    ///  
    /// <para>
    /// Each Amazon Web Services Private CA API operation has a quota that determines the
    /// number of times the operation can be called per second. Amazon Web Services Private
    /// CA throttles API requests at different rates depending on the operation. Throttling
    /// means that Amazon Web Services Private CA rejects an otherwise valid request because
    /// the request exceeds the operation's quota for the number of requests per second. When
    /// a request is throttled, Amazon Web Services Private CA returns a <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/CommonErrors.html">ThrottlingException</a>
    /// error. Amazon Web Services Private CA does not guarantee a minimum request rate for
    /// APIs. 
    /// </para>
    ///  
    /// <para>
    /// To see an up-to-date list of your Amazon Web Services Private CA quotas, or to request
    /// a quota increase, log into your Amazon Web Services account and visit the <a href="https://console.aws.amazon.com/servicequotas/">Service
    /// Quotas</a> console.
    /// </para>
    /// </summary>
    public partial class AmazonACMPCAClient : AmazonServiceClient, IAmazonACMPCA
    {
        private static IServiceMetadata serviceMetadata = new AmazonACMPCAMetadata();
        private IACMPCAPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IACMPCAPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new ACMPCAPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonACMPCAClient with the credentials loaded from the application's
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
        public AmazonACMPCAClient() : base(new AmazonACMPCAConfig()) { }

        /// <summary>
        /// Constructs AmazonACMPCAClient with the credentials loaded from the application's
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
        public AmazonACMPCAClient(RegionEndpoint region) : base(new AmazonACMPCAConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonACMPCAClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonACMPCAClient Configuration Object</param>
        public AmazonACMPCAClient(AmazonACMPCAConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonACMPCAClient(AWSCredentials credentials)
            : this(credentials, new AmazonACMPCAConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonACMPCAClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonACMPCAConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Credentials and an
        /// AmazonACMPCAClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonACMPCAClient Configuration Object</param>
        public AmazonACMPCAClient(AWSCredentials credentials, AmazonACMPCAConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonACMPCAClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonACMPCAConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonACMPCAClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonACMPCAConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonACMPCAClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonACMPCAClient Configuration Object</param>
        public AmazonACMPCAClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonACMPCAConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonACMPCAClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonACMPCAConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonACMPCAClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonACMPCAConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonACMPCAClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonACMPCAClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonACMPCAClient Configuration Object</param>
        public AmazonACMPCAClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonACMPCAConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonACMPCAEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonACMPCAAuthSchemeHandler());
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
        /// Creates replicas of an <c>ACTIVE</c> multi-Region private certificate authority (CA)
        /// in up to 20 Amazon Web Services Regions. Call this operation in the Region of the
        /// primary CA. Each replica has the same Amazon Resource Name (ARN) as the primary CA,
        /// except for the Region, and counts against the CA quota of its Region.
        /// 
        ///  
        /// <para>
        /// If the request is not valid, for example because the primary CA is not <c>ACTIVE</c>,
        /// the operation returns an error and creates no replicas.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA processes each Region independently and lists the results
        /// under <c>Successful</c> or <c>Failed</c>. For more information about failure reasons,
        /// see <c>FailedReplica</c>.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>acm-pca:CreateCertificateAuthorityReplica</c>
        /// permission on the primary CA, and the <c>acm-pca:CreateCertificateAuthority</c> permission
        /// in each replica Region. If you tag the replicas, you must also have the <c>acm-pca:TagCertificateAuthority</c>
        /// permission in each replica Region. Amazon Web Services Private CA checks <c>acm-pca:CreateCertificateAuthorityReplica</c>
        /// once for each replica. If any replica is denied, the whole request is denied and Amazon
        /// Web Services Private CA creates no replicas.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA creates replicas asynchronously. To check the status
        /// of each replica, use the <c>ListCertificateAuthorityReplicas</c> operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchCreateCertificateAuthorityReplica service method.</param>
        /// <returns>The response from the BatchCreateCertificateAuthorityReplica service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/BatchCreateCertificateAuthorityReplica">REST API Reference for BatchCreateCertificateAuthorityReplica Operation</seealso>
        public virtual BatchCreateCertificateAuthorityReplicaResponse BatchCreateCertificateAuthorityReplica(BatchCreateCertificateAuthorityReplicaRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchCreateCertificateAuthorityReplicaRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchCreateCertificateAuthorityReplicaResponseUnmarshaller.Instance;

            return Invoke<BatchCreateCertificateAuthorityReplicaResponse>(request, options);
        }
#else
        internal virtual BatchCreateCertificateAuthorityReplicaResponse BatchCreateCertificateAuthorityReplica(BatchCreateCertificateAuthorityReplicaRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchCreateCertificateAuthorityReplicaRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchCreateCertificateAuthorityReplicaResponseUnmarshaller.Instance;

            return Invoke<BatchCreateCertificateAuthorityReplicaResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates replicas of an <c>ACTIVE</c> multi-Region private certificate authority (CA)
        /// in up to 20 Amazon Web Services Regions. Call this operation in the Region of the
        /// primary CA. Each replica has the same Amazon Resource Name (ARN) as the primary CA,
        /// except for the Region, and counts against the CA quota of its Region.
        /// 
        ///  
        /// <para>
        /// If the request is not valid, for example because the primary CA is not <c>ACTIVE</c>,
        /// the operation returns an error and creates no replicas.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA processes each Region independently and lists the results
        /// under <c>Successful</c> or <c>Failed</c>. For more information about failure reasons,
        /// see <c>FailedReplica</c>.
        /// </para>
        ///  
        /// <para>
        /// To use this operation, you must have the <c>acm-pca:CreateCertificateAuthorityReplica</c>
        /// permission on the primary CA, and the <c>acm-pca:CreateCertificateAuthority</c> permission
        /// in each replica Region. If you tag the replicas, you must also have the <c>acm-pca:TagCertificateAuthority</c>
        /// permission in each replica Region. Amazon Web Services Private CA checks <c>acm-pca:CreateCertificateAuthorityReplica</c>
        /// once for each replica. If any replica is denied, the whole request is denied and Amazon
        /// Web Services Private CA creates no replicas.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA creates replicas asynchronously. To check the status
        /// of each replica, use the <c>ListCertificateAuthorityReplicas</c> operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the BatchCreateCertificateAuthorityReplica service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the BatchCreateCertificateAuthorityReplica service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/BatchCreateCertificateAuthorityReplica">REST API Reference for BatchCreateCertificateAuthorityReplica Operation</seealso>
        public virtual Task<BatchCreateCertificateAuthorityReplicaResponse> BatchCreateCertificateAuthorityReplicaAsync(BatchCreateCertificateAuthorityReplicaRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = BatchCreateCertificateAuthorityReplicaRequestMarshaller.Instance;
            options.ResponseUnmarshaller = BatchCreateCertificateAuthorityReplicaResponseUnmarshaller.Instance;

            return InvokeAsync<BatchCreateCertificateAuthorityReplicaResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a root or subordinate private certificate authority (CA). You must specify
        /// the CA configuration, an optional configuration for Online Certificate Status Protocol
        /// (OCSP) and/or a certificate revocation list (CRL), the CA type, and an optional idempotency
        /// token to avoid accidental creation of multiple CAs. The CA configuration specifies
        /// the name of the algorithm and key size to be used to create the CA private key, the
        /// type of signing algorithm that the CA uses, and X.500 subject information. The OCSP
        /// configuration can optionally specify a custom URL for the OCSP responder. The CRL
        /// configuration specifies the CRL expiration period in days (the validity period of
        /// the CRL), the Amazon S3 bucket that will contain the CRL, and a CNAME alias for the
        /// S3 bucket that is included in certificates issued by the CA. If successful, this action
        /// returns the Amazon Resource Name (ARN) of the CA.
        /// 
        ///  <note> 
        /// <para>
        /// Both Amazon Web Services Private CA and the IAM principal must have permission to
        /// write to the S3 bucket that you specify. If the IAM principal making the call does
        /// not have permission to write to the bucket, then an exception is thrown. For more
        /// information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#s3-policies">Access
        /// policies for CRLs in Amazon S3</a>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Amazon Web Services Private CA assets that are stored in Amazon S3 can be protected
        /// with encryption. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#crl-encryption">Encrypting
        /// Your CRLs</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthority service method.</param>
        /// <returns>The response from the CreateCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidPolicyException">
        /// The resource policy is invalid or is missing a required statement. For general information
        /// about IAM policy and statement structure, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#access_policies-json">Overview
        /// of JSON Policies</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthority">REST API Reference for CreateCertificateAuthority Operation</seealso>
        public virtual CreateCertificateAuthorityResponse CreateCertificateAuthority(CreateCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual CreateCertificateAuthorityResponse CreateCertificateAuthority(CreateCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a root or subordinate private certificate authority (CA). You must specify
        /// the CA configuration, an optional configuration for Online Certificate Status Protocol
        /// (OCSP) and/or a certificate revocation list (CRL), the CA type, and an optional idempotency
        /// token to avoid accidental creation of multiple CAs. The CA configuration specifies
        /// the name of the algorithm and key size to be used to create the CA private key, the
        /// type of signing algorithm that the CA uses, and X.500 subject information. The OCSP
        /// configuration can optionally specify a custom URL for the OCSP responder. The CRL
        /// configuration specifies the CRL expiration period in days (the validity period of
        /// the CRL), the Amazon S3 bucket that will contain the CRL, and a CNAME alias for the
        /// S3 bucket that is included in certificates issued by the CA. If successful, this action
        /// returns the Amazon Resource Name (ARN) of the CA.
        /// 
        ///  <note> 
        /// <para>
        /// Both Amazon Web Services Private CA and the IAM principal must have permission to
        /// write to the S3 bucket that you specify. If the IAM principal making the call does
        /// not have permission to write to the bucket, then an exception is thrown. For more
        /// information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#s3-policies">Access
        /// policies for CRLs in Amazon S3</a>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Amazon Web Services Private CA assets that are stored in Amazon S3 can be protected
        /// with encryption. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#crl-encryption">Encrypting
        /// Your CRLs</a>.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidPolicyException">
        /// The resource policy is invalid or is missing a required statement. For general information
        /// about IAM policy and statement structure, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#access_policies-json">Overview
        /// of JSON Policies</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthority">REST API Reference for CreateCertificateAuthority Operation</seealso>
        public virtual Task<CreateCertificateAuthorityResponse> CreateCertificateAuthorityAsync(CreateCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCertificateAuthorityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Associates an Amazon Web Services resource with a service-affiliated private certificate
        /// authority (CA), authorizing the affiliated Amazon Web Services service to use the
        /// CA to issue certificates for that resource. The association is identified by the private
        /// CA and the Amazon Resource Name (ARN) of the associated resource. This operation is
        /// idempotent; associating a resource that is already associated with the private CA
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthorityAssociation service method.</param>
        /// <returns>The response from the CreateCertificateAuthorityAssociation service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the specified
        /// resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthorityAssociation">REST API Reference for CreateCertificateAuthorityAssociation Operation</seealso>
        public virtual CreateCertificateAuthorityAssociationResponse CreateCertificateAuthorityAssociation(CreateCertificateAuthorityAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityAssociationResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityAssociationResponse>(request, options);
        }
#else
        internal virtual CreateCertificateAuthorityAssociationResponse CreateCertificateAuthorityAssociation(CreateCertificateAuthorityAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityAssociationResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Associates an Amazon Web Services resource with a service-affiliated private certificate
        /// authority (CA), authorizing the affiliated Amazon Web Services service to use the
        /// CA to issue certificates for that resource. The association is identified by the private
        /// CA and the Amazon Resource Name (ARN) of the associated resource. This operation is
        /// idempotent; associating a resource that is already associated with the private CA
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthorityAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCertificateAuthorityAssociation service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the specified
        /// resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthorityAssociation">REST API Reference for CreateCertificateAuthorityAssociation Operation</seealso>
        public virtual Task<CreateCertificateAuthorityAssociationResponse> CreateCertificateAuthorityAssociationAsync(CreateCertificateAuthorityAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCertificateAuthorityAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates an audit report that lists every time that your CA private key is used to
        /// issue a certificate. The <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_IssueCertificate.html">IssueCertificate</a>
        /// and <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_RevokeCertificate.html">RevokeCertificate</a>
        /// actions use the private key.
        /// 
        ///  
        /// <para>
        /// To save the audit report to your designated Amazon S3 bucket, you must create a bucket
        /// policy that grants Amazon Web Services Private CA permission to access and write to
        /// it. For an example policy, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaAuditReport.html#s3-access">Prepare
        /// an Amazon S3 bucket for audit reports</a>.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA assets that are stored in Amazon S3 can be protected
        /// with encryption. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaAuditReport.html#audit-report-encryption">Encrypting
        /// Your Audit Reports</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// You can generate a maximum of one report every 30 minutes.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthorityAuditReport service method.</param>
        /// <returns>The response from the CreateCertificateAuthorityAuditReport service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthorityAuditReport">REST API Reference for CreateCertificateAuthorityAuditReport Operation</seealso>
        public virtual CreateCertificateAuthorityAuditReportResponse CreateCertificateAuthorityAuditReport(CreateCertificateAuthorityAuditReportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityAuditReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityAuditReportResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityAuditReportResponse>(request, options);
        }
#else
        internal virtual CreateCertificateAuthorityAuditReportResponse CreateCertificateAuthorityAuditReport(CreateCertificateAuthorityAuditReportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityAuditReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityAuditReportResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityAuditReportResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates an audit report that lists every time that your CA private key is used to
        /// issue a certificate. The <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_IssueCertificate.html">IssueCertificate</a>
        /// and <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_RevokeCertificate.html">RevokeCertificate</a>
        /// actions use the private key.
        /// 
        ///  
        /// <para>
        /// To save the audit report to your designated Amazon S3 bucket, you must create a bucket
        /// policy that grants Amazon Web Services Private CA permission to access and write to
        /// it. For an example policy, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaAuditReport.html#s3-access">Prepare
        /// an Amazon S3 bucket for audit reports</a>.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA assets that are stored in Amazon S3 can be protected
        /// with encryption. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaAuditReport.html#audit-report-encryption">Encrypting
        /// Your Audit Reports</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// You can generate a maximum of one report every 30 minutes.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthorityAuditReport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCertificateAuthorityAuditReport service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthorityAuditReport">REST API Reference for CreateCertificateAuthorityAuditReport Operation</seealso>
        public virtual Task<CreateCertificateAuthorityAuditReportResponse> CreateCertificateAuthorityAuditReportAsync(CreateCertificateAuthorityAuditReportRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityAuditReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityAuditReportResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCertificateAuthorityAuditReportResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a replica of an <c>ACTIVE</c> multi-Region private certificate authority (CA)
        /// in the Amazon Web Services Region that you specify. Call this operation in the Region
        /// of the primary CA. The replica has the same Amazon Resource Name (ARN) as the primary
        /// CA, except for the Region, and counts against the CA quota of its Region. If the Region
        /// already has a replica, the operation returns a <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// Amazon Web Services Private CA creates the replica in its Region with your credentials.
        /// To use this operation, you must also have the <c>acm-pca:CreateCertificateAuthority</c>
        /// permission in the replica Region, and the <c>acm-pca:TagCertificateAuthority</c> permission
        /// there if you tag the replica.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA creates replicas asynchronously. To check the status
        /// of the replica, use the <c>ListCertificateAuthorityReplicas</c> operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthorityReplica service method.</param>
        /// <returns>The response from the CreateCertificateAuthorityReplica service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the specified
        /// resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthorityReplica">REST API Reference for CreateCertificateAuthorityReplica Operation</seealso>
        public virtual CreateCertificateAuthorityReplicaResponse CreateCertificateAuthorityReplica(CreateCertificateAuthorityReplicaRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityReplicaRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityReplicaResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityReplicaResponse>(request, options);
        }
#else
        internal virtual CreateCertificateAuthorityReplicaResponse CreateCertificateAuthorityReplica(CreateCertificateAuthorityReplicaRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityReplicaRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityReplicaResponseUnmarshaller.Instance;

            return Invoke<CreateCertificateAuthorityReplicaResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a replica of an <c>ACTIVE</c> multi-Region private certificate authority (CA)
        /// in the Amazon Web Services Region that you specify. Call this operation in the Region
        /// of the primary CA. The replica has the same Amazon Resource Name (ARN) as the primary
        /// CA, except for the Region, and counts against the CA quota of its Region. If the Region
        /// already has a replica, the operation returns a <c>ConflictException</c>.
        /// 
        ///  
        /// <para>
        /// Amazon Web Services Private CA creates the replica in its Region with your credentials.
        /// To use this operation, you must also have the <c>acm-pca:CreateCertificateAuthority</c>
        /// permission in the replica Region, and the <c>acm-pca:TagCertificateAuthority</c> permission
        /// there if you tag the replica.
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA creates replicas asynchronously. To check the status
        /// of the replica, use the <c>ListCertificateAuthorityReplicas</c> operation.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateCertificateAuthorityReplica service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateCertificateAuthorityReplica service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the specified
        /// resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreateCertificateAuthorityReplica">REST API Reference for CreateCertificateAuthorityReplica Operation</seealso>
        public virtual Task<CreateCertificateAuthorityReplicaResponse> CreateCertificateAuthorityReplicaAsync(CreateCertificateAuthorityReplicaRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateCertificateAuthorityReplicaRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateCertificateAuthorityReplicaResponseUnmarshaller.Instance;

            return InvokeAsync<CreateCertificateAuthorityReplicaResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Grants one or more permissions on a private CA to the Certificate Manager (ACM) service
        /// principal (<c>acm.amazonaws.com</c>). These permissions allow ACM to issue and renew
        /// ACM certificates that reside in the same Amazon Web Services account as the CA.
        /// 
        ///  
        /// <para>
        /// You can list current permissions with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListPermissions.html">ListPermissions</a>
        /// action and revoke them with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePermission.html">DeletePermission</a>
        /// action.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Permissions</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the private CA and the certificates it issues reside in the same account, you can
        /// use <c>CreatePermission</c> to grant permissions for ACM to carry out automatic certificate
        /// renewals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For automatic certificate renewal to succeed, the ACM service principal needs permissions
        /// to create, retrieve, and list certificates.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the private CA and the ACM certificates reside in different accounts, then permissions
        /// cannot be used to enable automatic renewals. Instead, the ACM certificate owner must
        /// set up a resource-based policy to enable cross-account issuance and renewals. For
        /// more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using
        /// a Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePermission service method.</param>
        /// <returns>The response from the CreatePermission service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.PermissionAlreadyExistsException">
        /// The designated permission has already been given to the user.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreatePermission">REST API Reference for CreatePermission Operation</seealso>
        public virtual CreatePermissionResponse CreatePermission(CreatePermissionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePermissionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePermissionResponseUnmarshaller.Instance;

            return Invoke<CreatePermissionResponse>(request, options);
        }
#else
        internal virtual CreatePermissionResponse CreatePermission(CreatePermissionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePermissionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePermissionResponseUnmarshaller.Instance;

            return Invoke<CreatePermissionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Grants one or more permissions on a private CA to the Certificate Manager (ACM) service
        /// principal (<c>acm.amazonaws.com</c>). These permissions allow ACM to issue and renew
        /// ACM certificates that reside in the same Amazon Web Services account as the CA.
        /// 
        ///  
        /// <para>
        /// You can list current permissions with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListPermissions.html">ListPermissions</a>
        /// action and revoke them with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePermission.html">DeletePermission</a>
        /// action.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Permissions</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the private CA and the certificates it issues reside in the same account, you can
        /// use <c>CreatePermission</c> to grant permissions for ACM to carry out automatic certificate
        /// renewals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For automatic certificate renewal to succeed, the ACM service principal needs permissions
        /// to create, retrieve, and list certificates.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the private CA and the ACM certificates reside in different accounts, then permissions
        /// cannot be used to enable automatic renewals. Instead, the ACM certificate owner must
        /// set up a resource-based policy to enable cross-account issuance and renewals. For
        /// more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using
        /// a Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreatePermission service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreatePermission service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.PermissionAlreadyExistsException">
        /// The designated permission has already been given to the user.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/CreatePermission">REST API Reference for CreatePermission Operation</seealso>
        public virtual Task<CreatePermissionResponse> CreatePermissionAsync(CreatePermissionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreatePermissionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreatePermissionResponseUnmarshaller.Instance;

            return InvokeAsync<CreatePermissionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a private certificate authority (CA). You must provide the Amazon Resource
        /// Name (ARN) of the private CA that you want to delete. You can find the ARN by calling
        /// the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>
        /// action. 
        /// 
        ///  <note> 
        /// <para>
        /// Deleting a CA will invalidate other CAs and certificates below it in your CA hierarchy.
        /// </para>
        ///  </note> 
        /// <para>
        /// Before you can delete a CA that you have created and activated, you must disable it.
        /// To do this, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UpdateCertificateAuthority.html">UpdateCertificateAuthority</a>
        /// action and set the <b>CertificateAuthorityStatus</b> parameter to <c>DISABLED</c>.
        /// 
        /// </para>
        ///  
        /// <para>
        /// Additionally, you can delete a CA if you are waiting for it to be created (that is,
        /// the status of the CA is <c>CREATING</c>). You can also delete it if the CA has been
        /// created but you haven't yet imported the signed certificate into Amazon Web Services
        /// Private CA (that is, the status of the CA is <c>PENDING_CERTIFICATE</c>). 
        /// </para>
        ///  
        /// <para>
        /// When you successfully call <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeleteCertificateAuthority.html">DeleteCertificateAuthority</a>,
        /// the CA's status changes to <c>DELETED</c>. However, the CA won't be permanently deleted
        /// until the restoration period has passed. By default, if you do not set the <c>PermanentDeletionTimeInDays</c>
        /// parameter, the CA remains restorable for 30 days. You can set the parameter from 7
        /// to 30 days. The <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DescribeCertificateAuthority.html">DescribeCertificateAuthority</a>
        /// action returns the time remaining in the restoration window of a private CA in the
        /// <c>DELETED</c> state. To restore an eligible CA, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_RestoreCertificateAuthority.html">RestoreCertificateAuthority</a>
        /// action.
        /// </para>
        ///  <important> 
        /// <para>
        /// A private CA can be deleted if it is in the <c>PENDING_CERTIFICATE</c>, <c>CREATING</c>,
        /// <c>EXPIRED</c>, <c>DISABLED</c>, or <c>FAILED</c> state. To delete a CA in the <c>ACTIVE</c>
        /// state, you must first disable it, or else the delete request results in an exception.
        /// If you are deleting a private CA in the <c>PENDING_CERTIFICATE</c> or <c>DISABLED</c>
        /// state, you can set the length of its restoration period to 7-30 days. The default
        /// is 30. During this time, the status is set to <c>DELETED</c> and the CA can be restored.
        /// A private CA deleted in the <c>CREATING</c> or <c>FAILED</c> state has no assigned
        /// restoration period and cannot be restored.
        /// </para>
        ///  </important>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCertificateAuthority service method.</param>
        /// <returns>The response from the DeleteCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceInUseException">
        /// The requested resource can not be deleted or modified because it is currently in use.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeleteCertificateAuthority">REST API Reference for DeleteCertificateAuthority Operation</seealso>
        public virtual DeleteCertificateAuthorityResponse DeleteCertificateAuthority(DeleteCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<DeleteCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual DeleteCertificateAuthorityResponse DeleteCertificateAuthority(DeleteCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<DeleteCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a private certificate authority (CA). You must provide the Amazon Resource
        /// Name (ARN) of the private CA that you want to delete. You can find the ARN by calling
        /// the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>
        /// action. 
        /// 
        ///  <note> 
        /// <para>
        /// Deleting a CA will invalidate other CAs and certificates below it in your CA hierarchy.
        /// </para>
        ///  </note> 
        /// <para>
        /// Before you can delete a CA that you have created and activated, you must disable it.
        /// To do this, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UpdateCertificateAuthority.html">UpdateCertificateAuthority</a>
        /// action and set the <b>CertificateAuthorityStatus</b> parameter to <c>DISABLED</c>.
        /// 
        /// </para>
        ///  
        /// <para>
        /// Additionally, you can delete a CA if you are waiting for it to be created (that is,
        /// the status of the CA is <c>CREATING</c>). You can also delete it if the CA has been
        /// created but you haven't yet imported the signed certificate into Amazon Web Services
        /// Private CA (that is, the status of the CA is <c>PENDING_CERTIFICATE</c>). 
        /// </para>
        ///  
        /// <para>
        /// When you successfully call <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeleteCertificateAuthority.html">DeleteCertificateAuthority</a>,
        /// the CA's status changes to <c>DELETED</c>. However, the CA won't be permanently deleted
        /// until the restoration period has passed. By default, if you do not set the <c>PermanentDeletionTimeInDays</c>
        /// parameter, the CA remains restorable for 30 days. You can set the parameter from 7
        /// to 30 days. The <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DescribeCertificateAuthority.html">DescribeCertificateAuthority</a>
        /// action returns the time remaining in the restoration window of a private CA in the
        /// <c>DELETED</c> state. To restore an eligible CA, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_RestoreCertificateAuthority.html">RestoreCertificateAuthority</a>
        /// action.
        /// </para>
        ///  <important> 
        /// <para>
        /// A private CA can be deleted if it is in the <c>PENDING_CERTIFICATE</c>, <c>CREATING</c>,
        /// <c>EXPIRED</c>, <c>DISABLED</c>, or <c>FAILED</c> state. To delete a CA in the <c>ACTIVE</c>
        /// state, you must first disable it, or else the delete request results in an exception.
        /// If you are deleting a private CA in the <c>PENDING_CERTIFICATE</c> or <c>DISABLED</c>
        /// state, you can set the length of its restoration period to 7-30 days. The default
        /// is 30. During this time, the status is set to <c>DELETED</c> and the CA can be restored.
        /// A private CA deleted in the <c>CREATING</c> or <c>FAILED</c> state has no assigned
        /// restoration period and cannot be restored.
        /// </para>
        ///  </important>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceInUseException">
        /// The requested resource can not be deleted or modified because it is currently in use.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeleteCertificateAuthority">REST API Reference for DeleteCertificateAuthority Operation</seealso>
        public virtual Task<DeleteCertificateAuthorityResponse> DeleteCertificateAuthorityAsync(DeleteCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCertificateAuthorityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the association between an Amazon Web Services resource and a service-affiliated
        /// private certificate authority (CA). After the association is removed, the affiliated
        /// Amazon Web Services service can no longer use the CA to issue certificates for that
        /// resource. This operation is idempotent; removing an association that does not exist
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCertificateAuthorityAssociation service method.</param>
        /// <returns>The response from the DeleteCertificateAuthorityAssociation service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeleteCertificateAuthorityAssociation">REST API Reference for DeleteCertificateAuthorityAssociation Operation</seealso>
        public virtual DeleteCertificateAuthorityAssociationResponse DeleteCertificateAuthorityAssociation(DeleteCertificateAuthorityAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCertificateAuthorityAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCertificateAuthorityAssociationResponseUnmarshaller.Instance;

            return Invoke<DeleteCertificateAuthorityAssociationResponse>(request, options);
        }
#else
        internal virtual DeleteCertificateAuthorityAssociationResponse DeleteCertificateAuthorityAssociation(DeleteCertificateAuthorityAssociationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCertificateAuthorityAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCertificateAuthorityAssociationResponseUnmarshaller.Instance;

            return Invoke<DeleteCertificateAuthorityAssociationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Removes the association between an Amazon Web Services resource and a service-affiliated
        /// private certificate authority (CA). After the association is removed, the affiliated
        /// Amazon Web Services service can no longer use the CA to issue certificates for that
        /// resource. This operation is idempotent; removing an association that does not exist
        /// succeeds.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteCertificateAuthorityAssociation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteCertificateAuthorityAssociation service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeleteCertificateAuthorityAssociation">REST API Reference for DeleteCertificateAuthorityAssociation Operation</seealso>
        public virtual Task<DeleteCertificateAuthorityAssociationResponse> DeleteCertificateAuthorityAssociationAsync(DeleteCertificateAuthorityAssociationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteCertificateAuthorityAssociationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteCertificateAuthorityAssociationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteCertificateAuthorityAssociationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Revokes permissions on a private CA granted to the Certificate Manager (ACM) service
        /// principal (acm.amazonaws.com). 
        /// 
        ///  
        /// <para>
        /// These permissions allow ACM to issue and renew ACM certificates that reside in the
        /// same Amazon Web Services account as the CA. If you revoke these permissions, ACM will
        /// no longer renew the affected certificates automatically.
        /// </para>
        ///  
        /// <para>
        /// Permissions can be granted with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreatePermission.html">CreatePermission</a>
        /// action and listed with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListPermissions.html">ListPermissions</a>
        /// action. 
        /// </para>
        ///  
        /// <para>
        ///  <b>About Permissions</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the private CA and the certificates it issues reside in the same account, you can
        /// use <c>CreatePermission</c> to grant permissions for ACM to carry out automatic certificate
        /// renewals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For automatic certificate renewal to succeed, the ACM service principal needs permissions
        /// to create, retrieve, and list certificates.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the private CA and the ACM certificates reside in different accounts, then permissions
        /// cannot be used to enable automatic renewals. Instead, the ACM certificate owner must
        /// set up a resource-based policy to enable cross-account issuance and renewals. For
        /// more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using
        /// a Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePermission service method.</param>
        /// <returns>The response from the DeletePermission service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeletePermission">REST API Reference for DeletePermission Operation</seealso>
        public virtual DeletePermissionResponse DeletePermission(DeletePermissionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePermissionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePermissionResponseUnmarshaller.Instance;

            return Invoke<DeletePermissionResponse>(request, options);
        }
#else
        internal virtual DeletePermissionResponse DeletePermission(DeletePermissionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePermissionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePermissionResponseUnmarshaller.Instance;

            return Invoke<DeletePermissionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Revokes permissions on a private CA granted to the Certificate Manager (ACM) service
        /// principal (acm.amazonaws.com). 
        /// 
        ///  
        /// <para>
        /// These permissions allow ACM to issue and renew ACM certificates that reside in the
        /// same Amazon Web Services account as the CA. If you revoke these permissions, ACM will
        /// no longer renew the affected certificates automatically.
        /// </para>
        ///  
        /// <para>
        /// Permissions can be granted with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreatePermission.html">CreatePermission</a>
        /// action and listed with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListPermissions.html">ListPermissions</a>
        /// action. 
        /// </para>
        ///  
        /// <para>
        ///  <b>About Permissions</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the private CA and the certificates it issues reside in the same account, you can
        /// use <c>CreatePermission</c> to grant permissions for ACM to carry out automatic certificate
        /// renewals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For automatic certificate renewal to succeed, the ACM service principal needs permissions
        /// to create, retrieve, and list certificates.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the private CA and the ACM certificates reside in different accounts, then permissions
        /// cannot be used to enable automatic renewals. Instead, the ACM certificate owner must
        /// set up a resource-based policy to enable cross-account issuance and renewals. For
        /// more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using
        /// a Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePermission service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePermission service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeletePermission">REST API Reference for DeletePermission Operation</seealso>
        public virtual Task<DeletePermissionResponse> DeletePermissionAsync(DeletePermissionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePermissionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePermissionResponseUnmarshaller.Instance;

            return InvokeAsync<DeletePermissionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the resource-based policy attached to a private CA. Deletion will remove any
        /// access that the policy has granted. If there is no policy attached to the private
        /// CA, this action will return successful.
        /// 
        ///  
        /// <para>
        /// If you delete a policy that was applied through Amazon Web Services Resource Access
        /// Manager (RAM), the CA will be removed from all shares in which it was included. 
        /// </para>
        ///  
        /// <para>
        /// The Certificate Manager Service Linked Role that the policy supports is not affected
        /// when you delete the policy. 
        /// </para>
        ///  
        /// <para>
        /// The current policy can be shown with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetPolicy.html">GetPolicy</a>
        /// and updated with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_PutPolicy.html">PutPolicy</a>.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Policies</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A policy grants access on a private CA to an Amazon Web Services customer account,
        /// to Amazon Web Services Organizations, or to an Amazon Web Services Organizations unit.
        /// Policies are under the control of a CA administrator. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using a
        /// Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A policy permits a user of Certificate Manager (ACM) to issue ACM certificates signed
        /// by a CA in another account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For ACM to manage automatic renewal of these certificates, the ACM user must configure
        /// a Service Linked Role (SLR). The SLR allows the ACM service to assume the identity
        /// of the user, subject to confirmation against the Amazon Web Services Private CA policy.
        /// For more information, see <a href="https://docs.aws.amazon.com/acm/latest/userguide/acm-slr.html">Using
        /// a Service Linked Role with ACM</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Updates made in Amazon Web Services Resource Manager (RAM) are reflected in policies.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePolicy service method.</param>
        /// <returns>The response from the DeletePolicy service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LockoutPreventedException">
        /// The current action was prevented because it would lock the caller out from performing
        /// subsequent actions. Verify that the specified parameters would not result in the caller
        /// being denied access to the resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeletePolicy">REST API Reference for DeletePolicy Operation</seealso>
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
        /// Deletes the resource-based policy attached to a private CA. Deletion will remove any
        /// access that the policy has granted. If there is no policy attached to the private
        /// CA, this action will return successful.
        /// 
        ///  
        /// <para>
        /// If you delete a policy that was applied through Amazon Web Services Resource Access
        /// Manager (RAM), the CA will be removed from all shares in which it was included. 
        /// </para>
        ///  
        /// <para>
        /// The Certificate Manager Service Linked Role that the policy supports is not affected
        /// when you delete the policy. 
        /// </para>
        ///  
        /// <para>
        /// The current policy can be shown with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetPolicy.html">GetPolicy</a>
        /// and updated with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_PutPolicy.html">PutPolicy</a>.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Policies</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A policy grants access on a private CA to an Amazon Web Services customer account,
        /// to Amazon Web Services Organizations, or to an Amazon Web Services Organizations unit.
        /// Policies are under the control of a CA administrator. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using a
        /// Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A policy permits a user of Certificate Manager (ACM) to issue ACM certificates signed
        /// by a CA in another account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For ACM to manage automatic renewal of these certificates, the ACM user must configure
        /// a Service Linked Role (SLR). The SLR allows the ACM service to assume the identity
        /// of the user, subject to confirmation against the Amazon Web Services Private CA policy.
        /// For more information, see <a href="https://docs.aws.amazon.com/acm/latest/userguide/acm-slr.html">Using
        /// a Service Linked Role with ACM</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Updates made in Amazon Web Services Resource Manager (RAM) are reflected in policies.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeletePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeletePolicy service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LockoutPreventedException">
        /// The current action was prevented because it would lock the caller out from performing
        /// subsequent actions. Verify that the specified parameters would not result in the caller
        /// being denied access to the resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DeletePolicy">REST API Reference for DeletePolicy Operation</seealso>
        public virtual Task<DeletePolicyResponse> DeletePolicyAsync(DeletePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeletePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeletePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeletePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists information about your private certificate authority (CA) or one that has been
        /// shared with you. You specify the private CA on input by its ARN (Amazon Resource Name).
        /// The output contains the status of your CA. This can be any of the following: 
        /// 
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - Amazon Web Services Private CA is creating your private certificate
        /// authority.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING_CERTIFICATE</c> - The certificate is pending. You must use your Amazon
        /// Web Services Private CA-hosted or on-premises root or subordinate CA to sign your
        /// private CA CSR and then import it into Amazon Web Services Private CA. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - Your private CA is active.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISABLED</c> - Your private CA has been disabled.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXPIRED</c> - Your private CA certificate has expired.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Your private CA has failed. Your CA can fail because of problems
        /// such a network outage or back-end Amazon Web Services failure or other errors. A failed
        /// CA can never return to the pending state. You must create a new CA. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETED</c> - Your private CA is within the restoration period, after which it
        /// is permanently deleted. The length of time remaining in the CA's restoration period
        /// is also included in this action's output.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeCertificateAuthority service method.</param>
        /// <returns>The response from the DescribeCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DescribeCertificateAuthority">REST API Reference for DescribeCertificateAuthority Operation</seealso>
        public virtual DescribeCertificateAuthorityResponse DescribeCertificateAuthority(DescribeCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<DescribeCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual DescribeCertificateAuthorityResponse DescribeCertificateAuthority(DescribeCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<DescribeCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists information about your private certificate authority (CA) or one that has been
        /// shared with you. You specify the private CA on input by its ARN (Amazon Resource Name).
        /// The output contains the status of your CA. This can be any of the following: 
        /// 
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - Amazon Web Services Private CA is creating your private certificate
        /// authority.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING_CERTIFICATE</c> - The certificate is pending. You must use your Amazon
        /// Web Services Private CA-hosted or on-premises root or subordinate CA to sign your
        /// private CA CSR and then import it into Amazon Web Services Private CA. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - Your private CA is active.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DISABLED</c> - Your private CA has been disabled.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXPIRED</c> - Your private CA certificate has expired.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Your private CA has failed. Your CA can fail because of problems
        /// such a network outage or back-end Amazon Web Services failure or other errors. A failed
        /// CA can never return to the pending state. You must create a new CA. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETED</c> - Your private CA is within the restoration period, after which it
        /// is permanently deleted. The length of time remaining in the CA's restoration period
        /// is also included in this action's output.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DescribeCertificateAuthority">REST API Reference for DescribeCertificateAuthority Operation</seealso>
        public virtual Task<DescribeCertificateAuthorityResponse> DescribeCertificateAuthorityAsync(DescribeCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeCertificateAuthorityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists information about a specific audit report created by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthorityAuditReport.html">CreateCertificateAuthorityAuditReport</a>
        /// action. Audit information is created every time the certificate authority (CA) private
        /// key is used. The private key is used when you call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_IssueCertificate.html">IssueCertificate</a>
        /// action or the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_RevokeCertificate.html">RevokeCertificate</a>
        /// action.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeCertificateAuthorityAuditReport service method.</param>
        /// <returns>The response from the DescribeCertificateAuthorityAuditReport service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DescribeCertificateAuthorityAuditReport">REST API Reference for DescribeCertificateAuthorityAuditReport Operation</seealso>
        public virtual DescribeCertificateAuthorityAuditReportResponse DescribeCertificateAuthorityAuditReport(DescribeCertificateAuthorityAuditReportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeCertificateAuthorityAuditReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeCertificateAuthorityAuditReportResponseUnmarshaller.Instance;

            return Invoke<DescribeCertificateAuthorityAuditReportResponse>(request, options);
        }
#else
        internal virtual DescribeCertificateAuthorityAuditReportResponse DescribeCertificateAuthorityAuditReport(DescribeCertificateAuthorityAuditReportRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeCertificateAuthorityAuditReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeCertificateAuthorityAuditReportResponseUnmarshaller.Instance;

            return Invoke<DescribeCertificateAuthorityAuditReportResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists information about a specific audit report created by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthorityAuditReport.html">CreateCertificateAuthorityAuditReport</a>
        /// action. Audit information is created every time the certificate authority (CA) private
        /// key is used. The private key is used when you call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_IssueCertificate.html">IssueCertificate</a>
        /// action or the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_RevokeCertificate.html">RevokeCertificate</a>
        /// action.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DescribeCertificateAuthorityAuditReport service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DescribeCertificateAuthorityAuditReport service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/DescribeCertificateAuthorityAuditReport">REST API Reference for DescribeCertificateAuthorityAuditReport Operation</seealso>
        public virtual Task<DescribeCertificateAuthorityAuditReportResponse> DescribeCertificateAuthorityAuditReportAsync(DescribeCertificateAuthorityAuditReportRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DescribeCertificateAuthorityAuditReportRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DescribeCertificateAuthorityAuditReportResponseUnmarshaller.Instance;

            return InvokeAsync<DescribeCertificateAuthorityAuditReportResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves a certificate from your private CA or one that has been shared with you.
        /// The ARN of the certificate is returned when you call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_IssueCertificate.html">IssueCertificate</a>
        /// action. You must specify both the ARN of your private CA and the ARN of the issued
        /// certificate when calling the <b>GetCertificate</b> action. You can retrieve the certificate
        /// if it is in the <b>ISSUED</b>, <b>EXPIRED</b>, or <b>REVOKED</b> state. You can call
        /// the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthorityAuditReport.html">CreateCertificateAuthorityAuditReport</a>
        /// action to create a report that contains information about all of the certificates
        /// issued and revoked by your private CA.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificate service method.</param>
        /// <returns>The response from the GetCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetCertificate">REST API Reference for GetCertificate Operation</seealso>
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
        /// Retrieves a certificate from your private CA or one that has been shared with you.
        /// The ARN of the certificate is returned when you call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_IssueCertificate.html">IssueCertificate</a>
        /// action. You must specify both the ARN of your private CA and the ARN of the issued
        /// certificate when calling the <b>GetCertificate</b> action. You can retrieve the certificate
        /// if it is in the <b>ISSUED</b>, <b>EXPIRED</b>, or <b>REVOKED</b> state. You can call
        /// the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthorityAuditReport.html">CreateCertificateAuthorityAuditReport</a>
        /// action to create a report that contains information about all of the certificates
        /// issued and revoked by your private CA.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetCertificate">REST API Reference for GetCertificate Operation</seealso>
        public virtual Task<GetCertificateResponse> GetCertificateAsync(GetCertificateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateResponseUnmarshaller.Instance;

            return InvokeAsync<GetCertificateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the certificate and certificate chain for your private certificate authority
        /// (CA) or one that has been shared with you. Both the certificate and the chain are
        /// base64 PEM-encoded. The chain does not include the CA certificate. Each certificate
        /// in the chain signs the one before it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificateAuthorityCertificate service method.</param>
        /// <returns>The response from the GetCertificateAuthorityCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetCertificateAuthorityCertificate">REST API Reference for GetCertificateAuthorityCertificate Operation</seealso>
        public virtual GetCertificateAuthorityCertificateResponse GetCertificateAuthorityCertificate(GetCertificateAuthorityCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateAuthorityCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateAuthorityCertificateResponseUnmarshaller.Instance;

            return Invoke<GetCertificateAuthorityCertificateResponse>(request, options);
        }
#else
        internal virtual GetCertificateAuthorityCertificateResponse GetCertificateAuthorityCertificate(GetCertificateAuthorityCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateAuthorityCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateAuthorityCertificateResponseUnmarshaller.Instance;

            return Invoke<GetCertificateAuthorityCertificateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the certificate and certificate chain for your private certificate authority
        /// (CA) or one that has been shared with you. Both the certificate and the chain are
        /// base64 PEM-encoded. The chain does not include the CA certificate. Each certificate
        /// in the chain signs the one before it.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificateAuthorityCertificate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCertificateAuthorityCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetCertificateAuthorityCertificate">REST API Reference for GetCertificateAuthorityCertificate Operation</seealso>
        public virtual Task<GetCertificateAuthorityCertificateResponse> GetCertificateAuthorityCertificateAsync(GetCertificateAuthorityCertificateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateAuthorityCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateAuthorityCertificateResponseUnmarshaller.Instance;

            return InvokeAsync<GetCertificateAuthorityCertificateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the certificate signing request (CSR) for your private certificate authority
        /// (CA). The CSR is created when you call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>
        /// action. Sign the CSR with your Amazon Web Services Private CA-hosted or on-premises
        /// root or subordinate CA. Then import the signed certificate back into Amazon Web Services
        /// Private CA by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ImportCertificateAuthorityCertificate.html">ImportCertificateAuthorityCertificate</a>
        /// action. The CSR is returned as a base64 PEM-encoded string.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificateAuthorityCsr service method.</param>
        /// <returns>The response from the GetCertificateAuthorityCsr service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetCertificateAuthorityCsr">REST API Reference for GetCertificateAuthorityCsr Operation</seealso>
        public virtual GetCertificateAuthorityCsrResponse GetCertificateAuthorityCsr(GetCertificateAuthorityCsrRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateAuthorityCsrRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateAuthorityCsrResponseUnmarshaller.Instance;

            return Invoke<GetCertificateAuthorityCsrResponse>(request, options);
        }
#else
        internal virtual GetCertificateAuthorityCsrResponse GetCertificateAuthorityCsr(GetCertificateAuthorityCsrRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateAuthorityCsrRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateAuthorityCsrResponseUnmarshaller.Instance;

            return Invoke<GetCertificateAuthorityCsrResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the certificate signing request (CSR) for your private certificate authority
        /// (CA). The CSR is created when you call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>
        /// action. Sign the CSR with your Amazon Web Services Private CA-hosted or on-premises
        /// root or subordinate CA. Then import the signed certificate back into Amazon Web Services
        /// Private CA by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ImportCertificateAuthorityCertificate.html">ImportCertificateAuthorityCertificate</a>
        /// action. The CSR is returned as a base64 PEM-encoded string.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetCertificateAuthorityCsr service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetCertificateAuthorityCsr service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetCertificateAuthorityCsr">REST API Reference for GetCertificateAuthorityCsr Operation</seealso>
        public virtual Task<GetCertificateAuthorityCsrResponse> GetCertificateAuthorityCsrAsync(GetCertificateAuthorityCsrRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetCertificateAuthorityCsrRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetCertificateAuthorityCsrResponseUnmarshaller.Instance;

            return InvokeAsync<GetCertificateAuthorityCsrResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the resource-based policy attached to a private CA. If either the private
        /// CA resource or the policy cannot be found, this action returns a <c>ResourceNotFoundException</c>.
        /// 
        /// 
        ///  
        /// <para>
        /// The policy can be attached or updated with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_PutPolicy.html">PutPolicy</a>
        /// and removed with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePolicy.html">DeletePolicy</a>.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Policies</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A policy grants access on a private CA to an Amazon Web Services customer account,
        /// to Amazon Web Services Organizations, or to an Amazon Web Services Organizations unit.
        /// Policies are under the control of a CA administrator. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using a
        /// Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A policy permits a user of Certificate Manager (ACM) to issue ACM certificates signed
        /// by a CA in another account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For ACM to manage automatic renewal of these certificates, the ACM user must configure
        /// a Service Linked Role (SLR). The SLR allows the ACM service to assume the identity
        /// of the user, subject to confirmation against the Amazon Web Services Private CA policy.
        /// For more information, see <a href="https://docs.aws.amazon.com/acm/latest/userguide/acm-slr.html">Using
        /// a Service Linked Role with ACM</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Updates made in Amazon Web Services Resource Manager (RAM) are reflected in policies.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPolicy service method.</param>
        /// <returns>The response from the GetPolicy service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetPolicy">REST API Reference for GetPolicy Operation</seealso>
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
        /// Retrieves the resource-based policy attached to a private CA. If either the private
        /// CA resource or the policy cannot be found, this action returns a <c>ResourceNotFoundException</c>.
        /// 
        /// 
        ///  
        /// <para>
        /// The policy can be attached or updated with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_PutPolicy.html">PutPolicy</a>
        /// and removed with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePolicy.html">DeletePolicy</a>.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Policies</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A policy grants access on a private CA to an Amazon Web Services customer account,
        /// to Amazon Web Services Organizations, or to an Amazon Web Services Organizations unit.
        /// Policies are under the control of a CA administrator. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using a
        /// Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A policy permits a user of Certificate Manager (ACM) to issue ACM certificates signed
        /// by a CA in another account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For ACM to manage automatic renewal of these certificates, the ACM user must configure
        /// a Service Linked Role (SLR). The SLR allows the ACM service to assume the identity
        /// of the user, subject to confirmation against the Amazon Web Services Private CA policy.
        /// For more information, see <a href="https://docs.aws.amazon.com/acm/latest/userguide/acm-slr.html">Using
        /// a Service Linked Role with ACM</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Updates made in Amazon Web Services Resource Manager (RAM) are reflected in policies.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetPolicy service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/GetPolicy">REST API Reference for GetPolicy Operation</seealso>
        public virtual Task<GetPolicyResponse> GetPolicyAsync(GetPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Imports a signed private CA certificate into Amazon Web Services Private CA. This
        /// action is used when you are using a chain of trust whose root is located outside Amazon
        /// Web Services Private CA. Before you can call this action, the following preparations
        /// must in place:
        /// 
        ///  <ol> <li> 
        /// <para>
        /// In Amazon Web Services Private CA, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>
        /// action to create the private CA that you plan to back with the imported certificate.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetCertificateAuthorityCsr.html">GetCertificateAuthorityCsr</a>
        /// action to generate a certificate signing request (CSR).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Sign the CSR using a root or intermediate CA hosted by either an on-premises PKI hierarchy
        /// or by a commercial CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Create a certificate chain and copy the signed certificate and the certificate chain
        /// to your working directory.
        /// </para>
        ///  </li> </ol> 
        /// <para>
        /// Amazon Web Services Private CA supports three scenarios for installing a CA certificate:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Installing a certificate for a root CA hosted by Amazon Web Services Private CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Installing a subordinate CA certificate whose parent authority is hosted by Amazon
        /// Web Services Private CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Installing a subordinate CA certificate whose parent authority is externally hosted.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The following additional requirements apply when you import a CA certificate.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Only a self-signed certificate can be imported as a root CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A self-signed certificate cannot be imported as a subordinate CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Your certificate chain must not include the private CA certificate that you are importing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Your root CA must be the last certificate in your chain. The subordinate certificate,
        /// if any, that your root CA signed must be next to last. The subordinate certificate
        /// signed by the preceding subordinate CA must come next, and so on until your chain
        /// is built. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The chain must be PEM-encoded.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The maximum allowed size of a certificate is 32 KB.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The maximum allowed size of a certificate chain is 2 MB.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <i>Enforcement of Critical Constraints</i> 
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA allows the following extensions to be marked critical
        /// in the imported CA certificate or chain.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Authority key identifier
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Basic constraints (<i>must</i> be marked critical)
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Certificate policies
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Extended key usage
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Inhibit anyPolicy
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Issuer alternative name
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Key usage
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Name constraints
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Policy mappings
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject alternative name
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject directory attributes
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject key identifier
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject information access
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Amazon Web Services Private CA rejects the following extensions when they are marked
        /// critical in an imported CA certificate or chain.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Authority information access
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// CRL distribution points
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Freshest CRL
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Policy constraints
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Amazon Web Services Private Certificate Authority will also reject any other extension
        /// marked as critical not contained on the preceding list of allowed extensions.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportCertificateAuthorityCertificate service method.</param>
        /// <returns>The response from the ImportCertificateAuthorityCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.CertificateMismatchException">
        /// The certificate authority certificate you are importing does not comply with conditions
        /// specified in the certificate that signed it.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.MalformedCertificateException">
        /// One or more fields in the certificate are invalid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ImportCertificateAuthorityCertificate">REST API Reference for ImportCertificateAuthorityCertificate Operation</seealso>
        public virtual ImportCertificateAuthorityCertificateResponse ImportCertificateAuthorityCertificate(ImportCertificateAuthorityCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportCertificateAuthorityCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportCertificateAuthorityCertificateResponseUnmarshaller.Instance;

            return Invoke<ImportCertificateAuthorityCertificateResponse>(request, options);
        }
#else
        internal virtual ImportCertificateAuthorityCertificateResponse ImportCertificateAuthorityCertificate(ImportCertificateAuthorityCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportCertificateAuthorityCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportCertificateAuthorityCertificateResponseUnmarshaller.Instance;

            return Invoke<ImportCertificateAuthorityCertificateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Imports a signed private CA certificate into Amazon Web Services Private CA. This
        /// action is used when you are using a chain of trust whose root is located outside Amazon
        /// Web Services Private CA. Before you can call this action, the following preparations
        /// must in place:
        /// 
        ///  <ol> <li> 
        /// <para>
        /// In Amazon Web Services Private CA, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>
        /// action to create the private CA that you plan to back with the imported certificate.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetCertificateAuthorityCsr.html">GetCertificateAuthorityCsr</a>
        /// action to generate a certificate signing request (CSR).
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Sign the CSR using a root or intermediate CA hosted by either an on-premises PKI hierarchy
        /// or by a commercial CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Create a certificate chain and copy the signed certificate and the certificate chain
        /// to your working directory.
        /// </para>
        ///  </li> </ol> 
        /// <para>
        /// Amazon Web Services Private CA supports three scenarios for installing a CA certificate:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Installing a certificate for a root CA hosted by Amazon Web Services Private CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Installing a subordinate CA certificate whose parent authority is hosted by Amazon
        /// Web Services Private CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Installing a subordinate CA certificate whose parent authority is externally hosted.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The following additional requirements apply when you import a CA certificate.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Only a self-signed certificate can be imported as a root CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A self-signed certificate cannot be imported as a subordinate CA.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Your certificate chain must not include the private CA certificate that you are importing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Your root CA must be the last certificate in your chain. The subordinate certificate,
        /// if any, that your root CA signed must be next to last. The subordinate certificate
        /// signed by the preceding subordinate CA must come next, and so on until your chain
        /// is built. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The chain must be PEM-encoded.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The maximum allowed size of a certificate is 32 KB.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The maximum allowed size of a certificate chain is 2 MB.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <i>Enforcement of Critical Constraints</i> 
        /// </para>
        ///  
        /// <para>
        /// Amazon Web Services Private CA allows the following extensions to be marked critical
        /// in the imported CA certificate or chain.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Authority key identifier
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Basic constraints (<i>must</i> be marked critical)
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Certificate policies
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Extended key usage
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Inhibit anyPolicy
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Issuer alternative name
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Key usage
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Name constraints
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Policy mappings
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject alternative name
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject directory attributes
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject key identifier
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Subject information access
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Amazon Web Services Private CA rejects the following extensions when they are marked
        /// critical in an imported CA certificate or chain.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Authority information access
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// CRL distribution points
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Freshest CRL
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Policy constraints
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Amazon Web Services Private Certificate Authority will also reject any other extension
        /// marked as critical not contained on the preceding list of allowed extensions.
        /// </para>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ImportCertificateAuthorityCertificate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ImportCertificateAuthorityCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.CertificateMismatchException">
        /// The certificate authority certificate you are importing does not comply with conditions
        /// specified in the certificate that signed it.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.MalformedCertificateException">
        /// One or more fields in the certificate are invalid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ImportCertificateAuthorityCertificate">REST API Reference for ImportCertificateAuthorityCertificate Operation</seealso>
        public virtual Task<ImportCertificateAuthorityCertificateResponse> ImportCertificateAuthorityCertificateAsync(ImportCertificateAuthorityCertificateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ImportCertificateAuthorityCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ImportCertificateAuthorityCertificateResponseUnmarshaller.Instance;

            return InvokeAsync<ImportCertificateAuthorityCertificateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Uses your private certificate authority (CA), or one that has been shared with you,
        /// to issue a client certificate. This action returns the Amazon Resource Name (ARN)
        /// of the certificate. You can retrieve the certificate by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetCertificate.html">GetCertificate</a>
        /// action and specifying the ARN. 
        /// 
        ///  <note> 
        /// <para>
        /// You cannot use the ACM <b>ListCertificateAuthorities</b> action to retrieve the ARNs
        /// of the certificates that you issue by using Amazon Web Services Private CA.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueCertificate service method.</param>
        /// <returns>The response from the IssueCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the specified
        /// resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.MalformedCSRException">
        /// The certificate signing request is invalid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/IssueCertificate">REST API Reference for IssueCertificate Operation</seealso>
        public virtual IssueCertificateResponse IssueCertificate(IssueCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueCertificateResponseUnmarshaller.Instance;

            return Invoke<IssueCertificateResponse>(request, options);
        }
#else
        internal virtual IssueCertificateResponse IssueCertificate(IssueCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueCertificateResponseUnmarshaller.Instance;

            return Invoke<IssueCertificateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Uses your private certificate authority (CA), or one that has been shared with you,
        /// to issue a client certificate. This action returns the Amazon Resource Name (ARN)
        /// of the certificate. You can retrieve the certificate by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetCertificate.html">GetCertificate</a>
        /// action and specifying the ARN. 
        /// 
        ///  <note> 
        /// <para>
        /// You cannot use the ACM <b>ListCertificateAuthorities</b> action to retrieve the ARNs
        /// of the certificates that you issue by using Amazon Web Services Private CA.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the IssueCertificate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the IssueCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConflictException">
        /// The request was rejected because it conflicts with the current state of the specified
        /// resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.MalformedCSRException">
        /// The certificate signing request is invalid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/IssueCertificate">REST API Reference for IssueCertificate Operation</seealso>
        public virtual Task<IssueCertificateResponse> IssueCertificateAsync(IssueCertificateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = IssueCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = IssueCertificateResponseUnmarshaller.Instance;

            return InvokeAsync<IssueCertificateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the private certificate authorities that you created by using the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>
        /// action.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCertificateAuthorities service method.</param>
        /// <returns>The response from the ListCertificateAuthorities service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListCertificateAuthorities">REST API Reference for ListCertificateAuthorities Operation</seealso>
        public virtual ListCertificateAuthoritiesResponse ListCertificateAuthorities(ListCertificateAuthoritiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthoritiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthoritiesResponseUnmarshaller.Instance;

            return Invoke<ListCertificateAuthoritiesResponse>(request, options);
        }
#else
        internal virtual ListCertificateAuthoritiesResponse ListCertificateAuthorities(ListCertificateAuthoritiesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthoritiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthoritiesResponseUnmarshaller.Instance;

            return Invoke<ListCertificateAuthoritiesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the private certificate authorities that you created by using the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthority.html">CreateCertificateAuthority</a>
        /// action.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCertificateAuthorities service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCertificateAuthorities service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListCertificateAuthorities">REST API Reference for ListCertificateAuthorities Operation</seealso>
        public virtual Task<ListCertificateAuthoritiesResponse> ListCertificateAuthoritiesAsync(ListCertificateAuthoritiesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthoritiesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthoritiesResponseUnmarshaller.Instance;

            return InvokeAsync<ListCertificateAuthoritiesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the resource associations for a service-affiliated private certificate authority
        /// (CA). Each entry pairs the private CA with an associated Amazon Web Services resource.
        /// The results can be paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCertificateAuthorityAssociations service method.</param>
        /// <returns>The response from the ListCertificateAuthorityAssociations service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListCertificateAuthorityAssociations">REST API Reference for ListCertificateAuthorityAssociations Operation</seealso>
        public virtual ListCertificateAuthorityAssociationsResponse ListCertificateAuthorityAssociations(ListCertificateAuthorityAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthorityAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthorityAssociationsResponseUnmarshaller.Instance;

            return Invoke<ListCertificateAuthorityAssociationsResponse>(request, options);
        }
#else
        internal virtual ListCertificateAuthorityAssociationsResponse ListCertificateAuthorityAssociations(ListCertificateAuthorityAssociationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthorityAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthorityAssociationsResponseUnmarshaller.Instance;

            return Invoke<ListCertificateAuthorityAssociationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the resource associations for a service-affiliated private certificate authority
        /// (CA). Each entry pairs the private CA with an associated Amazon Web Services resource.
        /// The results can be paginated.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCertificateAuthorityAssociations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCertificateAuthorityAssociations service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListCertificateAuthorityAssociations">REST API Reference for ListCertificateAuthorityAssociations Operation</seealso>
        public virtual Task<ListCertificateAuthorityAssociationsResponse> ListCertificateAuthorityAssociationsAsync(ListCertificateAuthorityAssociationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthorityAssociationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthorityAssociationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListCertificateAuthorityAssociationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the replicas of a multi-Region private certificate authority (CA). Call this
        /// operation in the Region of the primary CA, and specify the ARN of the primary CA.
        /// The response does not include deleted replicas. We recommend using pagination to ensure
        /// that the operation returns quickly and successfully. To retrieve additional replicas,
        /// use the <c>NextToken</c> value from the response in a subsequent request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCertificateAuthorityReplicas service method.</param>
        /// <returns>The response from the ListCertificateAuthorityReplicas service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListCertificateAuthorityReplicas">REST API Reference for ListCertificateAuthorityReplicas Operation</seealso>
        public virtual ListCertificateAuthorityReplicasResponse ListCertificateAuthorityReplicas(ListCertificateAuthorityReplicasRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthorityReplicasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthorityReplicasResponseUnmarshaller.Instance;

            return Invoke<ListCertificateAuthorityReplicasResponse>(request, options);
        }
#else
        internal virtual ListCertificateAuthorityReplicasResponse ListCertificateAuthorityReplicas(ListCertificateAuthorityReplicasRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthorityReplicasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthorityReplicasResponseUnmarshaller.Instance;

            return Invoke<ListCertificateAuthorityReplicasResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the replicas of a multi-Region private certificate authority (CA). Call this
        /// operation in the Region of the primary CA, and specify the ARN of the primary CA.
        /// The response does not include deleted replicas. We recommend using pagination to ensure
        /// that the operation returns quickly and successfully. To retrieve additional replicas,
        /// use the <c>NextToken</c> value from the response in a subsequent request.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListCertificateAuthorityReplicas service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListCertificateAuthorityReplicas service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListCertificateAuthorityReplicas">REST API Reference for ListCertificateAuthorityReplicas Operation</seealso>
        public virtual Task<ListCertificateAuthorityReplicasResponse> ListCertificateAuthorityReplicasAsync(ListCertificateAuthorityReplicasRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListCertificateAuthorityReplicasRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListCertificateAuthorityReplicasResponseUnmarshaller.Instance;

            return InvokeAsync<ListCertificateAuthorityReplicasResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// List all permissions on a private CA, if any, granted to the Certificate Manager (ACM)
        /// service principal (acm.amazonaws.com). 
        /// 
        ///  
        /// <para>
        /// These permissions allow ACM to issue and renew ACM certificates that reside in the
        /// same Amazon Web Services account as the CA. 
        /// </para>
        ///  
        /// <para>
        /// Permissions can be granted with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreatePermission.html">CreatePermission</a>
        /// action and revoked with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePermission.html">DeletePermission</a>
        /// action.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Permissions</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the private CA and the certificates it issues reside in the same account, you can
        /// use <c>CreatePermission</c> to grant permissions for ACM to carry out automatic certificate
        /// renewals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For automatic certificate renewal to succeed, the ACM service principal needs permissions
        /// to create, retrieve, and list certificates.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the private CA and the ACM certificates reside in different accounts, then permissions
        /// cannot be used to enable automatic renewals. Instead, the ACM certificate owner must
        /// set up a resource-based policy to enable cross-account issuance and renewals. For
        /// more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using
        /// a Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissions service method.</param>
        /// <returns>The response from the ListPermissions service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListPermissions">REST API Reference for ListPermissions Operation</seealso>
        public virtual ListPermissionsResponse ListPermissions(ListPermissionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionsResponseUnmarshaller.Instance;

            return Invoke<ListPermissionsResponse>(request, options);
        }
#else
        internal virtual ListPermissionsResponse ListPermissions(ListPermissionsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionsResponseUnmarshaller.Instance;

            return Invoke<ListPermissionsResponse>(request, options);
        }
#endif

        /// <summary>
        /// List all permissions on a private CA, if any, granted to the Certificate Manager (ACM)
        /// service principal (acm.amazonaws.com). 
        /// 
        ///  
        /// <para>
        /// These permissions allow ACM to issue and renew ACM certificates that reside in the
        /// same Amazon Web Services account as the CA. 
        /// </para>
        ///  
        /// <para>
        /// Permissions can be granted with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreatePermission.html">CreatePermission</a>
        /// action and revoked with the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePermission.html">DeletePermission</a>
        /// action.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Permissions</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If the private CA and the certificates it issues reside in the same account, you can
        /// use <c>CreatePermission</c> to grant permissions for ACM to carry out automatic certificate
        /// renewals.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For automatic certificate renewal to succeed, the ACM service principal needs permissions
        /// to create, retrieve, and list certificates.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the private CA and the ACM certificates reside in different accounts, then permissions
        /// cannot be used to enable automatic renewals. Instead, the ACM certificate owner must
        /// set up a resource-based policy to enable cross-account issuance and renewals. For
        /// more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using
        /// a Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListPermissions service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListPermissions service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidNextTokenException">
        /// The token specified in the <c>NextToken</c> argument is not valid. Use the token returned
        /// from your previous call to <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListPermissions">REST API Reference for ListPermissions Operation</seealso>
        public virtual Task<ListPermissionsResponse> ListPermissionsAsync(ListPermissionsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListPermissionsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListPermissionsResponseUnmarshaller.Instance;

            return InvokeAsync<ListPermissionsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the tags, if any, that are associated with your private CA or one that has been
        /// shared with you. Tags are labels that you can use to identify and organize your CAs.
        /// Each tag consists of a key and an optional value. Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_TagCertificateAuthority.html">TagCertificateAuthority</a>
        /// action to add one or more tags to your CA. Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UntagCertificateAuthority.html">UntagCertificateAuthority</a>
        /// action to remove tags.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTags service method.</param>
        /// <returns>The response from the ListTags service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListTags">REST API Reference for ListTags Operation</seealso>
        public virtual ListTagsResponse ListTags(ListTagsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsResponseUnmarshaller.Instance;

            return Invoke<ListTagsResponse>(request, options);
        }
#else
        internal virtual ListTagsResponse ListTags(ListTagsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsResponseUnmarshaller.Instance;

            return Invoke<ListTagsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the tags, if any, that are associated with your private CA or one that has been
        /// shared with you. Tags are labels that you can use to identify and organize your CAs.
        /// Each tag consists of a key and an optional value. Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_TagCertificateAuthority.html">TagCertificateAuthority</a>
        /// action to add one or more tags to your CA. Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UntagCertificateAuthority.html">UntagCertificateAuthority</a>
        /// action to remove tags.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTags service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTags service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/ListTags">REST API Reference for ListTags Operation</seealso>
        public virtual Task<ListTagsResponse> ListTagsAsync(ListTagsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Attaches a resource-based policy to a private CA. 
        /// 
        ///  
        /// <para>
        /// A policy can also be applied by sharing a private CA through Amazon Web Services Resource
        /// Access Manager (RAM). For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  
        /// <para>
        /// The policy can be displayed with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetPolicy.html">GetPolicy</a>
        /// and removed with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePolicy.html">DeletePolicy</a>.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Policies</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A policy grants access on a private CA to an Amazon Web Services customer account,
        /// to Amazon Web Services Organizations, or to an Amazon Web Services Organizations unit.
        /// Policies are under the control of a CA administrator. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using a
        /// Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A policy permits a user of Certificate Manager (ACM) to issue ACM certificates signed
        /// by a CA in another account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For ACM to manage automatic renewal of these certificates, the ACM user must configure
        /// a Service Linked Role (SLR). The SLR allows the ACM service to assume the identity
        /// of the user, subject to confirmation against the Amazon Web Services Private CA policy.
        /// For more information, see <a href="https://docs.aws.amazon.com/acm/latest/userguide/acm-slr.html">Using
        /// a Service Linked Role with ACM</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Updates made in Amazon Web Services Resource Manager (RAM) are reflected in policies.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutPolicy service method.</param>
        /// <returns>The response from the PutPolicy service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidPolicyException">
        /// The resource policy is invalid or is missing a required statement. For general information
        /// about IAM policy and statement structure, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#access_policies-json">Overview
        /// of JSON Policies</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LockoutPreventedException">
        /// The current action was prevented because it would lock the caller out from performing
        /// subsequent actions. Verify that the specified parameters would not result in the caller
        /// being denied access to the resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/PutPolicy">REST API Reference for PutPolicy Operation</seealso>
        public virtual PutPolicyResponse PutPolicy(PutPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutPolicyResponseUnmarshaller.Instance;

            return Invoke<PutPolicyResponse>(request, options);
        }
#else
        internal virtual PutPolicyResponse PutPolicy(PutPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutPolicyResponseUnmarshaller.Instance;

            return Invoke<PutPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Attaches a resource-based policy to a private CA. 
        /// 
        ///  
        /// <para>
        /// A policy can also be applied by sharing a private CA through Amazon Web Services Resource
        /// Access Manager (RAM). For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  
        /// <para>
        /// The policy can be displayed with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_GetPolicy.html">GetPolicy</a>
        /// and removed with <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeletePolicy.html">DeletePolicy</a>.
        /// </para>
        ///  
        /// <para>
        ///  <b>About Policies</b> 
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A policy grants access on a private CA to an Amazon Web Services customer account,
        /// to Amazon Web Services Organizations, or to an Amazon Web Services Organizations unit.
        /// Policies are under the control of a CA administrator. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-rbp.html">Using a
        /// Resource Based Policy with Amazon Web Services Private CA</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A policy permits a user of Certificate Manager (ACM) to issue ACM certificates signed
        /// by a CA in another account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For ACM to manage automatic renewal of these certificates, the ACM user must configure
        /// a Service Linked Role (SLR). The SLR allows the ACM service to assume the identity
        /// of the user, subject to confirmation against the Amazon Web Services Private CA policy.
        /// For more information, see <a href="https://docs.aws.amazon.com/acm/latest/userguide/acm-slr.html">Using
        /// a Service Linked Role with ACM</a>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Updates made in Amazon Web Services Resource Manager (RAM) are reflected in policies.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/pca-ram.html">Attach
        /// a Policy for Cross-Account Access</a>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutPolicy service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidPolicyException">
        /// The resource policy is invalid or is missing a required statement. For general information
        /// about IAM policy and statement structure, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#access_policies-json">Overview
        /// of JSON Policies</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LockoutPreventedException">
        /// The current action was prevented because it would lock the caller out from performing
        /// subsequent actions. Verify that the specified parameters would not result in the caller
        /// being denied access to the resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/PutPolicy">REST API Reference for PutPolicy Operation</seealso>
        public virtual Task<PutPolicyResponse> PutPolicyAsync(PutPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<PutPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Restores a certificate authority (CA) that is in the <c>DELETED</c> state. You can
        /// restore a CA during the period that you defined in the <b>PermanentDeletionTimeInDays</b>
        /// parameter of the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeleteCertificateAuthority.html">DeleteCertificateAuthority</a>
        /// action. Currently, you can specify 7 to 30 days. If you did not specify a <b>PermanentDeletionTimeInDays</b>
        /// value, by default you can restore the CA at any time in a 30 day period. You can check
        /// the time remaining in the restoration period of a private CA in the <c>DELETED</c>
        /// state by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DescribeCertificateAuthority.html">DescribeCertificateAuthority</a>
        /// or <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>
        /// actions. The status of a restored CA is set to its pre-deletion status when the <b>RestoreCertificateAuthority</b>
        /// action returns. To change its status to <c>ACTIVE</c>, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UpdateCertificateAuthority.html">UpdateCertificateAuthority</a>
        /// action. If the private CA was in the <c>PENDING_CERTIFICATE</c> state at deletion,
        /// you must use the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ImportCertificateAuthorityCertificate.html">ImportCertificateAuthorityCertificate</a>
        /// action to import a certificate authority into the private CA before it can be activated.
        /// You cannot restore a CA after the restoration period has ended.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RestoreCertificateAuthority service method.</param>
        /// <returns>The response from the RestoreCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/RestoreCertificateAuthority">REST API Reference for RestoreCertificateAuthority Operation</seealso>
        public virtual RestoreCertificateAuthorityResponse RestoreCertificateAuthority(RestoreCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RestoreCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RestoreCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<RestoreCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual RestoreCertificateAuthorityResponse RestoreCertificateAuthority(RestoreCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RestoreCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RestoreCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<RestoreCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Restores a certificate authority (CA) that is in the <c>DELETED</c> state. You can
        /// restore a CA during the period that you defined in the <b>PermanentDeletionTimeInDays</b>
        /// parameter of the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DeleteCertificateAuthority.html">DeleteCertificateAuthority</a>
        /// action. Currently, you can specify 7 to 30 days. If you did not specify a <b>PermanentDeletionTimeInDays</b>
        /// value, by default you can restore the CA at any time in a 30 day period. You can check
        /// the time remaining in the restoration period of a private CA in the <c>DELETED</c>
        /// state by calling the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_DescribeCertificateAuthority.html">DescribeCertificateAuthority</a>
        /// or <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListCertificateAuthorities.html">ListCertificateAuthorities</a>
        /// actions. The status of a restored CA is set to its pre-deletion status when the <b>RestoreCertificateAuthority</b>
        /// action returns. To change its status to <c>ACTIVE</c>, call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UpdateCertificateAuthority.html">UpdateCertificateAuthority</a>
        /// action. If the private CA was in the <c>PENDING_CERTIFICATE</c> state at deletion,
        /// you must use the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ImportCertificateAuthorityCertificate.html">ImportCertificateAuthorityCertificate</a>
        /// action to import a certificate authority into the private CA before it can be activated.
        /// You cannot restore a CA after the restoration period has ended.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RestoreCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RestoreCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/RestoreCertificateAuthority">REST API Reference for RestoreCertificateAuthority Operation</seealso>
        public virtual Task<RestoreCertificateAuthorityResponse> RestoreCertificateAuthorityAsync(RestoreCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RestoreCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RestoreCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<RestoreCertificateAuthorityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Revokes a certificate that was issued inside Amazon Web Services Private CA. If you
        /// enable a certificate revocation list (CRL) when you create or update your private
        /// CA, information about the revoked certificates will be included in the CRL. Amazon
        /// Web Services Private CA writes the CRL to an S3 bucket that you specify. A CRL is
        /// typically updated approximately 30 minutes after a certificate is revoked. If for
        /// any reason the CRL update fails, Amazon Web Services Private CA attempts makes further
        /// attempts every 15 minutes. With Amazon CloudWatch, you can create alarms for the metrics
        /// <c>CRLGenerated</c> and <c>MisconfiguredCRLBucket</c>. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaCloudWatch.html">Supported
        /// CloudWatch Metrics</a>.
        /// 
        ///  <note> 
        /// <para>
        /// Both Amazon Web Services Private CA and the IAM principal must have permission to
        /// write to the S3 bucket that you specify. If the IAM principal making the call does
        /// not have permission to write to the bucket, then an exception is thrown. For more
        /// information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#s3-policies">Access
        /// policies for CRLs in Amazon S3</a>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Amazon Web Services Private CA also writes revocation information to the audit report.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthorityAuditReport.html">CreateCertificateAuthorityAuditReport</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// You cannot revoke a root CA self-signed certificate.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeCertificate service method.</param>
        /// <returns>The response from the RevokeCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestAlreadyProcessedException">
        /// Your request has already been completed.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/RevokeCertificate">REST API Reference for RevokeCertificate Operation</seealso>
        public virtual RevokeCertificateResponse RevokeCertificate(RevokeCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeCertificateResponseUnmarshaller.Instance;

            return Invoke<RevokeCertificateResponse>(request, options);
        }
#else
        internal virtual RevokeCertificateResponse RevokeCertificate(RevokeCertificateRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeCertificateResponseUnmarshaller.Instance;

            return Invoke<RevokeCertificateResponse>(request, options);
        }
#endif

        /// <summary>
        /// Revokes a certificate that was issued inside Amazon Web Services Private CA. If you
        /// enable a certificate revocation list (CRL) when you create or update your private
        /// CA, information about the revoked certificates will be included in the CRL. Amazon
        /// Web Services Private CA writes the CRL to an S3 bucket that you specify. A CRL is
        /// typically updated approximately 30 minutes after a certificate is revoked. If for
        /// any reason the CRL update fails, Amazon Web Services Private CA attempts makes further
        /// attempts every 15 minutes. With Amazon CloudWatch, you can create alarms for the metrics
        /// <c>CRLGenerated</c> and <c>MisconfiguredCRLBucket</c>. For more information, see <a
        /// href="https://docs.aws.amazon.com/privateca/latest/userguide/PcaCloudWatch.html">Supported
        /// CloudWatch Metrics</a>.
        /// 
        ///  <note> 
        /// <para>
        /// Both Amazon Web Services Private CA and the IAM principal must have permission to
        /// write to the S3 bucket that you specify. If the IAM principal making the call does
        /// not have permission to write to the bucket, then an exception is thrown. For more
        /// information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#s3-policies">Access
        /// policies for CRLs in Amazon S3</a>.
        /// </para>
        ///  </note> 
        /// <para>
        /// Amazon Web Services Private CA also writes revocation information to the audit report.
        /// For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_CreateCertificateAuthorityAuditReport.html">CreateCertificateAuthorityAuditReport</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// You cannot revoke a root CA self-signed certificate.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RevokeCertificate service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RevokeCertificate service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidRequestException">
        /// The request action cannot be performed or is prohibited.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.LimitExceededException">
        /// An Amazon Web Services Private CA quota has been exceeded. See the exception message
        /// returned to determine the quota that was exceeded.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestAlreadyProcessedException">
        /// Your request has already been completed.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestFailedException">
        /// The request has failed for an unspecified reason.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.RequestInProgressException">
        /// Your request is already in progress.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/RevokeCertificate">REST API Reference for RevokeCertificate Operation</seealso>
        public virtual Task<RevokeCertificateResponse> RevokeCertificateAsync(RevokeCertificateRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RevokeCertificateRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RevokeCertificateResponseUnmarshaller.Instance;

            return InvokeAsync<RevokeCertificateResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Adds one or more tags to your private CA. Tags are labels that you can use to identify
        /// and organize your Amazon Web Services resources. Each tag consists of a key and an
        /// optional value. You specify the private CA on input by its Amazon Resource Name (ARN).
        /// You specify the tag by using a key-value pair. You can apply a tag to just one private
        /// CA if you want to identify a specific characteristic of that CA, or you can apply
        /// the same tag to multiple private CAs if you want to filter for a common relationship
        /// among those CAs. To remove one or more tags, use the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UntagCertificateAuthority.html">UntagCertificateAuthority</a>
        /// action. Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListTags.html">ListTags</a>
        /// action to see what tags are associated with your CA. 
        /// 
        ///  <note> 
        /// <para>
        /// To attach tags to a private CA during the creation procedure, a CA administrator must
        /// first associate an inline IAM policy with the <c>CreateCertificateAuthority</c> action
        /// and explicitly allow tagging. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/auth-InlinePolicies.html#policy-tag-ca">Attaching
        /// tags to a CA at the time of creation</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagCertificateAuthority service method.</param>
        /// <returns>The response from the TagCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.TooManyTagsException">
        /// You can associate up to 50 tags with a private CA. Exception information is contained
        /// in the exception message field.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/TagCertificateAuthority">REST API Reference for TagCertificateAuthority Operation</seealso>
        public virtual TagCertificateAuthorityResponse TagCertificateAuthority(TagCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<TagCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual TagCertificateAuthorityResponse TagCertificateAuthority(TagCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<TagCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Adds one or more tags to your private CA. Tags are labels that you can use to identify
        /// and organize your Amazon Web Services resources. Each tag consists of a key and an
        /// optional value. You specify the private CA on input by its Amazon Resource Name (ARN).
        /// You specify the tag by using a key-value pair. You can apply a tag to just one private
        /// CA if you want to identify a specific characteristic of that CA, or you can apply
        /// the same tag to multiple private CAs if you want to filter for a common relationship
        /// among those CAs. To remove one or more tags, use the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_UntagCertificateAuthority.html">UntagCertificateAuthority</a>
        /// action. Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListTags.html">ListTags</a>
        /// action to see what tags are associated with your CA. 
        /// 
        ///  <note> 
        /// <para>
        /// To attach tags to a private CA during the creation procedure, a CA administrator must
        /// first associate an inline IAM policy with the <c>CreateCertificateAuthority</c> action
        /// and explicitly allow tagging. For more information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/auth-InlinePolicies.html#policy-tag-ca">Attaching
        /// tags to a CA at the time of creation</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.TooManyTagsException">
        /// You can associate up to 50 tags with a private CA. Exception information is contained
        /// in the exception message field.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/TagCertificateAuthority">REST API Reference for TagCertificateAuthority Operation</seealso>
        public virtual Task<TagCertificateAuthorityResponse> TagCertificateAuthorityAsync(TagCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<TagCertificateAuthorityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Remove one or more tags from your private CA. A tag consists of a key-value pair.
        /// If you do not specify the value portion of the tag when calling this action, the tag
        /// will be removed regardless of value. If you specify a value, the tag is removed only
        /// if it is associated with the specified value. To add tags to a private CA, use the
        /// <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_TagCertificateAuthority.html">TagCertificateAuthority</a>.
        /// Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListTags.html">ListTags</a>
        /// action to see what tags are associated with your CA.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagCertificateAuthority service method.</param>
        /// <returns>The response from the UntagCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/UntagCertificateAuthority">REST API Reference for UntagCertificateAuthority Operation</seealso>
        public virtual UntagCertificateAuthorityResponse UntagCertificateAuthority(UntagCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<UntagCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual UntagCertificateAuthorityResponse UntagCertificateAuthority(UntagCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<UntagCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Remove one or more tags from your private CA. A tag consists of a key-value pair.
        /// If you do not specify the value portion of the tag when calling this action, the tag
        /// will be removed regardless of value. If you specify a value, the tag is removed only
        /// if it is associated with the specified value. To add tags to a private CA, use the
        /// <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_TagCertificateAuthority.html">TagCertificateAuthority</a>.
        /// Call the <a href="https://docs.aws.amazon.com/privateca/latest/APIReference/API_ListTags.html">ListTags</a>
        /// action to see what tags are associated with your CA.
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidTagException">
        /// The tag associated with the CA is not valid. The invalid argument is contained in
        /// the message field.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/UntagCertificateAuthority">REST API Reference for UntagCertificateAuthority Operation</seealso>
        public virtual Task<UntagCertificateAuthorityResponse> UntagCertificateAuthorityAsync(UntagCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<UntagCertificateAuthorityResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the status or configuration of a private certificate authority (CA). Your
        /// private CA must be in the <c>ACTIVE</c> or <c>DISABLED</c> state before you can update
        /// it. You can disable a private CA that is in the <c>ACTIVE</c> state or make a CA that
        /// is in the <c>DISABLED</c> state active again.
        /// 
        ///  <note> 
        /// <para>
        /// Both Amazon Web Services Private CA and the IAM principal must have permission to
        /// write to the S3 bucket that you specify. If the IAM principal making the call does
        /// not have permission to write to the bucket, then an exception is thrown. For more
        /// information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#s3-policies">Access
        /// policies for CRLs in Amazon S3</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCertificateAuthority service method.</param>
        /// <returns>The response from the UpdateCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidPolicyException">
        /// The resource policy is invalid or is missing a required statement. For general information
        /// about IAM policy and statement structure, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#access_policies-json">Overview
        /// of JSON Policies</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/UpdateCertificateAuthority">REST API Reference for UpdateCertificateAuthority Operation</seealso>
        public virtual UpdateCertificateAuthorityResponse UpdateCertificateAuthority(UpdateCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<UpdateCertificateAuthorityResponse>(request, options);
        }
#else
        internal virtual UpdateCertificateAuthorityResponse UpdateCertificateAuthority(UpdateCertificateAuthorityRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCertificateAuthorityResponseUnmarshaller.Instance;

            return Invoke<UpdateCertificateAuthorityResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the status or configuration of a private certificate authority (CA). Your
        /// private CA must be in the <c>ACTIVE</c> or <c>DISABLED</c> state before you can update
        /// it. You can disable a private CA that is in the <c>ACTIVE</c> state or make a CA that
        /// is in the <c>DISABLED</c> state active again.
        /// 
        ///  <note> 
        /// <para>
        /// Both Amazon Web Services Private CA and the IAM principal must have permission to
        /// write to the S3 bucket that you specify. If the IAM principal making the call does
        /// not have permission to write to the bucket, then an exception is thrown. For more
        /// information, see <a href="https://docs.aws.amazon.com/privateca/latest/userguide/crl-planning.html#s3-policies">Access
        /// policies for CRLs in Amazon S3</a>.
        /// </para>
        ///  </note>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateCertificateAuthority service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateCertificateAuthority service method, as returned by ACMPCA.</returns>
        /// <exception cref="Amazon.ACMPCA.Model.ConcurrentModificationException">
        /// A previous update to your private CA is still ongoing.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArgsException">
        /// One or more of the specified arguments was not valid.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidArnException">
        /// The requested Amazon Resource Name (ARN) does not refer to an existing resource.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidPolicyException">
        /// The resource policy is invalid or is missing a required statement. For general information
        /// about IAM policy and statement structure, see <a href="https://docs.aws.amazon.com/IAM/latest/UserGuide/access_policies.html#access_policies-json">Overview
        /// of JSON Policies</a>.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.InvalidStateException">
        /// The state of the private CA does not allow this action to occur.
        /// </exception>
        /// <exception cref="Amazon.ACMPCA.Model.ResourceNotFoundException">
        /// A resource such as a private CA, S3 bucket, certificate, audit report, or policy cannot
        /// be found.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/acm-pca-2017-08-22/UpdateCertificateAuthority">REST API Reference for UpdateCertificateAuthority Operation</seealso>
        public virtual Task<UpdateCertificateAuthorityResponse> UpdateCertificateAuthorityAsync(UpdateCertificateAuthorityRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateCertificateAuthorityRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateCertificateAuthorityResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateCertificateAuthorityResponse>(request, options, cancellationToken);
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
