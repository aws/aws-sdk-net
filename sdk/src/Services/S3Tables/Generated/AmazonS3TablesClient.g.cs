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
using Amazon.S3Tables.Model;
using Amazon.S3Tables.Model.Internal.MarshallTransformations;
using Amazon.S3Tables.Internal;
using Amazon.Runtime;
using Amazon.Runtime.Internal;
using Amazon.Runtime.Internal.Auth;
using Amazon.Runtime.Internal.Transform;
using Amazon.Runtime.Endpoints;

#pragma warning disable CS1570

namespace Amazon.S3Tables
{
    /// <summary>
    /// <para>Implementation for accessing S3Tables</para>
    /// <para>
    /// Service client instances are thread-safe and can be shared across multiple threads.
    /// For a given service configuration, it is recommended to reuse a client instance
    /// for the lifetime of your application.
    /// </para>
    ///
    /// An Amazon S3 table represents a structured dataset consisting of tabular data in <a
    /// href="https://parquet.apache.org/docs/">Apache Parquet</a> format and related metadata.
    /// This data is stored inside an S3 table as a subresource. All tables in a table bucket
    /// are stored in the <a href="https://iceberg.apache.org/docs/latest/">Apache Iceberg</a>
    /// table format. Through integration with the <a href="https://docs.aws.amazon.com/glue/latest/dg/catalog-and-crawler.html">Amazon
    /// Web Services Glue Data Catalog</a> you can interact with your tables using Amazon
    /// Web Services analytics services, such as <a href="https://docs.aws.amazon.com/athena/">Amazon
    /// Athena</a> and <a href="https://docs.aws.amazon.com/redshift/">Amazon Redshift</a>.
    /// Amazon S3 manages maintenance of your tables through automatic file compaction and
    /// snapshot management. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets.html">Amazon
    /// S3 table buckets</a>.
    /// </summary>
    public partial class AmazonS3TablesClient : AmazonServiceClient, IAmazonS3Tables
    {
        private static IServiceMetadata serviceMetadata = new AmazonS3TablesMetadata();
        private IS3TablesPaginatorFactory _paginators;

        /// <summary>
        /// Paginators for the service
        /// </summary>
        public IS3TablesPaginatorFactory Paginators
        {
            get
            {
                if (this._paginators == null)
                {
                    this._paginators = new S3TablesPaginatorFactory(this);
                }
                return this._paginators;
            }
        }
        /// <summary>
        /// Constructs AmazonS3TablesClient with the credentials loaded from the application's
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
        public AmazonS3TablesClient() : base(new AmazonS3TablesConfig()) { }

        /// <summary>
        /// Constructs AmazonS3TablesClient with the credentials loaded from the application's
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
        public AmazonS3TablesClient(RegionEndpoint region) : base(new AmazonS3TablesConfig { RegionEndpoint = region }) { }

