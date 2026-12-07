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
    /// This is the response object from the UpdateConnection operation.
    /// </summary>
    public partial class UpdateConnectionResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccessConfig. 
        /// <para>
        /// Per-connection access configuration: the IAM role used for data access.
        /// </para>
        /// </summary>
        public AccessConfig AccessConfig { get; set; }

        /// <summary>
        /// Checks to see if the AccessConfig property is set.
        /// </summary>
        internal bool IsSetAccessConfig() => this.AccessConfig != null;

        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the connection.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the connection was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DataSource. 
        /// <para>
        /// The typed reference to the external data source that this connection binds to. Its
        /// <c>type</c>, the authoritative kind of data source, is in <c>dataSource.type</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DataSourceReference DataSource { get; set; }

        /// <summary>
        /// Checks to see if the DataSource property is set.
        /// </summary>
        internal bool IsSetDataSource() => this.DataSource != null;

        /// <summary>
        /// Gets and sets the property Failure. 
        /// <para>
        /// The reason the connection is FAILED. Absent in every other status.
        /// </para>
        /// </summary>
        public ConnectionFailure Failure { get; set; }

        /// <summary>
        /// Checks to see if the Failure property is set.
        /// </summary>
        internal bool IsSetFailure() => this.Failure != null;

        /// <summary>
        /// Gets and sets the property GlueConnectionMappings. 
        /// <para>
        /// The AWS Glue connection for each <c>redshiftNamespace</c>, each <c>rdsInstance</c>
        /// and <c>rdsDatabase</c> pair, or each <c>snowflakeDatabase</c> in <c>scope</c>. Absent
        /// when none is configured.
        /// </para>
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
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the connection.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property IngestionConfig. 
        /// <para>
        /// The connection's ingestion configuration (the IAM role a data producer assumes to
        /// push into this connection). Absent when no ingestion role is configured.
        /// </para>
        /// </summary>
        public IngestionConfig IngestionConfig { get; set; }

        /// <summary>
        /// Checks to see if the IngestionConfig property is set.
        /// </summary>
        internal bool IsSetIngestionConfig() => this.IngestionConfig != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the connection. You set it when you create the connection and can change
        /// it with UpdateConnection. Uses the same constraints as an agent context name. Always
        /// present.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Scope. 
        /// <para>
        /// The hierarchical subset of the data source this connection ingests.
        /// </para>
        /// </summary>
        public DataSourceScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The connection's status. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - Validation or provisioning is still in progress.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The data source is reachable and, for a <c>DATABRICKS</c> or <c>SNOWFLAKE</c>
        /// connection, AWS Glue has provisioned catalog synchronization and returned its crawler
        /// ARN. This doesn't mean that a crawl has started or completed.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UPDATING</c> - The connection is being updated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETING</c> - The connection is being deleted.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - Validation or provisioning failed, and the connection can't recover.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ConnectionStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property SubStatus. 
        /// <para>
        /// The last milestone a third-party connection's lifecycle reached. Present in two statuses:
        /// CREATING, where it shows the resources provisioned so far, and DELETING, where it
        /// shows the resources removed so far. Absent in every other status and while nothing
        /// has been done yet in the current direction. CREATING at GLUE_CONNECTION_VALIDATED
        /// on a connection created with <c>publish: false</c> means it is waiting for UpdateConnection
        /// <c>publish: true</c>.
        /// </para>
        /// </summary>
        public ResourceSubStatus SubStatus { get; set; }

        /// <summary>
        /// Checks to see if the SubStatus property is set.
        /// </summary>
        internal bool IsSetSubStatus() => this.SubStatus != null;

        /// <summary>
        /// Gets and sets the property SyncSchedule. 
        /// <para>
        /// The effective sync schedule. Present for <c>DATABRICKS</c> and <c>SNOWFLAKE</c> connections
        /// (<c>DAILY</c> if you didn't specify one). Absent for <c>GLUE_DATA_CATALOG</c> and
        /// <c>BEDROCK_KNOWLEDGE_BASE</c> connections, which are event-driven.
        /// </para>
        /// </summary>
        public SyncSchedule SyncSchedule { get; set; }

        /// <summary>
        /// Checks to see if the SyncSchedule property is set.
        /// </summary>
        internal bool IsSetSyncSchedule() => this.SyncSchedule != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the resource last changed. Equal to <c>createdAt</c> until the first update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
