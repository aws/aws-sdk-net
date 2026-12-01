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
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Net;
using Amazon.Runtime;
using Amazon.Runtime.Internal;

#pragma warning disable CS0612,CS0618,CS1570

namespace Amazon.Context.Model
{
    /// <summary>
    /// Container for the parameters to the CreateConnection operation. Creates a connection
    /// to a data source, such as an AWS Glue Data Catalog, an Amazon Bedrock knowledge base,
    /// or a third-party data catalog through an AWS Glue connection. GetConnection returns
    /// the connection's status.
    /// </summary>
    public partial class CreateConnectionRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessConfig. 
        /// <para>
        /// The access configuration for the data source, which names the AWS Identity and Access
        /// Management (IAM) role for data access. Optional.
        /// </para>
        ///  
        /// <para>
        /// For <c>GLUE_DATA_CATALOG</c> and <c>BEDROCK_KNOWLEDGE_BASE</c>, <c>iamRole</c> is
        /// the IAM role that AWS Context assumes to read the source and the AWS Glue connections
        /// in <c>glueConnectionMappings</c>. If you omit <c>accessConfig</c> or set no variant,
        /// AWS Context reads them with your own credentials. This applies whether the source
        /// is in your account or another account. For a source in another account, AWS Context
        /// checks when it creates the connection that <c>iamRole</c> can read the source, and
        /// the request fails if it can't. A source in another account with no <c>iamRole</c>
        /// isn't checked when the connection is created. An <c>accessConfig</c> with no variant
        /// is stored as absent and is not returned on the connection.
        /// </para>
        ///  
        /// <para>
        /// For <c>DATABRICKS</c> and <c>SNOWFLAKE</c>, AWS Glue reads the source with the <c>ROLE_ARN</c>
        /// of the AWS Glue connection in <c>dataSource</c>, not with <c>accessConfig</c>. For
        /// these types, <c>accessConfig</c> is reserved for other roles.
        /// </para>
        /// </summary>
        public AccessConfig AccessConfig { get; set; }

        /// <summary>
        /// Checks to see if the AccessConfig property is set.
        /// </summary>
        internal bool IsSetAccessConfig() => this.AccessConfig != null;