        /// <summary>
        /// Constructs AmazonS3TablesClient with the credentials loaded from the application's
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
        /// <param name="config">The AmazonS3TablesClient Configuration Object</param>
        public AmazonS3TablesClient(AmazonS3TablesConfig config) : base(config) { }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        public AmazonS3TablesClient(AWSCredentials credentials)
            : this(credentials, new AmazonS3TablesConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Credentials
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="region">The region to connect.</param>
        public AmazonS3TablesClient(AWSCredentials credentials, RegionEndpoint region)
            : this(credentials, new AmazonS3TablesConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Credentials and an
        /// AmazonS3TablesClient Configuration object.
        /// </summary>
        /// <param name="credentials">AWS Credentials</param>
        /// <param name="clientConfig">The AmazonS3TablesClient Configuration Object</param>
        public AmazonS3TablesClient(AWSCredentials credentials, AmazonS3TablesConfig clientConfig)
            : base(credentials, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        public AmazonS3TablesClient(string awsAccessKeyId, string awsSecretAccessKey)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonS3TablesConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="region">The region to connect.</param>
        public AmazonS3TablesClient(string awsAccessKeyId, string awsSecretAccessKey, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, new AmazonS3TablesConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonS3TablesClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="clientConfig">The AmazonS3TablesClient Configuration Object</param>
        public AmazonS3TablesClient(string awsAccessKeyId, string awsSecretAccessKey, AmazonS3TablesConfig clientConfig)
            : base(awsAccessKeyId, awsSecretAccessKey, clientConfig)
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        public AmazonS3TablesClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonS3TablesConfig())
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Access Key ID and AWS Secret Key
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="region">The region to connect.</param>
        public AmazonS3TablesClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, RegionEndpoint region)
            : this(awsAccessKeyId, awsSecretAccessKey, awsSessionToken, new AmazonS3TablesConfig { RegionEndpoint = region })
        {
        }

        /// <summary>
        /// Constructs AmazonS3TablesClient with AWS Access Key ID, AWS Secret Key and an
        /// AmazonS3TablesClient Configuration object. 
        /// </summary>
        /// <param name="awsAccessKeyId">AWS Access Key ID</param>
        /// <param name="awsSecretAccessKey">AWS Secret Access Key</param>
        /// <param name="awsSessionToken">AWS Session Token</param>
        /// <param name="clientConfig">The AmazonS3TablesClient Configuration Object</param>
        public AmazonS3TablesClient(string awsAccessKeyId, string awsSecretAccessKey, string awsSessionToken, AmazonS3TablesConfig clientConfig)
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
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonS3TablesEndpointResolver());
            pipeline.AddHandlerAfter<Amazon.Runtime.Internal.Marshaller>(new AmazonS3TablesAuthSchemeHandler());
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
        /// Completes the migration of a table. The table's most recent migration must be in the
        /// <c>succeeded</c>, <c>failed</c> or <c>cancelled</c> state. After you complete the
        /// migration, you can't sync the table again, and you can write to and maintain the table
        /// as you do any other table: compaction starts, and unreferenced file removal follows
        /// the table bucket's configuration. You can't undo this operation. Calling it again
        /// for the same table returns a <c>ConflictException</c>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:CompleteTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CompleteTableMigration service method.</param>
        /// <returns>The response from the CompleteTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CompleteTableMigration">REST API Reference for CompleteTableMigration Operation</seealso>
        public virtual CompleteTableMigrationResponse CompleteTableMigration(CompleteTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CompleteTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CompleteTableMigrationResponseUnmarshaller.Instance;

            return Invoke<CompleteTableMigrationResponse>(request, options);
        }
#else
        internal virtual CompleteTableMigrationResponse CompleteTableMigration(CompleteTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CompleteTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CompleteTableMigrationResponseUnmarshaller.Instance;

            return Invoke<CompleteTableMigrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Completes the migration of a table. The table's most recent migration must be in the
        /// <c>succeeded</c>, <c>failed</c> or <c>cancelled</c> state. After you complete the
        /// migration, you can't sync the table again, and you can write to and maintain the table
        /// as you do any other table: compaction starts, and unreferenced file removal follows
        /// the table bucket's configuration. You can't undo this operation. Calling it again
        /// for the same table returns a <c>ConflictException</c>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:CompleteTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CompleteTableMigration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CompleteTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CompleteTableMigration">REST API Reference for CompleteTableMigration Operation</seealso>
        public virtual Task<CompleteTableMigrationResponse> CompleteTableMigrationAsync(CompleteTableMigrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CompleteTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CompleteTableMigrationResponseUnmarshaller.Instance;

            return InvokeAsync<CompleteTableMigrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a namespace. A namespace is a logical grouping of tables within your table
        /// bucket, which you can use to organize tables. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace-create.html">Create
        /// a namespace</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:CreateNamespace</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateNamespace service method.</param>
        /// <returns>The response from the CreateNamespace service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CreateNamespace">REST API Reference for CreateNamespace Operation</seealso>
        public virtual CreateNamespaceResponse CreateNamespace(CreateNamespaceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateNamespaceResponseUnmarshaller.Instance;

            return Invoke<CreateNamespaceResponse>(request, options);
        }
#else
        internal virtual CreateNamespaceResponse CreateNamespace(CreateNamespaceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateNamespaceResponseUnmarshaller.Instance;

            return Invoke<CreateNamespaceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a namespace. A namespace is a logical grouping of tables within your table
        /// bucket, which you can use to organize tables. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace-create.html">Create
        /// a namespace</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:CreateNamespace</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateNamespace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateNamespace service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CreateNamespace">REST API Reference for CreateNamespace Operation</seealso>
        public virtual Task<CreateNamespaceResponse> CreateNamespaceAsync(CreateNamespaceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateNamespaceResponseUnmarshaller.Instance;

            return InvokeAsync<CreateNamespaceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new table associated with the given namespace in a table bucket. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-create.html">Creating
        /// an Amazon S3 table</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:CreateTable</c> permission to use this operation. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the optional <c>metadata</c> request parameter you
        /// must have the <c>s3tables:PutTableData</c> permission. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the optional <c>encryptionConfiguration</c> request
        /// parameter you must have the <c>s3tables:PutTableEncryption</c> permission. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the <c>storageClassConfiguration</c> request parameter,
        /// you must have the <c>s3tables:PutTableStorageClass</c> permission.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To create a table with tags, you must have the <c>s3tables:TagResource</c> permission
        /// in addition to <c>s3tables:CreateTable</c> permission.
        /// </para>
        ///  </li> </ul> <note> 
        /// <para>
        /// Additionally, If you choose SSE-KMS encryption you must grant the S3 Tables maintenance
        /// principal access to your KMS key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a>. 
        /// </para>
        ///  </note> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTable service method.</param>
        /// <returns>The response from the CreateTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CreateTable">REST API Reference for CreateTable Operation</seealso>
        public virtual CreateTableResponse CreateTable(CreateTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTableResponseUnmarshaller.Instance;

            return Invoke<CreateTableResponse>(request, options);
        }
#else
        internal virtual CreateTableResponse CreateTable(CreateTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTableResponseUnmarshaller.Instance;

            return Invoke<CreateTableResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new table associated with the given namespace in a table bucket. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-create.html">Creating
        /// an Amazon S3 table</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:CreateTable</c> permission to use this operation. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the optional <c>metadata</c> request parameter you
        /// must have the <c>s3tables:PutTableData</c> permission. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the optional <c>encryptionConfiguration</c> request
        /// parameter you must have the <c>s3tables:PutTableEncryption</c> permission. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the <c>storageClassConfiguration</c> request parameter,
        /// you must have the <c>s3tables:PutTableStorageClass</c> permission.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To create a table with tags, you must have the <c>s3tables:TagResource</c> permission
        /// in addition to <c>s3tables:CreateTable</c> permission.
        /// </para>
        ///  </li> </ul> <note> 
        /// <para>
        /// Additionally, If you choose SSE-KMS encryption you must grant the S3 Tables maintenance
        /// principal access to your KMS key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a>. 
        /// </para>
        ///  </note> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTable service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CreateTable">REST API Reference for CreateTable Operation</seealso>
        public virtual Task<CreateTableResponse> CreateTableAsync(CreateTableRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTableResponseUnmarshaller.Instance;

            return InvokeAsync<CreateTableResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets-create.html">Creating
        /// a table bucket</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:CreateTableBucket</c> permission to use this operation.
        /// 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the optional <c>encryptionConfiguration</c> parameter
        /// you must have the <c>s3tables:PutTableBucketEncryption</c> permission.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the <c>storageClassConfiguration</c> request parameter,
        /// you must have the <c>s3tables:PutTableBucketStorageClass</c> permission.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To create a table bucket with tags, you must have the <c>s3tables:TagResource</c>
        /// permission in addition to <c>s3tables:CreateTableBucket</c> permission.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTableBucket service method.</param>
        /// <returns>The response from the CreateTableBucket service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CreateTableBucket">REST API Reference for CreateTableBucket Operation</seealso>
        public virtual CreateTableBucketResponse CreateTableBucket(CreateTableBucketRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTableBucketResponseUnmarshaller.Instance;

            return Invoke<CreateTableBucketResponse>(request, options);
        }
#else
        internal virtual CreateTableBucketResponse CreateTableBucket(CreateTableBucketRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTableBucketResponseUnmarshaller.Instance;

            return Invoke<CreateTableBucketResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets-create.html">Creating
        /// a table bucket</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:CreateTableBucket</c> permission to use this operation.
        /// 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the optional <c>encryptionConfiguration</c> parameter
        /// you must have the <c>s3tables:PutTableBucketEncryption</c> permission.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If you use this operation with the <c>storageClassConfiguration</c> request parameter,
        /// you must have the <c>s3tables:PutTableBucketStorageClass</c> permission.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To create a table bucket with tags, you must have the <c>s3tables:TagResource</c>
        /// permission in addition to <c>s3tables:CreateTableBucket</c> permission.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the CreateTableBucket service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the CreateTableBucket service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/CreateTableBucket">REST API Reference for CreateTableBucket Operation</seealso>
        public virtual Task<CreateTableBucketResponse> CreateTableBucketAsync(CreateTableBucketRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = CreateTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = CreateTableBucketResponseUnmarshaller.Instance;

            return InvokeAsync<CreateTableBucketResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a namespace. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace-delete.html">Delete
        /// a namespace</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteNamespace</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteNamespace service method.</param>
        /// <returns>The response from the DeleteNamespace service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteNamespace">REST API Reference for DeleteNamespace Operation</seealso>
        public virtual DeleteNamespaceResponse DeleteNamespace(DeleteNamespaceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNamespaceResponseUnmarshaller.Instance;

            return Invoke<DeleteNamespaceResponse>(request, options);
        }
#else
        internal virtual DeleteNamespaceResponse DeleteNamespace(DeleteNamespaceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNamespaceResponseUnmarshaller.Instance;

            return Invoke<DeleteNamespaceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a namespace. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace-delete.html">Delete
        /// a namespace</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteNamespace</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteNamespace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteNamespace service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteNamespace">REST API Reference for DeleteNamespace Operation</seealso>
        public virtual Task<DeleteNamespaceResponse> DeleteNamespaceAsync(DeleteNamespaceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteNamespaceResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteNamespaceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes an Amazon S3 Storage Lens for Tables configuration. Send the request to the
        /// configuration's home Region. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteStorageLensConfiguration</c> permission to use
        /// this operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteStorageLensConfiguration service method.</param>
        /// <returns>The response from the DeleteStorageLensConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteStorageLensConfiguration">REST API Reference for DeleteStorageLensConfiguration Operation</seealso>
        public virtual DeleteStorageLensConfigurationResponse DeleteStorageLensConfiguration(DeleteStorageLensConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteStorageLensConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteStorageLensConfigurationResponse>(request, options);
        }
#else
        internal virtual DeleteStorageLensConfigurationResponse DeleteStorageLensConfiguration(DeleteStorageLensConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteStorageLensConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteStorageLensConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes an Amazon S3 Storage Lens for Tables configuration. Send the request to the
        /// configuration's home Region. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteStorageLensConfiguration</c> permission to use
        /// this operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteStorageLensConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteStorageLensConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteStorageLensConfiguration">REST API Reference for DeleteStorageLensConfiguration Operation</seealso>
        public virtual Task<DeleteStorageLensConfigurationResponse> DeleteStorageLensConfigurationAsync(DeleteStorageLensConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteStorageLensConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteStorageLensConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-delete.html">Deleting
        /// an Amazon S3 table</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTable</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTable service method.</param>
        /// <returns>The response from the DeleteTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTable">REST API Reference for DeleteTable Operation</seealso>
        public virtual DeleteTableResponse DeleteTable(DeleteTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableResponseUnmarshaller.Instance;

            return Invoke<DeleteTableResponse>(request, options);
        }
#else
        internal virtual DeleteTableResponse DeleteTable(DeleteTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableResponseUnmarshaller.Instance;

            return Invoke<DeleteTableResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-delete.html">Deleting
        /// an Amazon S3 table</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTable</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTable service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTable">REST API Reference for DeleteTable Operation</seealso>
        public virtual Task<DeleteTableResponse> DeleteTableAsync(DeleteTableRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets-delete.html">Deleting
        /// a table bucket</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucket</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucket service method.</param>
        /// <returns>The response from the DeleteTableBucket service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucket">REST API Reference for DeleteTableBucket Operation</seealso>
        public virtual DeleteTableBucketResponse DeleteTableBucket(DeleteTableBucketRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketResponse>(request, options);
        }
#else
        internal virtual DeleteTableBucketResponse DeleteTableBucket(DeleteTableBucketRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets-delete.html">Deleting
        /// a table bucket</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucket</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucket service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTableBucket service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucket">REST API Reference for DeleteTableBucket Operation</seealso>
        public virtual Task<DeleteTableBucketResponse> DeleteTableBucketAsync(DeleteTableBucketRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableBucketResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the encryption configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketEncryption</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketEncryption service method.</param>
        /// <returns>The response from the DeleteTableBucketEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketEncryption">REST API Reference for DeleteTableBucketEncryption Operation</seealso>
        public virtual DeleteTableBucketEncryptionResponse DeleteTableBucketEncryption(DeleteTableBucketEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketEncryptionResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketEncryptionResponse>(request, options);
        }
#else
        internal virtual DeleteTableBucketEncryptionResponse DeleteTableBucketEncryption(DeleteTableBucketEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketEncryptionResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketEncryptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the encryption configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketEncryption</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketEncryption service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTableBucketEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketEncryption">REST API Reference for DeleteTableBucketEncryption Operation</seealso>
        public virtual Task<DeleteTableBucketEncryptionResponse> DeleteTableBucketEncryptionAsync(DeleteTableBucketEncryptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketEncryptionResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableBucketEncryptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the metrics configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketMetricsConfiguration</c> permission
        /// to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketMetricsConfiguration service method.</param>
        /// <returns>The response from the DeleteTableBucketMetricsConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketMetricsConfiguration">REST API Reference for DeleteTableBucketMetricsConfiguration Operation</seealso>
        public virtual DeleteTableBucketMetricsConfigurationResponse DeleteTableBucketMetricsConfiguration(DeleteTableBucketMetricsConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketMetricsConfigurationResponse>(request, options);
        }
#else
        internal virtual DeleteTableBucketMetricsConfigurationResponse DeleteTableBucketMetricsConfiguration(DeleteTableBucketMetricsConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketMetricsConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the metrics configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketMetricsConfiguration</c> permission
        /// to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketMetricsConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTableBucketMetricsConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketMetricsConfiguration">REST API Reference for DeleteTableBucketMetricsConfiguration Operation</seealso>
        public virtual Task<DeleteTableBucketMetricsConfigurationResponse> DeleteTableBucketMetricsConfigurationAsync(DeleteTableBucketMetricsConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableBucketMetricsConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a table bucket policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-bucket-policy.html#table-bucket-policy-delete">Deleting
        /// a table bucket policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketPolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketPolicy service method.</param>
        /// <returns>The response from the DeleteTableBucketPolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketPolicy">REST API Reference for DeleteTableBucketPolicy Operation</seealso>
        public virtual DeleteTableBucketPolicyResponse DeleteTableBucketPolicy(DeleteTableBucketPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketPolicyResponse>(request, options);
        }
#else
        internal virtual DeleteTableBucketPolicyResponse DeleteTableBucketPolicy(DeleteTableBucketPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketPolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a table bucket policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-bucket-policy.html#table-bucket-policy-delete">Deleting
        /// a table bucket policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketPolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTableBucketPolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketPolicy">REST API Reference for DeleteTableBucketPolicy Operation</seealso>
        public virtual Task<DeleteTableBucketPolicyResponse> DeleteTableBucketPolicyAsync(DeleteTableBucketPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableBucketPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the replication configuration for a table bucket. After deletion, new table
        /// updates will no longer be replicated to destination buckets, though existing replicated
        /// tables will remain in destination buckets.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketReplication</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketReplication service method.</param>
        /// <returns>The response from the DeleteTableBucketReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketReplication">REST API Reference for DeleteTableBucketReplication Operation</seealso>
        public virtual DeleteTableBucketReplicationResponse DeleteTableBucketReplication(DeleteTableBucketReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketReplicationResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketReplicationResponse>(request, options);
        }
#else
        internal virtual DeleteTableBucketReplicationResponse DeleteTableBucketReplication(DeleteTableBucketReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketReplicationResponseUnmarshaller.Instance;

            return Invoke<DeleteTableBucketReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the replication configuration for a table bucket. After deletion, new table
        /// updates will no longer be replicated to destination buckets, though existing replicated
        /// tables will remain in destination buckets.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableBucketReplication</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableBucketReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTableBucketReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableBucketReplication">REST API Reference for DeleteTableBucketReplication Operation</seealso>
        public virtual Task<DeleteTableBucketReplicationResponse> DeleteTableBucketReplicationAsync(DeleteTableBucketReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableBucketReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableBucketReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes a table policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-table-policy.html#table-policy-delete">Deleting
        /// a table policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTablePolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTablePolicy service method.</param>
        /// <returns>The response from the DeleteTablePolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTablePolicy">REST API Reference for DeleteTablePolicy Operation</seealso>
        public virtual DeleteTablePolicyResponse DeleteTablePolicy(DeleteTablePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTablePolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteTablePolicyResponse>(request, options);
        }
#else
        internal virtual DeleteTablePolicyResponse DeleteTablePolicy(DeleteTablePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTablePolicyResponseUnmarshaller.Instance;

            return Invoke<DeleteTablePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes a table policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-table-policy.html#table-policy-delete">Deleting
        /// a table policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTablePolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTablePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTablePolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTablePolicy">REST API Reference for DeleteTablePolicy Operation</seealso>
        public virtual Task<DeleteTablePolicyResponse> DeleteTablePolicyAsync(DeleteTablePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTablePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTablePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Deletes the replication configuration for a specific table. After deletion, new updates
        /// to this table will no longer be replicated to destination tables, though existing
        /// replicated copies will remain in destination buckets.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableReplication</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableReplication service method.</param>
        /// <returns>The response from the DeleteTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableReplication">REST API Reference for DeleteTableReplication Operation</seealso>
        public virtual DeleteTableReplicationResponse DeleteTableReplication(DeleteTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableReplicationResponseUnmarshaller.Instance;

            return Invoke<DeleteTableReplicationResponse>(request, options);
        }
#else
        internal virtual DeleteTableReplicationResponse DeleteTableReplication(DeleteTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableReplicationResponseUnmarshaller.Instance;

            return Invoke<DeleteTableReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Deletes the replication configuration for a specific table. After deletion, new updates
        /// to this table will no longer be replicated to destination tables, though existing
        /// replicated copies will remain in destination buckets.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DeleteTableReplication</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DeleteTableReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DeleteTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DeleteTableReplication">REST API Reference for DeleteTableReplication Operation</seealso>
        public virtual Task<DeleteTableReplicationResponse> DeleteTableReplicationAsync(DeleteTableReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DeleteTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DeleteTableReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<DeleteTableReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Disassociates a replica table from replication, making it a standalone writable table.
        /// Any in-progress replication to the table stops, and in-flight commits fail without
        /// being committed to the table. Disassociating a table from replication is permanent
        /// and can't be reversed.
        /// 
        ///  
        /// <para>
        /// You can only disassociate a replica table. If you call this operation on a table that
        /// isn't a replica table, including a table that you have already disassociated, the
        /// request fails.
        /// </para>
        ///  
        /// <para>
        /// After you disassociate a table from replication, you can write to the table as you
        /// do any other table. <c>GetTable</c> no longer returns <c>managedByService</c> and
        /// <c>managedTableInformation</c> for the table, and <c>ListTables</c> no longer returns
        /// <c>managedByService</c> for it. On the source table, <c>GetTableReplicationStatus</c>
        /// reports a failure for this destination the next time replication to it is attempted.
        /// </para>
        ///  
        /// <para>
        /// Disassociating a table from replication doesn't change its maintenance configuration.
        /// Review the maintenance settings of the table, such as compaction, after you disassociate
        /// it.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DisassociateTableReplication</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateTableReplication service method.</param>
        /// <returns>The response from the DisassociateTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DisassociateTableReplication">REST API Reference for DisassociateTableReplication Operation</seealso>
        public virtual DisassociateTableReplicationResponse DisassociateTableReplication(DisassociateTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateTableReplicationResponseUnmarshaller.Instance;

            return Invoke<DisassociateTableReplicationResponse>(request, options);
        }
#else
        internal virtual DisassociateTableReplicationResponse DisassociateTableReplication(DisassociateTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateTableReplicationResponseUnmarshaller.Instance;

            return Invoke<DisassociateTableReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Disassociates a replica table from replication, making it a standalone writable table.
        /// Any in-progress replication to the table stops, and in-flight commits fail without
        /// being committed to the table. Disassociating a table from replication is permanent
        /// and can't be reversed.
        /// 
        ///  
        /// <para>
        /// You can only disassociate a replica table. If you call this operation on a table that
        /// isn't a replica table, including a table that you have already disassociated, the
        /// request fails.
        /// </para>
        ///  
        /// <para>
        /// After you disassociate a table from replication, you can write to the table as you
        /// do any other table. <c>GetTable</c> no longer returns <c>managedByService</c> and
        /// <c>managedTableInformation</c> for the table, and <c>ListTables</c> no longer returns
        /// <c>managedByService</c> for it. On the source table, <c>GetTableReplicationStatus</c>
        /// reports a failure for this destination the next time replication to it is attempted.
        /// </para>
        ///  
        /// <para>
        /// Disassociating a table from replication doesn't change its maintenance configuration.
        /// Review the maintenance settings of the table, such as compaction, after you disassociate
        /// it.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:DisassociateTableReplication</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the DisassociateTableReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the DisassociateTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/DisassociateTableReplication">REST API Reference for DisassociateTableReplication Operation</seealso>
        public virtual Task<DisassociateTableReplicationResponse> DisassociateTableReplicationAsync(DisassociateTableReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = DisassociateTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = DisassociateTableReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<DisassociateTableReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the current state of a table's channel in Amazon S3 Tables.
        /// 
        ///  
        /// <para>
        /// The operation returns the following information about the channel:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The state of the channel
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The approximate number of rows that the channel has buffered and not yet committed
        /// to the table
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An error code and a message that describe the error, if an error blocks commits
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The default channel is created the first time that <c>PutRows</c> writes to the table.
        /// Until then, <c>GetChannel</c> fails with a <c>NotFoundException</c> error.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// To use this operation, you must have the <c>s3tables:GetChannel</c> permission on
        /// the table.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChannel service method.</param>
        /// <returns>The response from the GetChannel service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetChannel">REST API Reference for GetChannel Operation</seealso>
        public virtual GetChannelResponse GetChannel(GetChannelRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChannelRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChannelResponseUnmarshaller.Instance;

            return Invoke<GetChannelResponse>(request, options);
        }
#else
        internal virtual GetChannelResponse GetChannel(GetChannelRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChannelRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChannelResponseUnmarshaller.Instance;

            return Invoke<GetChannelResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the current state of a table's channel in Amazon S3 Tables.
        /// 
        ///  
        /// <para>
        /// The operation returns the following information about the channel:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The state of the channel
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The approximate number of rows that the channel has buffered and not yet committed
        /// to the table
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// An error code and a message that describe the error, if an error blocks commits
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The default channel is created the first time that <c>PutRows</c> writes to the table.
        /// Until then, <c>GetChannel</c> fails with a <c>NotFoundException</c> error.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// To use this operation, you must have the <c>s3tables:GetChannel</c> permission on
        /// the table.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetChannel service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetChannel service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetChannel">REST API Reference for GetChannel Operation</seealso>
        public virtual Task<GetChannelResponse> GetChannelAsync(GetChannelRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetChannelRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetChannelResponseUnmarshaller.Instance;

            return InvokeAsync<GetChannelResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details about a namespace. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace.html">Table
        /// namespaces</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetNamespace</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetNamespace service method.</param>
        /// <returns>The response from the GetNamespace service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetNamespace">REST API Reference for GetNamespace Operation</seealso>
        public virtual GetNamespaceResponse GetNamespace(GetNamespaceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNamespaceResponseUnmarshaller.Instance;

            return Invoke<GetNamespaceResponse>(request, options);
        }
#else
        internal virtual GetNamespaceResponse GetNamespace(GetNamespaceRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNamespaceResponseUnmarshaller.Instance;

            return Invoke<GetNamespaceResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details about a namespace. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace.html">Table
        /// namespaces</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetNamespace</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetNamespace service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetNamespace service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetNamespace">REST API Reference for GetNamespace Operation</seealso>
        public virtual Task<GetNamespaceResponse> GetNamespaceAsync(GetNamespaceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetNamespaceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetNamespaceResponseUnmarshaller.Instance;

            return InvokeAsync<GetNamespaceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets an Amazon S3 Storage Lens for Tables configuration. Send the request to the configuration's
        /// home Region. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
        /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
        /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
        /// User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetStorageLensConfiguration</c> permission to use this
        /// operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetStorageLensConfiguration service method.</param>
        /// <returns>The response from the GetStorageLensConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetStorageLensConfiguration">REST API Reference for GetStorageLensConfiguration Operation</seealso>
        public virtual GetStorageLensConfigurationResponse GetStorageLensConfiguration(GetStorageLensConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetStorageLensConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetStorageLensConfigurationResponse>(request, options);
        }
#else
        internal virtual GetStorageLensConfigurationResponse GetStorageLensConfiguration(GetStorageLensConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetStorageLensConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetStorageLensConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets an Amazon S3 Storage Lens for Tables configuration. Send the request to the configuration's
        /// home Region. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
        /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
        /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
        /// User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetStorageLensConfiguration</c> permission to use this
        /// operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetStorageLensConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetStorageLensConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetStorageLensConfiguration">REST API Reference for GetStorageLensConfiguration Operation</seealso>
        public virtual Task<GetStorageLensConfigurationResponse> GetStorageLensConfigurationAsync(GetStorageLensConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetStorageLensConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetStorageLensConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details about a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-tables.html">S3
        /// Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTable</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTable service method.</param>
        /// <returns>The response from the GetTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTable">REST API Reference for GetTable Operation</seealso>
        public virtual GetTableResponse GetTable(GetTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableResponseUnmarshaller.Instance;

            return Invoke<GetTableResponse>(request, options);
        }
#else
        internal virtual GetTableResponse GetTable(GetTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableResponseUnmarshaller.Instance;

            return Invoke<GetTableResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details about a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-tables.html">S3
        /// Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTable</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTable service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTable">REST API Reference for GetTable Operation</seealso>
        public virtual Task<GetTableResponse> GetTableAsync(GetTableRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details on a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets-details.html">Viewing
        /// details about an Amazon S3 table bucket</a> in the <i>Amazon Simple Storage Service
        /// User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucket</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucket service method.</param>
        /// <returns>The response from the GetTableBucket service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucket">REST API Reference for GetTableBucket Operation</seealso>
        public virtual GetTableBucketResponse GetTableBucket(GetTableBucketRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketResponse>(request, options);
        }
#else
        internal virtual GetTableBucketResponse GetTableBucket(GetTableBucketRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details on a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets-details.html">Viewing
        /// details about an Amazon S3 table bucket</a> in the <i>Amazon Simple Storage Service
        /// User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucket</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucket service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucket service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucket">REST API Reference for GetTableBucket Operation</seealso>
        public virtual Task<GetTableBucketResponse> GetTableBucketAsync(GetTableBucketRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the encryption configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketEncryption</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketEncryption service method.</param>
        /// <returns>The response from the GetTableBucketEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketEncryption">REST API Reference for GetTableBucketEncryption Operation</seealso>
        public virtual GetTableBucketEncryptionResponse GetTableBucketEncryption(GetTableBucketEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketEncryptionResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketEncryptionResponse>(request, options);
        }
#else
        internal virtual GetTableBucketEncryptionResponse GetTableBucketEncryption(GetTableBucketEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketEncryptionResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketEncryptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the encryption configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketEncryption</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketEncryption service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketEncryption">REST API Reference for GetTableBucketEncryption Operation</seealso>
        public virtual Task<GetTableBucketEncryptionResponse> GetTableBucketEncryptionAsync(GetTableBucketEncryptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketEncryptionResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketEncryptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the server access logging configuration for a table bucket. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-server-logs.html">Server
        /// access logging for table buckets</a> in the <i>Amazon Simple Storage Service User
        /// Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketLogging</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketLogging service method.</param>
        /// <returns>The response from the GetTableBucketLogging service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketLogging">REST API Reference for GetTableBucketLogging Operation</seealso>
        public virtual GetTableBucketLoggingResponse GetTableBucketLogging(GetTableBucketLoggingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketLoggingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketLoggingResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketLoggingResponse>(request, options);
        }
#else
        internal virtual GetTableBucketLoggingResponse GetTableBucketLogging(GetTableBucketLoggingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketLoggingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketLoggingResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketLoggingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the server access logging configuration for a table bucket. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-server-logs.html">Server
        /// access logging for table buckets</a> in the <i>Amazon Simple Storage Service User
        /// Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketLogging</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketLogging service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketLogging service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketLogging">REST API Reference for GetTableBucketLogging Operation</seealso>
        public virtual Task<GetTableBucketLoggingResponse> GetTableBucketLoggingAsync(GetTableBucketLoggingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketLoggingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketLoggingResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketLoggingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details about a maintenance configuration for a given table bucket. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-table-buckets-maintenance.html">Amazon
        /// S3 table bucket maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketMaintenanceConfiguration</c> permission
        /// to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketMaintenanceConfiguration service method.</param>
        /// <returns>The response from the GetTableBucketMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketMaintenanceConfiguration">REST API Reference for GetTableBucketMaintenanceConfiguration Operation</seealso>
        public virtual GetTableBucketMaintenanceConfigurationResponse GetTableBucketMaintenanceConfiguration(GetTableBucketMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketMaintenanceConfigurationResponse>(request, options);
        }
#else
        internal virtual GetTableBucketMaintenanceConfigurationResponse GetTableBucketMaintenanceConfiguration(GetTableBucketMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketMaintenanceConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details about a maintenance configuration for a given table bucket. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-table-buckets-maintenance.html">Amazon
        /// S3 table bucket maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketMaintenanceConfiguration</c> permission
        /// to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketMaintenanceConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketMaintenanceConfiguration">REST API Reference for GetTableBucketMaintenanceConfiguration Operation</seealso>
        public virtual Task<GetTableBucketMaintenanceConfigurationResponse> GetTableBucketMaintenanceConfigurationAsync(GetTableBucketMaintenanceConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketMaintenanceConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketMaintenanceConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the metrics configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketMetricsConfiguration</c> permission to
        /// use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketMetricsConfiguration service method.</param>
        /// <returns>The response from the GetTableBucketMetricsConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketMetricsConfiguration">REST API Reference for GetTableBucketMetricsConfiguration Operation</seealso>
        public virtual GetTableBucketMetricsConfigurationResponse GetTableBucketMetricsConfiguration(GetTableBucketMetricsConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketMetricsConfigurationResponse>(request, options);
        }
#else
        internal virtual GetTableBucketMetricsConfigurationResponse GetTableBucketMetricsConfiguration(GetTableBucketMetricsConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketMetricsConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the metrics configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketMetricsConfiguration</c> permission to
        /// use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketMetricsConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketMetricsConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketMetricsConfiguration">REST API Reference for GetTableBucketMetricsConfiguration Operation</seealso>
        public virtual Task<GetTableBucketMetricsConfigurationResponse> GetTableBucketMetricsConfigurationAsync(GetTableBucketMetricsConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketMetricsConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details about a table bucket policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-bucket-policy.html#table-bucket-policy-get">Viewing
        /// a table bucket policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketPolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketPolicy service method.</param>
        /// <returns>The response from the GetTableBucketPolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketPolicy">REST API Reference for GetTableBucketPolicy Operation</seealso>
        public virtual GetTableBucketPolicyResponse GetTableBucketPolicy(GetTableBucketPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketPolicyResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketPolicyResponse>(request, options);
        }
#else
        internal virtual GetTableBucketPolicyResponse GetTableBucketPolicy(GetTableBucketPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketPolicyResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details about a table bucket policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-bucket-policy.html#table-bucket-policy-get">Viewing
        /// a table bucket policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketPolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketPolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketPolicy">REST API Reference for GetTableBucketPolicy Operation</seealso>
        public virtual Task<GetTableBucketPolicyResponse> GetTableBucketPolicyAsync(GetTableBucketPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the replication configuration for a table bucket.This operation returns
        /// the IAM role, <c>versionToken</c>, and replication rules that define how tables in
        /// this bucket are replicated to other buckets.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketReplication</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketReplication service method.</param>
        /// <returns>The response from the GetTableBucketReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketReplication">REST API Reference for GetTableBucketReplication Operation</seealso>
        public virtual GetTableBucketReplicationResponse GetTableBucketReplication(GetTableBucketReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketReplicationResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketReplicationResponse>(request, options);
        }
#else
        internal virtual GetTableBucketReplicationResponse GetTableBucketReplication(GetTableBucketReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketReplicationResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the replication configuration for a table bucket.This operation returns
        /// the IAM role, <c>versionToken</c>, and replication rules that define how tables in
        /// this bucket are replicated to other buckets.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketReplication</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketReplication">REST API Reference for GetTableBucketReplication Operation</seealso>
        public virtual Task<GetTableBucketReplicationResponse> GetTableBucketReplicationAsync(GetTableBucketReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the storage class configuration for a specific table. This allows you to
        /// view the storage class settings that apply to an individual table, which may differ
        /// from the table bucket's default configuration.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketStorageClass</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketStorageClass service method.</param>
        /// <returns>The response from the GetTableBucketStorageClass service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketStorageClass">REST API Reference for GetTableBucketStorageClass Operation</seealso>
        public virtual GetTableBucketStorageClassResponse GetTableBucketStorageClass(GetTableBucketStorageClassRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketStorageClassResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketStorageClassResponse>(request, options);
        }
#else
        internal virtual GetTableBucketStorageClassResponse GetTableBucketStorageClass(GetTableBucketStorageClassRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketStorageClassResponseUnmarshaller.Instance;

            return Invoke<GetTableBucketStorageClassResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the storage class configuration for a specific table. This allows you to
        /// view the storage class settings that apply to an individual table, which may differ
        /// from the table bucket's default configuration.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableBucketStorageClass</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableBucketStorageClass service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableBucketStorageClass service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableBucketStorageClass">REST API Reference for GetTableBucketStorageClass Operation</seealso>
        public virtual Task<GetTableBucketStorageClassResponse> GetTableBucketStorageClassAsync(GetTableBucketStorageClassRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableBucketStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableBucketStorageClassResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableBucketStorageClassResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the encryption configuration for a table.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableEncryption</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableEncryption service method.</param>
        /// <returns>The response from the GetTableEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableEncryption">REST API Reference for GetTableEncryption Operation</seealso>
        public virtual GetTableEncryptionResponse GetTableEncryption(GetTableEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableEncryptionResponseUnmarshaller.Instance;

            return Invoke<GetTableEncryptionResponse>(request, options);
        }
#else
        internal virtual GetTableEncryptionResponse GetTableEncryption(GetTableEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableEncryptionResponseUnmarshaller.Instance;

            return Invoke<GetTableEncryptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the encryption configuration for a table.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableEncryption</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableEncryption service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableEncryption">REST API Reference for GetTableEncryption Operation</seealso>
        public virtual Task<GetTableEncryptionResponse> GetTableEncryptionAsync(GetTableEncryptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableEncryptionResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableEncryptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details about the maintenance configuration of a table. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-maintenance.html">S3
        /// Tables maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMaintenanceConfiguration</c> permission to use
        /// this operation. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must have the <c>s3tables:GetTableData</c> permission to use set the compaction
        /// strategy to <c>sort</c> or <c>zorder</c>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMaintenanceConfiguration service method.</param>
        /// <returns>The response from the GetTableMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMaintenanceConfiguration">REST API Reference for GetTableMaintenanceConfiguration Operation</seealso>
        public virtual GetTableMaintenanceConfigurationResponse GetTableMaintenanceConfiguration(GetTableMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableMaintenanceConfigurationResponse>(request, options);
        }
#else
        internal virtual GetTableMaintenanceConfigurationResponse GetTableMaintenanceConfiguration(GetTableMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableMaintenanceConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details about the maintenance configuration of a table. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-maintenance.html">S3
        /// Tables maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMaintenanceConfiguration</c> permission to use
        /// this operation. 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must have the <c>s3tables:GetTableData</c> permission to use set the compaction
        /// strategy to <c>sort</c> or <c>zorder</c>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMaintenanceConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMaintenanceConfiguration">REST API Reference for GetTableMaintenanceConfiguration Operation</seealso>
        public virtual Task<GetTableMaintenanceConfigurationResponse> GetTableMaintenanceConfigurationAsync(GetTableMaintenanceConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMaintenanceConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableMaintenanceConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the status of a maintenance job for a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-maintenance.html">S3
        /// Tables maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMaintenanceJobStatus</c> permission to use this
        /// operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMaintenanceJobStatus service method.</param>
        /// <returns>The response from the GetTableMaintenanceJobStatus service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMaintenanceJobStatus">REST API Reference for GetTableMaintenanceJobStatus Operation</seealso>
        public virtual GetTableMaintenanceJobStatusResponse GetTableMaintenanceJobStatus(GetTableMaintenanceJobStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMaintenanceJobStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMaintenanceJobStatusResponseUnmarshaller.Instance;

            return Invoke<GetTableMaintenanceJobStatusResponse>(request, options);
        }
#else
        internal virtual GetTableMaintenanceJobStatusResponse GetTableMaintenanceJobStatus(GetTableMaintenanceJobStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMaintenanceJobStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMaintenanceJobStatusResponseUnmarshaller.Instance;

            return Invoke<GetTableMaintenanceJobStatusResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the status of a maintenance job for a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-maintenance.html">S3
        /// Tables maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMaintenanceJobStatus</c> permission to use this
        /// operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMaintenanceJobStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableMaintenanceJobStatus service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMaintenanceJobStatus">REST API Reference for GetTableMaintenanceJobStatus Operation</seealso>
        public virtual Task<GetTableMaintenanceJobStatusResponse> GetTableMaintenanceJobStatusAsync(GetTableMaintenanceJobStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMaintenanceJobStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMaintenanceJobStatusResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableMaintenanceJobStatusResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the location of the table metadata.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMetadataLocation</c> permission to use this
        /// operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMetadataLocation service method.</param>
        /// <returns>The response from the GetTableMetadataLocation service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMetadataLocation">REST API Reference for GetTableMetadataLocation Operation</seealso>
        public virtual GetTableMetadataLocationResponse GetTableMetadataLocation(GetTableMetadataLocationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMetadataLocationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMetadataLocationResponseUnmarshaller.Instance;

            return Invoke<GetTableMetadataLocationResponse>(request, options);
        }
#else
        internal virtual GetTableMetadataLocationResponse GetTableMetadataLocation(GetTableMetadataLocationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMetadataLocationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMetadataLocationResponseUnmarshaller.Instance;

            return Invoke<GetTableMetadataLocationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the location of the table metadata.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMetadataLocation</c> permission to use this
        /// operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMetadataLocation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableMetadataLocation service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMetadataLocation">REST API Reference for GetTableMetadataLocation Operation</seealso>
        public virtual Task<GetTableMetadataLocationResponse> GetTableMetadataLocationAsync(GetTableMetadataLocationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMetadataLocationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMetadataLocationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableMetadataLocationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets the details of a migration, including its state, the reason it failed, its statistics
        /// and the location of its reports. Identify the migration by its <c>migrationId</c>,
        /// or specify the <c>tableARN</c> of a destination table to get that table's most recent
        /// migration.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMigration service method.</param>
        /// <returns>The response from the GetTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMigration">REST API Reference for GetTableMigration Operation</seealso>
        public virtual GetTableMigrationResponse GetTableMigration(GetTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMigrationResponseUnmarshaller.Instance;

            return Invoke<GetTableMigrationResponse>(request, options);
        }
#else
        internal virtual GetTableMigrationResponse GetTableMigration(GetTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMigrationResponseUnmarshaller.Instance;

            return Invoke<GetTableMigrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets the details of a migration, including its state, the reason it failed, its statistics
        /// and the location of its reports. Identify the migration by its <c>migrationId</c>,
        /// or specify the <c>tableARN</c> of a destination table to get that table's most recent
        /// migration.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:GetTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableMigration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableMigration">REST API Reference for GetTableMigration Operation</seealso>
        public virtual Task<GetTableMigrationResponse> GetTableMigrationAsync(GetTableMigrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableMigrationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableMigrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Gets details about a table policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-table-policy.html#table-policy-get">Viewing
        /// a table policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTablePolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTablePolicy service method.</param>
        /// <returns>The response from the GetTablePolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTablePolicy">REST API Reference for GetTablePolicy Operation</seealso>
        public virtual GetTablePolicyResponse GetTablePolicy(GetTablePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTablePolicyResponseUnmarshaller.Instance;

            return Invoke<GetTablePolicyResponse>(request, options);
        }
#else
        internal virtual GetTablePolicyResponse GetTablePolicy(GetTablePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTablePolicyResponseUnmarshaller.Instance;

            return Invoke<GetTablePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Gets details about a table policy. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-table-policy.html#table-policy-get">Viewing
        /// a table policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTablePolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTablePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTablePolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTablePolicy">REST API Reference for GetTablePolicy Operation</seealso>
        public virtual Task<GetTablePolicyResponse> GetTablePolicyAsync(GetTablePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTablePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<GetTablePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the expiration configuration settings for records in a table, and the status
        /// of the configuration. If the status of the configuration is <c>enabled</c>, records
        /// expire and are automatically removed from the table after the specified number of
        /// days.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableRecordExpirationConfiguration</c> permission
        /// to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableRecordExpirationConfiguration service method.</param>
        /// <returns>The response from the GetTableRecordExpirationConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.MethodNotAllowedException">
        /// The requested operation is not allowed on this resource. This may occur when attempting
        /// to modify a resource that is managed by a service or has restrictions that prevent
        /// the operation.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableRecordExpirationConfiguration">REST API Reference for GetTableRecordExpirationConfiguration Operation</seealso>
        public virtual GetTableRecordExpirationConfigurationResponse GetTableRecordExpirationConfiguration(GetTableRecordExpirationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRecordExpirationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableRecordExpirationConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableRecordExpirationConfigurationResponse>(request, options);
        }
#else
        internal virtual GetTableRecordExpirationConfigurationResponse GetTableRecordExpirationConfiguration(GetTableRecordExpirationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRecordExpirationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableRecordExpirationConfigurationResponseUnmarshaller.Instance;

            return Invoke<GetTableRecordExpirationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the expiration configuration settings for records in a table, and the status
        /// of the configuration. If the status of the configuration is <c>enabled</c>, records
        /// expire and are automatically removed from the table after the specified number of
        /// days.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableRecordExpirationConfiguration</c> permission
        /// to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableRecordExpirationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableRecordExpirationConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.MethodNotAllowedException">
        /// The requested operation is not allowed on this resource. This may occur when attempting
        /// to modify a resource that is managed by a service or has restrictions that prevent
        /// the operation.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableRecordExpirationConfiguration">REST API Reference for GetTableRecordExpirationConfiguration Operation</seealso>
        public virtual Task<GetTableRecordExpirationConfigurationResponse> GetTableRecordExpirationConfigurationAsync(GetTableRecordExpirationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRecordExpirationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableRecordExpirationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableRecordExpirationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the status, metrics, and details of the latest record expiration job for
        /// a table. This includes when the job ran, and whether it succeeded or failed. If the
        /// job ran successfully, this also includes statistics about the records that were removed.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableRecordExpirationJobStatus</c> permission to
        /// use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableRecordExpirationJobStatus service method.</param>
        /// <returns>The response from the GetTableRecordExpirationJobStatus service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.MethodNotAllowedException">
        /// The requested operation is not allowed on this resource. This may occur when attempting
        /// to modify a resource that is managed by a service or has restrictions that prevent
        /// the operation.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableRecordExpirationJobStatus">REST API Reference for GetTableRecordExpirationJobStatus Operation</seealso>
        public virtual GetTableRecordExpirationJobStatusResponse GetTableRecordExpirationJobStatus(GetTableRecordExpirationJobStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRecordExpirationJobStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableRecordExpirationJobStatusResponseUnmarshaller.Instance;

            return Invoke<GetTableRecordExpirationJobStatusResponse>(request, options);
        }
#else
        internal virtual GetTableRecordExpirationJobStatusResponse GetTableRecordExpirationJobStatus(GetTableRecordExpirationJobStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRecordExpirationJobStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableRecordExpirationJobStatusResponseUnmarshaller.Instance;

            return Invoke<GetTableRecordExpirationJobStatusResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the status, metrics, and details of the latest record expiration job for
        /// a table. This includes when the job ran, and whether it succeeded or failed. If the
        /// job ran successfully, this also includes statistics about the records that were removed.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableRecordExpirationJobStatus</c> permission to
        /// use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableRecordExpirationJobStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableRecordExpirationJobStatus service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.MethodNotAllowedException">
        /// The requested operation is not allowed on this resource. This may occur when attempting
        /// to modify a resource that is managed by a service or has restrictions that prevent
        /// the operation.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableRecordExpirationJobStatus">REST API Reference for GetTableRecordExpirationJobStatus Operation</seealso>
        public virtual Task<GetTableRecordExpirationJobStatusResponse> GetTableRecordExpirationJobStatusAsync(GetTableRecordExpirationJobStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableRecordExpirationJobStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableRecordExpirationJobStatusResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableRecordExpirationJobStatusResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the replication configuration for a specific table.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableReplication</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableReplication service method.</param>
        /// <returns>The response from the GetTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableReplication">REST API Reference for GetTableReplication Operation</seealso>
        public virtual GetTableReplicationResponse GetTableReplication(GetTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableReplicationResponseUnmarshaller.Instance;

            return Invoke<GetTableReplicationResponse>(request, options);
        }
#else
        internal virtual GetTableReplicationResponse GetTableReplication(GetTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableReplicationResponseUnmarshaller.Instance;

            return Invoke<GetTableReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the replication configuration for a specific table.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableReplication</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableReplication">REST API Reference for GetTableReplication Operation</seealso>
        public virtual Task<GetTableReplicationResponse> GetTableReplicationAsync(GetTableReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the replication status for a table, including the status of replication
        /// to each destination. This operation provides visibility into replication health and
        /// progress.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableReplicationStatus</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableReplicationStatus service method.</param>
        /// <returns>The response from the GetTableReplicationStatus service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableReplicationStatus">REST API Reference for GetTableReplicationStatus Operation</seealso>
        public virtual GetTableReplicationStatusResponse GetTableReplicationStatus(GetTableReplicationStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableReplicationStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableReplicationStatusResponseUnmarshaller.Instance;

            return Invoke<GetTableReplicationStatusResponse>(request, options);
        }
#else
        internal virtual GetTableReplicationStatusResponse GetTableReplicationStatus(GetTableReplicationStatusRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableReplicationStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableReplicationStatusResponseUnmarshaller.Instance;

            return Invoke<GetTableReplicationStatusResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the replication status for a table, including the status of replication
        /// to each destination. This operation provides visibility into replication health and
        /// progress.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableReplicationStatus</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableReplicationStatus service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableReplicationStatus service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableReplicationStatus">REST API Reference for GetTableReplicationStatus Operation</seealso>
        public virtual Task<GetTableReplicationStatusResponse> GetTableReplicationStatusAsync(GetTableReplicationStatusRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableReplicationStatusRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableReplicationStatusResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableReplicationStatusResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Retrieves the storage class configuration for a specific table. This allows you to
        /// view the storage class settings that apply to an individual table, which may differ
        /// from the table bucket's default configuration.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableStorageClass</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableStorageClass service method.</param>
        /// <returns>The response from the GetTableStorageClass service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableStorageClass">REST API Reference for GetTableStorageClass Operation</seealso>
        public virtual GetTableStorageClassResponse GetTableStorageClass(GetTableStorageClassRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableStorageClassResponseUnmarshaller.Instance;

            return Invoke<GetTableStorageClassResponse>(request, options);
        }
#else
        internal virtual GetTableStorageClassResponse GetTableStorageClass(GetTableStorageClassRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableStorageClassResponseUnmarshaller.Instance;

            return Invoke<GetTableStorageClassResponse>(request, options);
        }
#endif

        /// <summary>
        /// Retrieves the storage class configuration for a specific table. This allows you to
        /// view the storage class settings that apply to an individual table, which may differ
        /// from the table bucket's default configuration.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:GetTableStorageClass</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the GetTableStorageClass service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the GetTableStorageClass service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/GetTableStorageClass">REST API Reference for GetTableStorageClass Operation</seealso>
        public virtual Task<GetTableStorageClassResponse> GetTableStorageClassAsync(GetTableStorageClassRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = GetTableStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = GetTableStorageClassResponseUnmarshaller.Instance;

            return InvokeAsync<GetTableStorageClassResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the namespaces within a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace.html">Table
        /// namespaces</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListNamespaces</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListNamespaces service method.</param>
        /// <returns>The response from the ListNamespaces service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListNamespaces">REST API Reference for ListNamespaces Operation</seealso>
        public virtual ListNamespacesResponse ListNamespaces(ListNamespacesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNamespacesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNamespacesResponseUnmarshaller.Instance;

            return Invoke<ListNamespacesResponse>(request, options);
        }
#else
        internal virtual ListNamespacesResponse ListNamespaces(ListNamespacesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNamespacesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNamespacesResponseUnmarshaller.Instance;

            return Invoke<ListNamespacesResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the namespaces within a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-namespace.html">Table
        /// namespaces</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListNamespaces</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListNamespaces service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListNamespaces service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListNamespaces">REST API Reference for ListNamespaces Operation</seealso>
        public virtual Task<ListNamespacesResponse> ListNamespacesAsync(ListNamespacesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListNamespacesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListNamespacesResponseUnmarshaller.Instance;

            return InvokeAsync<ListNamespacesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the Amazon S3 Storage Lens for Tables configurations in your account whose home
        /// Region is the Region that you send the request to. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  
        /// <para>
        /// Results are paginated. To get the next page of results, pass the <c>nextToken</c>
        /// from a response in your next request. Continue until a response has no <c>nextToken</c>.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListStorageLensConfigurations</c> permission to use
        /// this operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListStorageLensConfigurations service method.</param>
        /// <returns>The response from the ListStorageLensConfigurations service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListStorageLensConfigurations">REST API Reference for ListStorageLensConfigurations Operation</seealso>
        public virtual ListStorageLensConfigurationsResponse ListStorageLensConfigurations(ListStorageLensConfigurationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListStorageLensConfigurationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListStorageLensConfigurationsResponseUnmarshaller.Instance;

            return Invoke<ListStorageLensConfigurationsResponse>(request, options);
        }
#else
        internal virtual ListStorageLensConfigurationsResponse ListStorageLensConfigurations(ListStorageLensConfigurationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListStorageLensConfigurationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListStorageLensConfigurationsResponseUnmarshaller.Instance;

            return Invoke<ListStorageLensConfigurationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the Amazon S3 Storage Lens for Tables configurations in your account whose home
        /// Region is the Region that you send the request to. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  
        /// <para>
        /// Results are paginated. To get the next page of results, pass the <c>nextToken</c>
        /// from a response in your next request. Continue until a response has no <c>nextToken</c>.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListStorageLensConfigurations</c> permission to use
        /// this operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListStorageLensConfigurations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListStorageLensConfigurations service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListStorageLensConfigurations">REST API Reference for ListStorageLensConfigurations Operation</seealso>
        public virtual Task<ListStorageLensConfigurationsResponse> ListStorageLensConfigurationsAsync(ListStorageLensConfigurationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListStorageLensConfigurationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListStorageLensConfigurationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListStorageLensConfigurationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists table buckets for your account. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets.html">S3
        /// Table buckets</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListTableBuckets</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTableBuckets service method.</param>
        /// <returns>The response from the ListTableBuckets service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTableBuckets">REST API Reference for ListTableBuckets Operation</seealso>
        public virtual ListTableBucketsResponse ListTableBuckets(ListTableBucketsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTableBucketsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTableBucketsResponseUnmarshaller.Instance;

            return Invoke<ListTableBucketsResponse>(request, options);
        }
#else
        internal virtual ListTableBucketsResponse ListTableBuckets(ListTableBucketsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTableBucketsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTableBucketsResponseUnmarshaller.Instance;

            return Invoke<ListTableBucketsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists table buckets for your account. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-buckets.html">S3
        /// Table buckets</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListTableBuckets</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTableBuckets service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTableBuckets service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTableBuckets">REST API Reference for ListTableBuckets Operation</seealso>
        public virtual Task<ListTableBucketsResponse> ListTableBucketsAsync(ListTableBucketsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTableBucketsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTableBucketsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTableBucketsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists the migrations whose destination is in a table bucket, a namespace or a table.
        /// Specify a <c>tableBucketARN</c> to list the migrations into a table bucket, and add
        /// a <c>namespace</c>, or a <c>namespace</c> and a <c>name</c>, to narrow the list. Or
        /// specify a <c>tableARN</c> to list the migrations into a table.
        /// 
        ///  
        /// <para>
        /// Migrations are listed newest first. Results are paginated: use <c>maxResults</c> to
        /// set the page size, and pass the <c>nextToken</c> from a response to retrieve the next
        /// page of results. A page can contain fewer migrations than <c>maxResults</c>, or none,
        /// and still return a <c>nextToken</c>. Continue until a response has no <c>nextToken</c>.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:ListTableMigrations</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTableMigrations service method.</param>
        /// <returns>The response from the ListTableMigrations service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTableMigrations">REST API Reference for ListTableMigrations Operation</seealso>
        public virtual ListTableMigrationsResponse ListTableMigrations(ListTableMigrationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTableMigrationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTableMigrationsResponseUnmarshaller.Instance;

            return Invoke<ListTableMigrationsResponse>(request, options);
        }
#else
        internal virtual ListTableMigrationsResponse ListTableMigrations(ListTableMigrationsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTableMigrationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTableMigrationsResponseUnmarshaller.Instance;

            return Invoke<ListTableMigrationsResponse>(request, options);
        }
#endif

        /// <summary>
        /// Lists the migrations whose destination is in a table bucket, a namespace or a table.
        /// Specify a <c>tableBucketARN</c> to list the migrations into a table bucket, and add
        /// a <c>namespace</c>, or a <c>namespace</c> and a <c>name</c>, to narrow the list. Or
        /// specify a <c>tableARN</c> to list the migrations into a table.
        /// 
        ///  
        /// <para>
        /// Migrations are listed newest first. Results are paginated: use <c>maxResults</c> to
        /// set the page size, and pass the <c>nextToken</c> from a response to retrieve the next
        /// page of results. A page can contain fewer migrations than <c>maxResults</c>, or none,
        /// and still return a <c>nextToken</c>. Continue until a response has no <c>nextToken</c>.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:ListTableMigrations</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTableMigrations service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTableMigrations service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTableMigrations">REST API Reference for ListTableMigrations Operation</seealso>
        public virtual Task<ListTableMigrationsResponse> ListTableMigrationsAsync(ListTableMigrationsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTableMigrationsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTableMigrationsResponseUnmarshaller.Instance;

            return InvokeAsync<ListTableMigrationsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// List tables in the given table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-tables.html">S3
        /// Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListTables</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTables service method.</param>
        /// <returns>The response from the ListTables service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTables">REST API Reference for ListTables Operation</seealso>
        public virtual ListTablesResponse ListTables(ListTablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTablesResponseUnmarshaller.Instance;

            return Invoke<ListTablesResponse>(request, options);
        }
#else
        internal virtual ListTablesResponse ListTables(ListTablesRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTablesResponseUnmarshaller.Instance;

            return Invoke<ListTablesResponse>(request, options);
        }
#endif

        /// <summary>
        /// List tables in the given table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-tables.html">S3
        /// Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:ListTables</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTables service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTables service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTables">REST API Reference for ListTables Operation</seealso>
        public virtual Task<ListTablesResponse> ListTablesAsync(ListTablesRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTablesRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTablesResponseUnmarshaller.Instance;

            return InvokeAsync<ListTablesResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Lists all of the tags applied to a specified Amazon S3 Tables resource. Each tag is
        /// a label consisting of a key and value pair. Tags can help you organize, track costs
        /// for, and control access to resources. 
        /// 
        ///  <note> 
        /// <para>
        /// For a list of S3 resources that support tagging, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html#manage-tags">Managing
        /// tags for Amazon S3 resources</a>.
        /// </para>
        ///  </note> <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// For tables, table buckets, and S3 Storage Lens for Tables configurations, you must
        /// have the <c>s3tables:ListTagsForResource</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <returns>The response from the ListTagsForResource service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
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
        /// Lists all of the tags applied to a specified Amazon S3 Tables resource. Each tag is
        /// a label consisting of a key and value pair. Tags can help you organize, track costs
        /// for, and control access to resources. 
        /// 
        ///  <note> 
        /// <para>
        /// For a list of S3 resources that support tagging, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html#manage-tags">Managing
        /// tags for Amazon S3 resources</a>.
        /// </para>
        ///  </note> <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// For tables, table buckets, and S3 Storage Lens for Tables configurations, you must
        /// have the <c>s3tables:ListTagsForResource</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the ListTagsForResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the ListTagsForResource service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/ListTagsForResource">REST API Reference for ListTagsForResource Operation</seealso>
        public virtual Task<ListTagsForResourceResponse> ListTagsForResourceAsync(ListTagsForResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = ListTagsForResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = ListTagsForResourceResponseUnmarshaller.Instance;

            return InvokeAsync<ListTagsForResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// The <c>PutRows</c> operation writes rows to a channel of a table in Amazon S3 Tables,
        /// so that you can stream data into the table.
        /// 
        ///  
        /// <para>
        /// The following limits apply to each request:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The maximum payload size is 50 MiB (52,428,800 bytes). If the payload is larger, the
        /// request fails with a <c>BadRequestException</c> error.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The maximum number of rows in a payload is 100,000. If the payload contains more rows,
        /// the request fails with a <c>BadRequestException</c> error.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Only the <c>default</c> channel is supported. If you specify any other <c>channelId</c>,
        /// the request fails with a <c>BadRequestException</c> error.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can gzip-compress the request body and set <c>Content-Encoding: gzip</c>. The
        /// 50 MiB limit applies to the request body and, if the body is compressed, also to the
        /// decompressed body. The data decoded from the payload is also limited to 50 MiB.
        /// </para>
        ///  
        /// <para>
        /// To send Avro, set <c>payloadFormat</c> to <c>AVRO</c>. The payload of each request
        /// must be a single Apache Avro Object Container File (OCF) with at least one row. To
        /// write more files, send a separate request for each one. Each field of the writer schema
        /// must match a column of the table. The row limit counts the rows in the file.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// To use this operation, you must have all of the following permissions on the table.
        /// Amazon S3 Tables doesn't have a separate <c>s3tables:PutRows</c> permission.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:GetTableData</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:PutTableData</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:GetTableMetadataLocation</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:UpdateTableMetadataLocation</c> 
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutRows service method.</param>
        /// <returns>The response from the PutRows service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ServiceUnavailableException">
        /// The request failed because the service is temporarily unavailable. Retry your request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutRows">REST API Reference for PutRows Operation</seealso>
        public virtual PutRowsResponse PutRows(PutRowsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutRowsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutRowsResponseUnmarshaller.Instance;

            return Invoke<PutRowsResponse>(request, options);
        }
#else
        internal virtual PutRowsResponse PutRows(PutRowsRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutRowsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutRowsResponseUnmarshaller.Instance;

            return Invoke<PutRowsResponse>(request, options);
        }
#endif

        /// <summary>
        /// The <c>PutRows</c> operation writes rows to a channel of a table in Amazon S3 Tables,
        /// so that you can stream data into the table.
        /// 
        ///  
        /// <para>
        /// The following limits apply to each request:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The maximum payload size is 50 MiB (52,428,800 bytes). If the payload is larger, the
        /// request fails with a <c>BadRequestException</c> error.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The maximum number of rows in a payload is 100,000. If the payload contains more rows,
        /// the request fails with a <c>BadRequestException</c> error.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Only the <c>default</c> channel is supported. If you specify any other <c>channelId</c>,
        /// the request fails with a <c>BadRequestException</c> error.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// You can gzip-compress the request body and set <c>Content-Encoding: gzip</c>. The
        /// 50 MiB limit applies to the request body and, if the body is compressed, also to the
        /// decompressed body. The data decoded from the payload is also limited to 50 MiB.
        /// </para>
        ///  
        /// <para>
        /// To send Avro, set <c>payloadFormat</c> to <c>AVRO</c>. The payload of each request
        /// must be a single Apache Avro Object Container File (OCF) with at least one row. To
        /// write more files, send a separate request for each one. Each field of the writer schema
        /// must match a column of the table. The row limit counts the rows in the file.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// To use this operation, you must have all of the following permissions on the table.
        /// Amazon S3 Tables doesn't have a separate <c>s3tables:PutRows</c> permission.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:GetTableData</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:PutTableData</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:GetTableMetadataLocation</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:UpdateTableMetadataLocation</c> 
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutRows service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutRows service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ServiceUnavailableException">
        /// The request failed because the service is temporarily unavailable. Retry your request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutRows">REST API Reference for PutRows Operation</seealso>
        public virtual Task<PutRowsResponse> PutRowsAsync(PutRowsRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutRowsRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutRowsResponseUnmarshaller.Instance;

            return InvokeAsync<PutRowsResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new Amazon S3 Storage Lens for Tables configuration, or replaces an existing
        /// configuration that has the same ID. A configuration reports daily metrics about how
        /// the data in your table buckets is stored, accessed, and maintained. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
        /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
        /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
        /// User Guide</i>.
        /// 
        ///  
        /// <para>
        /// The Amazon Web Services Region that you send the request to becomes the configuration's
        /// home Region, and you can't change it later. You can create a configuration only in
        /// a supported home Region.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// To use this operation, you must have the following permissions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:PutStorageLensConfiguration</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:TagResource</c> – Required if you specify <c>tags</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:UntagResource</c> – Required if the request removes tags from an existing
        /// configuration.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateTableBucket</c> and <c>s3tables:PutTableBucketPolicy</c> – Required
        /// if you enable <c>storageLensTableDestination</c>. S3 Storage Lens uses them to create
        /// the Amazon Web Services managed table bucket <c>aws-s3</c> in your account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>organizations:DescribeOrganization</c> and <c>organizations:ListAWSServiceAccessForOrganization</c>
        /// – Required if you specify <c>awsOrg</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>organizations:ListDelegatedAdministrators</c> – Required if you specify <c>awsOrg</c>
        /// in a delegated administrator account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>iam:CreateServiceLinkedRole</c> – Required if you specify <c>awsOrg</c> and the
        /// service-linked role <c>AWSServiceRoleForS3StorageLens</c> doesn't exist in your account.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutStorageLensConfiguration service method.</param>
        /// <returns>The response from the PutStorageLensConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutStorageLensConfiguration">REST API Reference for PutStorageLensConfiguration Operation</seealso>
        public virtual PutStorageLensConfigurationResponse PutStorageLensConfiguration(PutStorageLensConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutStorageLensConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutStorageLensConfigurationResponse>(request, options);
        }
#else
        internal virtual PutStorageLensConfigurationResponse PutStorageLensConfiguration(PutStorageLensConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutStorageLensConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutStorageLensConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new Amazon S3 Storage Lens for Tables configuration, or replaces an existing
        /// configuration that has the same ID. A configuration reports daily metrics about how
        /// the data in your table buckets is stored, accessed, and maintained. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens.html">Gaining
        /// visibility into your S3 Tables storage activity and usage with Amazon S3 Storage Lens
        /// for Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>. For a complete
        /// list of S3 Storage Lens for Tables metrics, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-metrics-glossary.html">Amazon
        /// S3 Storage Lens for Tables metrics glossary</a> in the <i>Amazon Simple Storage Service
        /// User Guide</i>.
        /// 
        ///  
        /// <para>
        /// The Amazon Web Services Region that you send the request to becomes the configuration's
        /// home Region, and you can't change it later. You can create a configuration only in
        /// a supported home Region.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// To use this operation, you must have the following permissions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:PutStorageLensConfiguration</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:TagResource</c> – Required if you specify <c>tags</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:UntagResource</c> – Required if the request removes tags from an existing
        /// configuration.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateTableBucket</c> and <c>s3tables:PutTableBucketPolicy</c> – Required
        /// if you enable <c>storageLensTableDestination</c>. S3 Storage Lens uses them to create
        /// the Amazon Web Services managed table bucket <c>aws-s3</c> in your account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>organizations:DescribeOrganization</c> and <c>organizations:ListAWSServiceAccessForOrganization</c>
        /// – Required if you specify <c>awsOrg</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>organizations:ListDelegatedAdministrators</c> – Required if you specify <c>awsOrg</c>
        /// in a delegated administrator account.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>iam:CreateServiceLinkedRole</c> – Required if you specify <c>awsOrg</c> and the
        /// service-linked role <c>AWSServiceRoleForS3StorageLens</c> doesn't exist in your account.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-storage-lens-permissions.html">Setting
        /// Amazon S3 Storage Lens for Tables permissions</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutStorageLensConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutStorageLensConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutStorageLensConfiguration">REST API Reference for PutStorageLensConfiguration Operation</seealso>
        public virtual Task<PutStorageLensConfigurationResponse> PutStorageLensConfigurationAsync(PutStorageLensConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutStorageLensConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutStorageLensConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutStorageLensConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets the encryption configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketEncryption</c> permission to use this
        /// operation.
        /// </para>
        ///  <note> 
        /// <para>
        /// If you choose SSE-KMS encryption you must grant the S3 Tables maintenance principal
        /// access to your KMS key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </note> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketEncryption service method.</param>
        /// <returns>The response from the PutTableBucketEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketEncryption">REST API Reference for PutTableBucketEncryption Operation</seealso>
        public virtual PutTableBucketEncryptionResponse PutTableBucketEncryption(PutTableBucketEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketEncryptionResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketEncryptionResponse>(request, options);
        }
#else
        internal virtual PutTableBucketEncryptionResponse PutTableBucketEncryption(PutTableBucketEncryptionRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketEncryptionResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketEncryptionResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets the encryption configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketEncryption</c> permission to use this
        /// operation.
        /// </para>
        ///  <note> 
        /// <para>
        /// If you choose SSE-KMS encryption you must grant the S3 Tables maintenance principal
        /// access to your KMS key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a> in the <i>Amazon Simple Storage
        /// Service User Guide</i>.
        /// </para>
        ///  </note> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketEncryption service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketEncryption service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketEncryption">REST API Reference for PutTableBucketEncryption Operation</seealso>
        public virtual Task<PutTableBucketEncryptionResponse> PutTableBucketEncryptionAsync(PutTableBucketEncryptionRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketEncryptionRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketEncryptionResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketEncryptionResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets, updates, or removes the server access logging configuration for a table bucket.
        /// When logging is enabled, Amazon S3 delivers a record of the requests made to the table
        /// bucket and its tables to the target general purpose bucket that you specify. To disable
        /// logging, call this operation with an empty <c>tableBucketLoggingStatus</c>. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-server-logs.html">Server
        /// access logging for table buckets</a> in the <i>Amazon Simple Storage Service User
        /// Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketLogging</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketLogging service method.</param>
        /// <returns>The response from the PutTableBucketLogging service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketLogging">REST API Reference for PutTableBucketLogging Operation</seealso>
        public virtual PutTableBucketLoggingResponse PutTableBucketLogging(PutTableBucketLoggingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketLoggingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketLoggingResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketLoggingResponse>(request, options);
        }
#else
        internal virtual PutTableBucketLoggingResponse PutTableBucketLogging(PutTableBucketLoggingRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketLoggingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketLoggingResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketLoggingResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets, updates, or removes the server access logging configuration for a table bucket.
        /// When logging is enabled, Amazon S3 delivers a record of the requests made to the table
        /// bucket and its tables to the target general purpose bucket that you specify. To disable
        /// logging, call this operation with an empty <c>tableBucketLoggingStatus</c>. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-server-logs.html">Server
        /// access logging for table buckets</a> in the <i>Amazon Simple Storage Service User
        /// Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketLogging</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketLogging service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketLogging service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketLogging">REST API Reference for PutTableBucketLogging Operation</seealso>
        public virtual Task<PutTableBucketLoggingResponse> PutTableBucketLoggingAsync(PutTableBucketLoggingRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketLoggingRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketLoggingResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketLoggingResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new maintenance configuration or replaces an existing maintenance configuration
        /// for a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-table-buckets-maintenance.html">Amazon
        /// S3 table bucket maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketMaintenanceConfiguration</c> permission
        /// to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketMaintenanceConfiguration service method.</param>
        /// <returns>The response from the PutTableBucketMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketMaintenanceConfiguration">REST API Reference for PutTableBucketMaintenanceConfiguration Operation</seealso>
        public virtual PutTableBucketMaintenanceConfigurationResponse PutTableBucketMaintenanceConfiguration(PutTableBucketMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketMaintenanceConfigurationResponse>(request, options);
        }
#else
        internal virtual PutTableBucketMaintenanceConfigurationResponse PutTableBucketMaintenanceConfiguration(PutTableBucketMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketMaintenanceConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new maintenance configuration or replaces an existing maintenance configuration
        /// for a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-table-buckets-maintenance.html">Amazon
        /// S3 table bucket maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketMaintenanceConfiguration</c> permission
        /// to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketMaintenanceConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketMaintenanceConfiguration">REST API Reference for PutTableBucketMaintenanceConfiguration Operation</seealso>
        public virtual Task<PutTableBucketMaintenanceConfigurationResponse> PutTableBucketMaintenanceConfigurationAsync(PutTableBucketMaintenanceConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketMaintenanceConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketMaintenanceConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets the metrics configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketMetricsConfiguration</c> permission to
        /// use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketMetricsConfiguration service method.</param>
        /// <returns>The response from the PutTableBucketMetricsConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketMetricsConfiguration">REST API Reference for PutTableBucketMetricsConfiguration Operation</seealso>
        public virtual PutTableBucketMetricsConfigurationResponse PutTableBucketMetricsConfiguration(PutTableBucketMetricsConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketMetricsConfigurationResponse>(request, options);
        }
#else
        internal virtual PutTableBucketMetricsConfigurationResponse PutTableBucketMetricsConfiguration(PutTableBucketMetricsConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketMetricsConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets the metrics configuration for a table bucket.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketMetricsConfiguration</c> permission to
        /// use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketMetricsConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketMetricsConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketMetricsConfiguration">REST API Reference for PutTableBucketMetricsConfiguration Operation</seealso>
        public virtual Task<PutTableBucketMetricsConfigurationResponse> PutTableBucketMetricsConfigurationAsync(PutTableBucketMetricsConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketMetricsConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketMetricsConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketMetricsConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new table bucket policy or replaces an existing table bucket policy for
        /// a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-bucket-policy.html#table-bucket-policy-add">Adding
        /// a table bucket policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketPolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketPolicy service method.</param>
        /// <returns>The response from the PutTableBucketPolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketPolicy">REST API Reference for PutTableBucketPolicy Operation</seealso>
        public virtual PutTableBucketPolicyResponse PutTableBucketPolicy(PutTableBucketPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketPolicyResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketPolicyResponse>(request, options);
        }
#else
        internal virtual PutTableBucketPolicyResponse PutTableBucketPolicy(PutTableBucketPolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketPolicyResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketPolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new table bucket policy or replaces an existing table bucket policy for
        /// a table bucket. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-bucket-policy.html#table-bucket-policy-add">Adding
        /// a table bucket policy</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketPolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketPolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketPolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketPolicy">REST API Reference for PutTableBucketPolicy Operation</seealso>
        public virtual Task<PutTableBucketPolicyResponse> PutTableBucketPolicyAsync(PutTableBucketPolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketPolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketPolicyResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketPolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates or updates the replication configuration for a table bucket. This operation
        /// defines how tables in the source bucket are replicated to destination buckets. Replication
        /// helps ensure data availability and disaster recovery across regions or accounts.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketReplication</c> permission to use this
        /// operation. The IAM role specified in the configuration must have permissions to read
        /// from the source bucket and write permissions to all destination buckets.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must also have the following permissions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:GetTable</c> permission on the source table.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:ListTables</c> permission on the bucket containing the table.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateTable</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateNamespace</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:GetTableMaintenanceConfig</c> permission for the source bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:PutTableMaintenanceConfig</c> permission for the destination bucket.
        /// </para>
        ///  </li> </ul> </li> <li> 
        /// <para>
        /// You must have <c>iam:PassRole</c> permission with condition allowing roles to be passed
        /// to <c>replication.s3tables.amazonaws.com</c>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketReplication service method.</param>
        /// <returns>The response from the PutTableBucketReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketReplication">REST API Reference for PutTableBucketReplication Operation</seealso>
        public virtual PutTableBucketReplicationResponse PutTableBucketReplication(PutTableBucketReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketReplicationResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketReplicationResponse>(request, options);
        }
#else
        internal virtual PutTableBucketReplicationResponse PutTableBucketReplication(PutTableBucketReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketReplicationResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates or updates the replication configuration for a table bucket. This operation
        /// defines how tables in the source bucket are replicated to destination buckets. Replication
        /// helps ensure data availability and disaster recovery across regions or accounts.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketReplication</c> permission to use this
        /// operation. The IAM role specified in the configuration must have permissions to read
        /// from the source bucket and write permissions to all destination buckets.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must also have the following permissions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:GetTable</c> permission on the source table.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:ListTables</c> permission on the bucket containing the table.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateTable</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateNamespace</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:GetTableMaintenanceConfig</c> permission for the source bucket.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:PutTableMaintenanceConfig</c> permission for the destination bucket.
        /// </para>
        ///  </li> </ul> </li> <li> 
        /// <para>
        /// You must have <c>iam:PassRole</c> permission with condition allowing roles to be passed
        /// to <c>replication.s3tables.amazonaws.com</c>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketReplication">REST API Reference for PutTableBucketReplication Operation</seealso>
        public virtual Task<PutTableBucketReplicationResponse> PutTableBucketReplicationAsync(PutTableBucketReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Sets or updates the storage class configuration for a table bucket. This configuration
        /// serves as the default storage class for all new tables created in the bucket, allowing
        /// you to optimize storage costs at the bucket level.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketStorageClass</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketStorageClass service method.</param>
        /// <returns>The response from the PutTableBucketStorageClass service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketStorageClass">REST API Reference for PutTableBucketStorageClass Operation</seealso>
        public virtual PutTableBucketStorageClassResponse PutTableBucketStorageClass(PutTableBucketStorageClassRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketStorageClassResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketStorageClassResponse>(request, options);
        }
#else
        internal virtual PutTableBucketStorageClassResponse PutTableBucketStorageClass(PutTableBucketStorageClassRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketStorageClassResponseUnmarshaller.Instance;

            return Invoke<PutTableBucketStorageClassResponse>(request, options);
        }
#endif

        /// <summary>
        /// Sets or updates the storage class configuration for a table bucket. This configuration
        /// serves as the default storage class for all new tables created in the bucket, allowing
        /// you to optimize storage costs at the bucket level.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableBucketStorageClass</c> permission to use this
        /// operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableBucketStorageClass service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableBucketStorageClass service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableBucketStorageClass">REST API Reference for PutTableBucketStorageClass Operation</seealso>
        public virtual Task<PutTableBucketStorageClassResponse> PutTableBucketStorageClassAsync(PutTableBucketStorageClassRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableBucketStorageClassRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableBucketStorageClassResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableBucketStorageClassResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new maintenance configuration or replaces an existing maintenance configuration
        /// for a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-maintenance.html">S3
        /// Tables maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableMaintenanceConfiguration</c> permission to use
        /// this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableMaintenanceConfiguration service method.</param>
        /// <returns>The response from the PutTableMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableMaintenanceConfiguration">REST API Reference for PutTableMaintenanceConfiguration Operation</seealso>
        public virtual PutTableMaintenanceConfigurationResponse PutTableMaintenanceConfiguration(PutTableMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableMaintenanceConfigurationResponse>(request, options);
        }
#else
        internal virtual PutTableMaintenanceConfigurationResponse PutTableMaintenanceConfiguration(PutTableMaintenanceConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableMaintenanceConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableMaintenanceConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new maintenance configuration or replaces an existing maintenance configuration
        /// for a table. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-maintenance.html">S3
        /// Tables maintenance</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableMaintenanceConfiguration</c> permission to use
        /// this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableMaintenanceConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableMaintenanceConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableMaintenanceConfiguration">REST API Reference for PutTableMaintenanceConfiguration Operation</seealso>
        public virtual Task<PutTableMaintenanceConfigurationResponse> PutTableMaintenanceConfigurationAsync(PutTableMaintenanceConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableMaintenanceConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableMaintenanceConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableMaintenanceConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates a new table policy or replaces an existing table policy for a table. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-table-policy.html#table-policy-add">Adding
        /// a table policy</a> in the <i>Amazon Simple Storage Service User Guide</i>. 
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTablePolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTablePolicy service method.</param>
        /// <returns>The response from the PutTablePolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTablePolicy">REST API Reference for PutTablePolicy Operation</seealso>
        public virtual PutTablePolicyResponse PutTablePolicy(PutTablePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTablePolicyResponseUnmarshaller.Instance;

            return Invoke<PutTablePolicyResponse>(request, options);
        }
#else
        internal virtual PutTablePolicyResponse PutTablePolicy(PutTablePolicyRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTablePolicyResponseUnmarshaller.Instance;

            return Invoke<PutTablePolicyResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates a new table policy or replaces an existing table policy for a table. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-table-policy.html#table-policy-add">Adding
        /// a table policy</a> in the <i>Amazon Simple Storage Service User Guide</i>. 
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTablePolicy</c> permission to use this operation.
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTablePolicy service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTablePolicy service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTablePolicy">REST API Reference for PutTablePolicy Operation</seealso>
        public virtual Task<PutTablePolicyResponse> PutTablePolicyAsync(PutTablePolicyRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTablePolicyRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTablePolicyResponseUnmarshaller.Instance;

            return InvokeAsync<PutTablePolicyResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates or updates the expiration configuration settings for records in a table, including
        /// the status of the configuration. If you enable record expiration for a table, records
        /// expire and are automatically removed from the table after the number of days that
        /// you specify.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableRecordExpirationConfiguration</c> permission
        /// to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableRecordExpirationConfiguration service method.</param>
        /// <returns>The response from the PutTableRecordExpirationConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.MethodNotAllowedException">
        /// The requested operation is not allowed on this resource. This may occur when attempting
        /// to modify a resource that is managed by a service or has restrictions that prevent
        /// the operation.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableRecordExpirationConfiguration">REST API Reference for PutTableRecordExpirationConfiguration Operation</seealso>
        public virtual PutTableRecordExpirationConfigurationResponse PutTableRecordExpirationConfiguration(PutTableRecordExpirationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableRecordExpirationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableRecordExpirationConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableRecordExpirationConfigurationResponse>(request, options);
        }
#else
        internal virtual PutTableRecordExpirationConfigurationResponse PutTableRecordExpirationConfiguration(PutTableRecordExpirationConfigurationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableRecordExpirationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableRecordExpirationConfigurationResponseUnmarshaller.Instance;

            return Invoke<PutTableRecordExpirationConfigurationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates or updates the expiration configuration settings for records in a table, including
        /// the status of the configuration. If you enable record expiration for a table, records
        /// expire and are automatically removed from the table after the number of days that
        /// you specify.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:PutTableRecordExpirationConfiguration</c> permission
        /// to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableRecordExpirationConfiguration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableRecordExpirationConfiguration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.MethodNotAllowedException">
        /// The requested operation is not allowed on this resource. This may occur when attempting
        /// to modify a resource that is managed by a service or has restrictions that prevent
        /// the operation.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableRecordExpirationConfiguration">REST API Reference for PutTableRecordExpirationConfiguration Operation</seealso>
        public virtual Task<PutTableRecordExpirationConfigurationResponse> PutTableRecordExpirationConfigurationAsync(PutTableRecordExpirationConfigurationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableRecordExpirationConfigurationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableRecordExpirationConfigurationResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableRecordExpirationConfigurationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Creates or updates the replication configuration for a specific table. This operation
        /// allows you to define table-level replication independently of bucket-level replication,
        /// providing granular control over which tables are replicated and where.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:PutTableReplication</c> permission to use this operation.
        /// The IAM role specified in the configuration must have permissions to read from the
        /// source table and write to all destination tables.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must also have the following permissions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:GetTable</c> permission on the source table being replicated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateTable</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateNamespace</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:GetTableMaintenanceConfig</c> permission for the source table.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:PutTableMaintenanceConfig</c> permission for the destination table.
        /// </para>
        ///  </li> </ul> </li> <li> 
        /// <para>
        /// You must have <c>iam:PassRole</c> permission with condition allowing roles to be passed
        /// to <c>replication.s3tables.amazonaws.com</c>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableReplication service method.</param>
        /// <returns>The response from the PutTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableReplication">REST API Reference for PutTableReplication Operation</seealso>
        public virtual PutTableReplicationResponse PutTableReplication(PutTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableReplicationResponseUnmarshaller.Instance;

            return Invoke<PutTableReplicationResponse>(request, options);
        }
#else
        internal virtual PutTableReplicationResponse PutTableReplication(PutTableReplicationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableReplicationResponseUnmarshaller.Instance;

            return Invoke<PutTableReplicationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Creates or updates the replication configuration for a specific table. This operation
        /// allows you to define table-level replication independently of bucket-level replication,
        /// providing granular control over which tables are replicated and where.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:PutTableReplication</c> permission to use this operation.
        /// The IAM role specified in the configuration must have permissions to read from the
        /// source table and write to all destination tables.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must also have the following permissions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>s3tables:GetTable</c> permission on the source table being replicated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateTable</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:CreateNamespace</c> permission for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:GetTableMaintenanceConfig</c> permission for the source table.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>s3tables:PutTableMaintenanceConfig</c> permission for the destination table.
        /// </para>
        ///  </li> </ul> </li> <li> 
        /// <para>
        /// You must have <c>iam:PassRole</c> permission with condition allowing roles to be passed
        /// to <c>replication.s3tables.amazonaws.com</c>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the PutTableReplication service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the PutTableReplication service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/PutTableReplication">REST API Reference for PutTableReplication Operation</seealso>
        public virtual Task<PutTableReplicationResponse> PutTableReplicationAsync(PutTableReplicationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = PutTableReplicationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = PutTableReplicationResponseUnmarshaller.Instance;

            return InvokeAsync<PutTableReplicationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Renames a table or a namespace. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-tables.html">S3
        /// Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:RenameTable</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RenameTable service method.</param>
        /// <returns>The response from the RenameTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/RenameTable">REST API Reference for RenameTable Operation</seealso>
        public virtual RenameTableResponse RenameTable(RenameTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RenameTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RenameTableResponseUnmarshaller.Instance;

            return Invoke<RenameTableResponse>(request, options);
        }
#else
        internal virtual RenameTableResponse RenameTable(RenameTableRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RenameTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RenameTableResponseUnmarshaller.Instance;

            return Invoke<RenameTableResponse>(request, options);
        }
#endif

        /// <summary>
        /// Renames a table or a namespace. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-tables.html">S3
        /// Tables</a> in the <i>Amazon Simple Storage Service User Guide</i>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:RenameTable</c> permission to use this operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the RenameTable service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the RenameTable service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/RenameTable">REST API Reference for RenameTable Operation</seealso>
        public virtual Task<RenameTableResponse> RenameTableAsync(RenameTableRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = RenameTableRequestMarshaller.Instance;
            options.ResponseUnmarshaller = RenameTableResponseUnmarshaller.Instance;

            return InvokeAsync<RenameTableResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Starts migrating an Amazon Web Services Glue Data Catalog table into a new table in
        /// a table bucket. The migration runs asynchronously: this operation returns the migration
        /// ID and its initial state, and you track progress with <c>GetTableMigration</c>.
        /// 
        ///  
        /// <para>
        /// The namespace must already exist. If a table with the specified name already exists,
        /// the request fails with a <c>ConflictException</c>. The request has no client token.
        /// If a request times out, call <c>ListTableMigrations</c> to check whether the migration
        /// started before you retry.
        /// </para>
        ///  
        /// <para>
        /// The migration creates the table during planning and commits data to it as it runs.
        /// Until you call <c>CompleteTableMigration</c>, you can read the table, but you can't
        /// write to it. If the migration fails or is cancelled, the table and the data already
        /// committed to it remain.
        /// </para>
        ///  
        /// <para>
        /// The migration first checks the source and the destination, and writes the table compatibility
        /// and object compatibility reports to the bucket that you specify in <c>migrationOutput</c>.
        /// If you set <c>reviewMigrationPlan</c> to <c>true</c>, the migration waits in the <c>pendingReview</c>
        /// state so that you can review the reports, and continues only when you call <c>UpdateTableMigration</c>
        /// with <c>requestedState</c> set to <c>queued</c>. Otherwise, it continues to migrate
        /// the data, and writes the object migration report when the migration ends. If planning
        /// fails, the migration writes no object migration report.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:StartTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must have the <c>iam:PassRole</c> permission on the role that you specify in <c>roleARN</c>,
        /// with a condition that allows passing it to <c>migration.s3tables.amazonaws.com</c>.
        /// Set the <c>iam:AssociatedResourceArn</c> condition key to the table bucket ARN.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If <c>destinationTable</c> specifies SSE-KMS encryption, you must have the <c>kms:DescribeKey</c>
        /// and <c>kms:GenerateDataKey</c> permissions on the KMS key. You must also grant the
        /// S3 Tables maintenance principal access to the key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTableMigration service method.</param>
        /// <returns>The response from the StartTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/StartTableMigration">REST API Reference for StartTableMigration Operation</seealso>
        public virtual StartTableMigrationResponse StartTableMigration(StartTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTableMigrationResponseUnmarshaller.Instance;

            return Invoke<StartTableMigrationResponse>(request, options);
        }
#else
        internal virtual StartTableMigrationResponse StartTableMigration(StartTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTableMigrationResponseUnmarshaller.Instance;

            return Invoke<StartTableMigrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Starts migrating an Amazon Web Services Glue Data Catalog table into a new table in
        /// a table bucket. The migration runs asynchronously: this operation returns the migration
        /// ID and its initial state, and you track progress with <c>GetTableMigration</c>.
        /// 
        ///  
        /// <para>
        /// The namespace must already exist. If a table with the specified name already exists,
        /// the request fails with a <c>ConflictException</c>. The request has no client token.
        /// If a request times out, call <c>ListTableMigrations</c> to check whether the migration
        /// started before you retry.
        /// </para>
        ///  
        /// <para>
        /// The migration creates the table during planning and commits data to it as it runs.
        /// Until you call <c>CompleteTableMigration</c>, you can read the table, but you can't
        /// write to it. If the migration fails or is cancelled, the table and the data already
        /// committed to it remain.
        /// </para>
        ///  
        /// <para>
        /// The migration first checks the source and the destination, and writes the table compatibility
        /// and object compatibility reports to the bucket that you specify in <c>migrationOutput</c>.
        /// If you set <c>reviewMigrationPlan</c> to <c>true</c>, the migration waits in the <c>pendingReview</c>
        /// state so that you can review the reports, and continues only when you call <c>UpdateTableMigration</c>
        /// with <c>requestedState</c> set to <c>queued</c>. Otherwise, it continues to migrate
        /// the data, and writes the object migration report when the migration ends. If planning
        /// fails, the migration writes no object migration report.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:StartTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must have the <c>iam:PassRole</c> permission on the role that you specify in <c>roleARN</c>,
        /// with a condition that allows passing it to <c>migration.s3tables.amazonaws.com</c>.
        /// Set the <c>iam:AssociatedResourceArn</c> condition key to the table bucket ARN.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If <c>destinationTable</c> specifies SSE-KMS encryption, you must have the <c>kms:DescribeKey</c>
        /// and <c>kms:GenerateDataKey</c> permissions on the KMS key. You must also grant the
        /// S3 Tables maintenance principal access to the key. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-kms-permissions.html">Permissions
        /// requirements for S3 Tables SSE-KMS encryption</a>.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the StartTableMigration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the StartTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/StartTableMigration">REST API Reference for StartTableMigration Operation</seealso>
        public virtual Task<StartTableMigrationResponse> StartTableMigrationAsync(StartTableMigrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = StartTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = StartTableMigrationResponseUnmarshaller.Instance;

            return InvokeAsync<StartTableMigrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Migrates the changes in the source table since the previous start or sync, such as
        /// added and deleted source objects, into the destination table. The sync runs asynchronously:
        /// this operation returns the migration ID of the sync and its initial state, and you
        /// track progress with <c>GetTableMigration</c>.
        /// 
        ///  
        /// <para>
        /// A sync uses the source, destination, and data migration settings of the table's migration,
        /// and plans the work and writes its reports in the same way as <c>StartTableMigration</c>.
        /// You can sync after a start or sync that succeeded, failed, or was cancelled, if an
        /// earlier start or sync of the table has a valid plan (<c>hasValidPlan</c>). You can't
        /// sync a table while a start or sync is in progress for it, and you can sync a table
        /// until you call <c>CompleteTableMigration</c> for it.
        /// </para>
        ///  
        /// <para>
        /// If you overwrite a source object after an earlier migration migrated it, the sync
        /// fails. If no earlier start or sync of the table has a valid plan, you can't sync the
        /// table. To migrate it again, delete the destination table and start a new migration.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:SyncTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must have the <c>iam:PassRole</c> permission on the role that you specify in <c>roleARN</c>,
        /// with a condition that allows passing it to <c>migration.s3tables.amazonaws.com</c>.
        /// Set the <c>iam:AssociatedResourceArn</c> condition key to the table ARN.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SyncTableMigration service method.</param>
        /// <returns>The response from the SyncTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/SyncTableMigration">REST API Reference for SyncTableMigration Operation</seealso>
        public virtual SyncTableMigrationResponse SyncTableMigration(SyncTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SyncTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SyncTableMigrationResponseUnmarshaller.Instance;

            return Invoke<SyncTableMigrationResponse>(request, options);
        }
#else
        internal virtual SyncTableMigrationResponse SyncTableMigration(SyncTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SyncTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SyncTableMigrationResponseUnmarshaller.Instance;

            return Invoke<SyncTableMigrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Migrates the changes in the source table since the previous start or sync, such as
        /// added and deleted source objects, into the destination table. The sync runs asynchronously:
        /// this operation returns the migration ID of the sync and its initial state, and you
        /// track progress with <c>GetTableMigration</c>.
        /// 
        ///  
        /// <para>
        /// A sync uses the source, destination, and data migration settings of the table's migration,
        /// and plans the work and writes its reports in the same way as <c>StartTableMigration</c>.
        /// You can sync after a start or sync that succeeded, failed, or was cancelled, if an
        /// earlier start or sync of the table has a valid plan (<c>hasValidPlan</c>). You can't
        /// sync a table while a start or sync is in progress for it, and you can sync a table
        /// until you call <c>CompleteTableMigration</c> for it.
        /// </para>
        ///  
        /// <para>
        /// If you overwrite a source object after an earlier migration migrated it, the sync
        /// fails. If no earlier start or sync of the table has a valid plan, you can't sync the
        /// table. To migrate it again, delete the destination table and start a new migration.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:SyncTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// You must have the <c>iam:PassRole</c> permission on the role that you specify in <c>roleARN</c>,
        /// with a condition that allows passing it to <c>migration.s3tables.amazonaws.com</c>.
        /// Set the <c>iam:AssociatedResourceArn</c> condition key to the table ARN.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the SyncTableMigration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the SyncTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/SyncTableMigration">REST API Reference for SyncTableMigration Operation</seealso>
        public virtual Task<SyncTableMigrationResponse> SyncTableMigrationAsync(SyncTableMigrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = SyncTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = SyncTableMigrationResponseUnmarshaller.Instance;

            return InvokeAsync<SyncTableMigrationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Applies one or more user-defined tags to an Amazon S3 Tables resource or updates existing
        /// tags. Each tag is a label consisting of a key and value pair. Tags can help you organize,
        /// track costs for, and control access to your resources. You can add up to 50 tags for
        /// each S3 resource. 
        /// 
        ///  <note> 
        /// <para>
        /// For a list of S3 resources that support tagging, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html#manage-tags">Managing
        /// tags for Amazon S3 resources</a>.
        /// </para>
        ///  </note> <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// For tables, table buckets, and S3 Storage Lens for Tables configurations, you must
        /// have the <c>s3tables:TagResource</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <returns>The response from the TagResource service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/TagResource">REST API Reference for TagResource Operation</seealso>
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
        /// Applies one or more user-defined tags to an Amazon S3 Tables resource or updates existing
        /// tags. Each tag is a label consisting of a key and value pair. Tags can help you organize,
        /// track costs for, and control access to your resources. You can add up to 50 tags for
        /// each S3 resource. 
        /// 
        ///  <note> 
        /// <para>
        /// For a list of S3 resources that support tagging, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html#manage-tags">Managing
        /// tags for Amazon S3 resources</a>.
        /// </para>
        ///  </note> <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// For tables, table buckets, and S3 Storage Lens for Tables configurations, you must
        /// have the <c>s3tables:TagResource</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the TagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the TagResource service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/TagResource">REST API Reference for TagResource Operation</seealso>
        public virtual Task<TagResourceResponse> TagResourceAsync(TagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = TagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = TagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<TagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Removes the specified user-defined tags from an Amazon S3 Tables resource. You can
        /// pass one or more tag keys. 
        /// 
        ///  <note> 
        /// <para>
        /// For a list of S3 resources that support tagging, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html#manage-tags">Managing
        /// tags for Amazon S3 resources</a>.
        /// </para>
        ///  </note> <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// For tables, table buckets, and S3 Storage Lens for Tables configurations, you must
        /// have the <c>s3tables:UntagResource</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <returns>The response from the UntagResource service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/UntagResource">REST API Reference for UntagResource Operation</seealso>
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
        /// Removes the specified user-defined tags from an Amazon S3 Tables resource. You can
        /// pass one or more tag keys. 
        /// 
        ///  <note> 
        /// <para>
        /// For a list of S3 resources that support tagging, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/tagging.html#manage-tags">Managing
        /// tags for Amazon S3 resources</a>.
        /// </para>
        ///  </note> <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// For tables, table buckets, and S3 Storage Lens for Tables configurations, you must
        /// have the <c>s3tables:UntagResource</c> permission to use this operation.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UntagResource service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UntagResource service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/UntagResource">REST API Reference for UntagResource Operation</seealso>
        public virtual Task<UntagResourceResponse> UntagResourceAsync(UntagResourceRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UntagResourceRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UntagResourceResponseUnmarshaller.Instance;

            return InvokeAsync<UntagResourceResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Updates the metadata location for a table. The metadata location of a table must be
        /// an S3 URI that begins with the table's warehouse location. The metadata location for
        /// an Apache Iceberg table must end with <c>.metadata.json</c>, or if the metadata file
        /// is Gzip-compressed, <c>.metadata.json.gz</c>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:UpdateTableMetadataLocation</c> permission to use this
        /// operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTableMetadataLocation service method.</param>
        /// <returns>The response from the UpdateTableMetadataLocation service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/UpdateTableMetadataLocation">REST API Reference for UpdateTableMetadataLocation Operation</seealso>
        public virtual UpdateTableMetadataLocationResponse UpdateTableMetadataLocation(UpdateTableMetadataLocationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTableMetadataLocationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTableMetadataLocationResponseUnmarshaller.Instance;

            return Invoke<UpdateTableMetadataLocationResponse>(request, options);
        }
#else
        internal virtual UpdateTableMetadataLocationResponse UpdateTableMetadataLocation(UpdateTableMetadataLocationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTableMetadataLocationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTableMetadataLocationResponseUnmarshaller.Instance;

            return Invoke<UpdateTableMetadataLocationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Updates the metadata location for a table. The metadata location of a table must be
        /// an S3 URI that begins with the table's warehouse location. The metadata location for
        /// an Apache Iceberg table must end with <c>.metadata.json</c>, or if the metadata file
        /// is Gzip-compressed, <c>.metadata.json.gz</c>.
        /// 
        ///  <dl> <dt>Permissions</dt> <dd> 
        /// <para>
        /// You must have the <c>s3tables:UpdateTableMetadataLocation</c> permission to use this
        /// operation. 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTableMetadataLocation service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTableMetadataLocation service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/UpdateTableMetadataLocation">REST API Reference for UpdateTableMetadataLocation Operation</seealso>
        public virtual Task<UpdateTableMetadataLocationResponse> UpdateTableMetadataLocationAsync(UpdateTableMetadataLocationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTableMetadataLocationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTableMetadataLocationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateTableMetadataLocationResponse>(request, options, cancellationToken);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Requests a state change for a migration. Identify the migration by its <c>migrationId</c>
        /// or by the <c>tableARN</c> of its destination table.
        /// 
        ///  
        /// <para>
        /// Set <c>requestedState</c> to <c>queued</c> to continue a migration in the <c>pendingReview</c>
        /// state. The migration then moves to <c>queued</c> or <c>migrating</c>. Set it to <c>cancelled</c>
        /// to cancel a migration that's <c>new</c>, <c>planning</c>, <c>pendingReview</c>, <c>queued</c>,
        /// or <c>migrating</c>. A migration in the <c>new</c> state moves directly to <c>cancelled</c>.
        /// From the other states, the migration moves to <c>cancelling</c> and finishes the work
        /// in progress. It then ends in the <c>cancelled</c> state, or in the <c>failed</c> state
        /// if any objects failed to migrate. Data that the migration already committed stays
        /// in the destination table.
        /// </para>
        ///  
        /// <para>
        /// If you request <c>queued</c> for a migration that's already <c>queued</c> or <c>migrating</c>,
        /// the request fails with a <c>ConflictException</c>. From any other state except <c>pendingReview</c>,
        /// it fails with a <c>BadRequestException</c>.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:UpdateTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTableMigration service method.</param>
        /// <returns>The response from the UpdateTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/UpdateTableMigration">REST API Reference for UpdateTableMigration Operation</seealso>
        public virtual UpdateTableMigrationResponse UpdateTableMigration(UpdateTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTableMigrationResponseUnmarshaller.Instance;

            return Invoke<UpdateTableMigrationResponse>(request, options);
        }
#else
        internal virtual UpdateTableMigrationResponse UpdateTableMigration(UpdateTableMigrationRequest request)
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTableMigrationResponseUnmarshaller.Instance;

            return Invoke<UpdateTableMigrationResponse>(request, options);
        }
#endif

        /// <summary>
        /// Requests a state change for a migration. Identify the migration by its <c>migrationId</c>
        /// or by the <c>tableARN</c> of its destination table.
        /// 
        ///  
        /// <para>
        /// Set <c>requestedState</c> to <c>queued</c> to continue a migration in the <c>pendingReview</c>
        /// state. The migration then moves to <c>queued</c> or <c>migrating</c>. Set it to <c>cancelled</c>
        /// to cancel a migration that's <c>new</c>, <c>planning</c>, <c>pendingReview</c>, <c>queued</c>,
        /// or <c>migrating</c>. A migration in the <c>new</c> state moves directly to <c>cancelled</c>.
        /// From the other states, the migration moves to <c>cancelling</c> and finishes the work
        /// in progress. It then ends in the <c>cancelled</c> state, or in the <c>failed</c> state
        /// if any objects failed to migrate. Data that the migration already committed stays
        /// in the destination table.
        /// </para>
        ///  
        /// <para>
        /// If you request <c>queued</c> for a migration that's already <c>queued</c> or <c>migrating</c>,
        /// the request fails with a <c>ConflictException</c>. From any other state except <c>pendingReview</c>,
        /// it fails with a <c>BadRequestException</c>.
        /// </para>
        ///  <dl> <dt>Permissions</dt> <dd> <ul> <li> 
        /// <para>
        /// You must have the <c>s3tables:UpdateTableMigration</c> permission to use this operation.
        /// </para>
        ///  </li> </ul> </dd> </dl>
        /// </summary>
        /// <param name="request">Container for the necessary parameters to execute the UpdateTableMigration service method.</param>
        /// <param name="cancellationToken">
        ///     A cancellation token that can be used by other objects or threads to receive notice of cancellation.
        /// </param>
        /// <returns>The response from the UpdateTableMigration service method, as returned by S3Tables.</returns>
        /// <exception cref="Amazon.S3Tables.Model.AccessDeniedException">
        /// The action cannot be performed because you do not have the required permission.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.BadRequestException">
        /// The request is invalid or malformed.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ConflictException">
        /// The request conflicts with the resource's current state, such as a previous write,
        /// an existing table, or a migration that's in progress or already in the requested state.
        /// If the conflict is with a concurrent write, you can retry the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.ForbiddenException">
        /// The caller isn't authorized to make the request.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.InternalServerErrorException">
        /// The request failed due to an internal server error.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.NotFoundException">
        /// The request was rejected because the specified resource could not be found.
        /// </exception>
        /// <exception cref="Amazon.S3Tables.Model.TooManyRequestsException">
        /// The limit on the number of requests per second was exceeded.
        /// </exception>
        /// <seealso href="http://docs.aws.amazon.com/goto/WebAPI/s3tables-2018-05-10/UpdateTableMigration">REST API Reference for UpdateTableMigration Operation</seealso>
        public virtual Task<UpdateTableMigrationResponse> UpdateTableMigrationAsync(UpdateTableMigrationRequest request, System.Threading.CancellationToken cancellationToken = default(CancellationToken))
        {
            var options = new Amazon.Runtime.Internal.InvokeOptions();
            options.RequestMarshaller = UpdateTableMigrationRequestMarshaller.Instance;
            options.ResponseUnmarshaller = UpdateTableMigrationResponseUnmarshaller.Instance;

            return InvokeAsync<UpdateTableMigrationResponse>(request, options, cancellationToken);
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
