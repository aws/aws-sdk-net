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
    /// Container for the parameters to the UpdateConnection operation. Updates a connection's
    /// configuration.
    /// </summary>
    public partial class UpdateConnectionRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessConfig. 
        /// <para>
        /// The updated access configuration for the data source. If you omit it, the existing
        /// configuration is unchanged. If you provide one, it replaces the stored configuration,
        /// including its variant.
        /// </para>
        ///  
        /// <para>
        /// For <c>DATABRICKS</c> and <c>SNOWFLAKE</c>, a configuration with no variant clears
        /// a stored <c>iamRole</c>, and the connection is then returned with no <c>accessConfig</c>.
        /// </para>
        ///  
        /// <para>
        /// For <c>GLUE_DATA_CATALOG</c> and <c>BEDROCK_KNOWLEDGE_BASE</c>, you cannot add or
        /// remove the <c>iamRole</c>. An update that adds an <c>iamRole</c> to a connection stored
        /// without one fails with <c>ValidationException</c>. So does an update that provides
        /// a configuration without <c>iamRole</c> for a connection that has one. You can replace
        /// a stored role with another role. To change how such a connection reads its data source,
        /// delete the connection and create it again.
        /// </para>
        /// </summary>
        public AccessConfig AccessConfig { get; set; }

        /// <summary>
        /// Checks to see if the AccessConfig property is set.
        /// </summary>
        internal bool IsSetAccessConfig() => this.AccessConfig != null;

        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The connection to update, by its ID (which starts with <c>conn-</c>) or its ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property GlueConnectionMappings. 
        /// <para>
        /// The AWS Glue connection for each <c>redshiftNamespace</c>, and for each <c>rdsInstance</c>
        /// and <c>rdsDatabase</c> pair, in <c>scope</c>. If you omit it, the stored list is kept.
        /// A list replaces the stored list, and an empty list clears it. If the update changes
        /// <c>scope</c>, or changes the role of a connection to another account's catalog, AWS
        /// Context validates the kept list again. The rules are those of <c>CreateConnectionRequest.glueConnectionMappings</c>.
        /// You can't change the list of a <c>SNOWFLAKE</c> connection, which is keyed by <c>snowflakeDatabase</c>:
        /// omit it or send it unchanged.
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
        /// Gets and sets the property IngestionConfig. 
        /// <para>
        /// The ingestion configuration: the IAM role that a data producer assumes to push data
        /// into this connection. Required on every update, so that an existing connection always
        /// has an ingestion role that AWS Context can authorize. You must have <c>iam:PassRole</c>
        /// permission to pass this role to the data producer, and the role must be in your account.
        /// You can't clear the role.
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
        /// The new name. If you omit it, the name is unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Publish. 
        /// <para>
        /// Specifies whether to publish a third-party connection created with <c>publish: false</c>.
        /// If <c>true</c>, AWS Context configures catalog synchronization. The connection moves
        /// to ACTIVE when AWS Glue finishes provisioning the managed crawler. This has no effect
        /// on an ACTIVE connection. <c>false</c> is not accepted, because a connection can't
        /// be unpublished. Delete the connection instead.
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
        /// The new ingestion scope for the connection. If you omit it, the existing scope is
        /// unchanged. The rules of <c>CreateConnectionRequest.scope</c> apply, with the following
        /// additions:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// A <c>DATABRICKS</c> or <c>SNOWFLAKE</c> scope names at most one <c>databricksCatalog</c>
        /// or <c>snowflakeDatabase</c>, unless the existing scope already names each one.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If the stored scope has a selector with a <c>glueService</c> segment, the new scope
        /// can't be empty. Every selector that it adds must also have a <c>glueService</c> segment.
        /// Otherwise, the request fails with <c>ValidationException</c>. You can keep a selector
        /// that the stored scope already has, so resending the stored scope unchanged succeeds.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DataSourceScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property SyncSchedule. 
        /// <para>
        /// The new sync schedule for a <c>DATABRICKS</c> or <c>SNOWFLAKE</c> source. If you omit
        /// it, the existing schedule is unchanged. Not accepted for <c>GLUE_DATA_CATALOG</c>
        /// and <c>BEDROCK_KNOWLEDGE_BASE</c> connections.
        /// </para>
        /// </summary>
        public SyncSchedule SyncSchedule { get; set; }

        /// <summary>
        /// Checks to see if the SyncSchedule property is set.
        /// </summary>
        internal bool IsSetSyncSchedule() => this.SyncSchedule != null;
    }
}