        /// <summary>
        /// Gets and sets the property Acknowledgements. 
        /// <para>
        /// The conditions that you acknowledge AWS Context can't honor. Specify <c>CUSTOMER_MANAGED_KEY</c>
        /// when the knowledge base is encrypted with an AWS KMS customer managed key and you
        /// accept that AWS Context stores the ingested data under AWS owned keys. If you omit
        /// it, creating a connection to such a knowledge base fails with <c>ValidationException</c>.
        /// An unknown or repeated value also fails with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> Acknowledgements { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Acknowledgements property is set.
        /// </summary>
        internal bool IsSetAcknowledgements() => this.Acknowledgements != null && (this.Acknowledgements.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A client idempotency token. It is optional, so the AWS SDKs can generate it automatically
        /// and reuse it on retries. A retry with an identical request returns the original connection.
        /// A different request returns <c>ValidationException</c>. <c>acknowledgements</c>, <c>tags</c>
        /// and, once the connection is <c>ACTIVE</c>, <c>publish</c> are not compared with the
        /// original request. A create refused for a missing acknowledgement records no token.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DataSource. 
        /// <para>
        /// The external data source that this connection binds to: its <c>type</c> and <c>location.arn</c>.
        /// The ARN must be in your account, except for <c>GLUE_DATA_CATALOG</c>, where it can
        /// name a catalog or an AWS Glue connection in another account.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GLUE_DATA_CATALOG</c> - An AWS Glue Data Catalog ARN (<c>:catalog</c> or <c>:catalog/&lt;path&gt;</c>),
        /// or the ARN of an existing AWS Glue connection (<c>:connection/&lt;name&gt;</c>) for
        /// a federated AWS data source such as Amazon Redshift or Amazon RDS. The AWS Glue connection
        /// must be a unified connection (ConnectionSchemaVersion 2) in your partition and Region
        /// that you can read. You can't specify <c>scope</c> with an AWS Glue connection ARN.
        /// While AWS Glue is still validating the connection, the request fails with <c>ConflictException</c>.
        /// If its validation failed, the request fails with <c>AccessDeniedException</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DATABRICKS</c> or <c>SNOWFLAKE</c> - The ARN of an existing AWS Glue connection
        /// whose AWS Glue ConnectionType matches <c>type</c>. AWS Context validates its Credential
        /// Broker settings, if present, and doesn't store them.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public DataSourceReference DataSource { get; set; }

        /// <summary>
        /// Checks to see if the DataSource property is set.
        /// </summary>
        internal bool IsSetDataSource() => this.DataSource != null;

        /// <summary>
        /// Gets and sets the property GlueConnectionMappings. 
        /// <para>
        /// The AWS Glue connection to use for each <c>redshiftNamespace</c>, each <c>rdsInstance</c>
        /// and <c>rdsDatabase</c> pair, or each <c>snowflakeDatabase</c> in <c>scope</c>, keyed
        /// by <c>path</c>. Optional. You can specify 0–20 entries. The following rules apply:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Once an entry names a level, every resource of that level in <c>scope</c> needs an
        /// entry. While an entry names <c>rdsInstance</c>, every selector that names an <c>rdsInstance</c>
        /// must also name its <c>rdsDatabase</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>redshiftNamespace</c> and <c>rdsInstance</c> entries require <c>dataSource</c>
        /// to be an AWS Glue Data Catalog ARN. <c>accessConfig.iamRole</c> is optional.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>snowflakeDatabase</c> entries require <c>dataSource</c> to be an AWS Glue connection
        /// ARN.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// While any entry is present, <c>scope</c> cannot contain a selector that names only
        /// a catalog or a <c>glueService</c>, because such a selector covers every resource of
        /// the catalog or service. Otherwise, a selector with a <c>glueService</c> segment follows
        /// these rules as it would without that segment. An entry's <c>path</c> never names <c>glueService</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A selector that names only <c>glueService</c> <c>REDSHIFT</c> or <c>RDS</c>, with
        /// no namespace or instance, cannot be combined with any entry. Such a connection reads
        /// only the service's metadata, and you cannot query its data.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<GlueConnectionMapping> GlueConnectionMappings { get; set; } = AWSConfigs.InitializeCollections ? new List<GlueConnectionMapping>() : null;

        /// <summary>
        /// Checks to see if the GlueConnectionMappings property is set.
        /// </summary>
        internal bool IsSetGlueConnectionMappings() => this.GlueConnectionMappings != null && (this.GlueConnectionMappings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property IngestionConfig. 
        /// <para>
        /// The ingestion configuration: the IAM role that a data producer (AWS Glue Data Catalog
        /// or Amazon Bedrock knowledge base) assumes to push data into this connection's agent
        /// contexts. It is separate from <c>accessConfig</c>, which names the role that AWS Context
        /// assumes to read the source. Required, because a connection can't ingest data without
        /// a role that its data producer can assume. You must have <c>iam:PassRole</c> permission
        /// to pass this role to the data producer, and the role must be in your account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public IngestionConfig IngestionConfig { get; set; }

        /// <summary>
        /// Checks to see if the IngestionConfig property is set.
        /// </summary>
        internal bool IsSetIngestionConfig() => this.IngestionConfig != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the connection. Required. You can change it later with UpdateConnection.
        /// Starts with a letter and contains 3–63 ASCII letters, digits, and hyphens.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Publish. 
        /// <para>
        /// Specifies whether to configure catalog synchronization and wait for it to be provisioned
        /// during this call. If you omit it, the default is <c>true</c>. For a <c>DATABRICKS</c>
        /// or <c>SNOWFLAKE</c> connection, <c>false</c> validates only the AWS Glue connection.
        /// The connection is returned as <c>CREATING</c> with <c>subStatus</c> <c>GLUE_CONNECTION_VALIDATED</c>,
        /// and you publish it later by calling UpdateConnection with <c>publish</c> set to <c>true</c>.
        /// Ignored for <c>GLUE_DATA_CATALOG</c> and <c>BEDROCK_KNOWLEDGE_BASE</c> connections,
        /// which have no sync job.
        /// </para>
        /// </summary>
        public bool? Publish { get; set; }

        /// <summary>
        /// Checks to see if the Publish property is set.
        /// </summary>
        internal bool IsSetPublish() => this.Publish.HasValue;

        /// <summary>
        /// Gets and sets the property Scope. 
        /// <para>
        /// Optional hierarchical subset of the data source to ingest. Absent means the whole
        /// source. A DATABRICKS scope names at most one <c>databricksCatalog</c>, and a SNOWFLAKE
        /// scope one <c>snowflakeDatabase</c>. A GLUE_DATA_CATALOG scope can select by service
        /// with a <c>glueService</c> segment (see <c>DataSourceScope</c>). An unknown service
        /// name, a repeated or misplaced <c>glueService</c> segment, a later level of another
        /// service, or <c>glueService</c> on another connection type returns ValidationException.
        /// </para>
        /// </summary>
        public DataSourceScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property SyncSchedule. 
        /// <para>
        /// How often AWS Context re-syncs a <c>DATABRICKS</c> or <c>SNOWFLAKE</c> source. If
        /// you omit it, the default is <c>DAILY</c>. Not accepted for <c>GLUE_DATA_CATALOG</c>
        /// and <c>BEDROCK_KNOWLEDGE_BASE</c> connections. You can change it with UpdateConnection.
        /// </para>
        /// </summary>
        public SyncSchedule SyncSchedule { get; set; }

        /// <summary>
        /// Checks to see if the SyncSchedule property is set.
        /// </summary>
        internal bool IsSetSyncSchedule() => this.SyncSchedule != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to add to the connection when you create it: up to 200 in the request, of which
        /// at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags, you also
        /// need <c>context:TagResource</c> permission on the new connection. If you specify more
        /// than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>, as
        /// on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
