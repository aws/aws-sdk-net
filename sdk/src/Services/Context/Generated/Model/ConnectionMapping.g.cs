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
    /// A connection mapping entry on CreateAgentContext and UpdateAgentContext. Each entry
    /// binds a connection to one or more ontologies within the agent context, optionally
    /// scoped by a data filter, extraction depth, and path segments.
    /// </summary>
    public partial class ConnectionMapping
    {
        /// <summary>
        /// Gets and sets the property ConnectionId. 
        /// <para>
        /// The connection, by its ID (which starts with <c>conn-</c>) or its full ARN. Required.
        /// AWS Context resolves an ID to an ARN in your account and the current Region.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string ConnectionId { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionId property is set.
        /// </summary>
        internal bool IsSetConnectionId() => this.ConnectionId != null;

        /// <summary>
        /// Gets and sets the property DataFilter. 
        /// <para>
        /// Optional. The data filter for this connection mapping. A document matches if it matches
        /// any filter in the list. Within a filter, all conditions must match. If you omit it,
        /// every document matches.
        /// </para>
        /// </summary>
        public DataFilter DataFilter { get; set; }

        /// <summary>
        /// Checks to see if the DataFilter property is set.
        /// </summary>
        internal bool IsSetDataFilter() => this.DataFilter != null;

        /// <summary>
        /// Gets and sets the property ExtractionDepth. 
        /// <para>
        /// Optional extraction depth override for BEDROCK_KNOWLEDGE_BASE connections.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ExtractionDepth { get; set; }

        /// <summary>
        /// Checks to see if the ExtractionDepth property is set.
        /// </summary>
        internal bool IsSetExtractionDepth() => this.ExtractionDepth != null;

        /// <summary>
        /// Gets and sets the property OntologyMappings. 
        /// <para>
        /// The ontology mappings for this connection mapping. Each entry identifies an ontology
        /// that this mapping targets. <c>BEDROCK_KNOWLEDGE_BASE</c> rejects the AWS managed Data
        /// ontology. <c>GLUE_DATA_CATALOG</c> rejects the AWS managed Enterprise and Business
        /// Process ontologies. AWS Context accepts a new or changed mapping to a customer-owned
        /// ontology only on <c>BEDROCK_KNOWLEDGE_BASE</c>. An incompatible mapping, or an ontology
        /// that isn't <c>PUBLISHED</c>, fails with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<OntologyMapping> OntologyMappings { get; set; } = AWSConfigs.InitializeCollections ? new List<OntologyMapping>() : null;

        /// <summary>
        /// Checks to see if the OntologyMappings property is set.
        /// </summary>
        internal bool IsSetOntologyMappings() => this.OntologyMappings != null && (this.OntologyMappings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PathSegments. 
        /// <para>
        /// The path segments that scope ingestion within the data source, 0–100 segments. Optional.
        /// An empty list is the same as omitting the field and matches everything. The segments
        /// name levels from one branch of the connection type's level hierarchy. The container
        /// levels form a contiguous prefix of that branch that starts at its root, and a link
        /// can also name the table level. AWS Context rejects a link that mixes branches. The
        /// branches are the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GLUE_DATA_CATALOG</c> - The native branch (<c>glueDatabase, glueTable</c>) and
        /// one branch for each federated AWS data source: <c>redshiftNamespace, redshiftDatabase,
        /// redshiftSchema, redshiftTable</c>, <c>rdsInstance, rdsDatabase, rdsSchema, rdsTable</c>,
        /// <c>s3TableBucket, s3Namespace, s3Table</c>, and <c>sagemakerModelGroup</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SNOWFLAKE</c> - <c>snowflakeDatabase, snowflakeSchema, snowflakeTable</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DATABRICKS</c> - <c>databricksCatalog, databricksSchema, databricksTable</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The connection holds the source's identity, such as the account locator or metastore
        /// ID, so it isn't a segment. AWS Context matches IDs as opaque strings against the source's
        /// coordinate values.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<PathSegment> PathSegments { get; set; } = AWSConfigs.InitializeCollections ? new List<PathSegment>() : null;

        /// <summary>
        /// Checks to see if the PathSegments property is set.
        /// </summary>
        internal bool IsSetPathSegments() => this.PathSegments != null && (this.PathSegments.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The connection's data source type. AWS Context sets it from the referenced connection's
        /// data source type when you create or update the mapping. Read-only.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GLUE_DATA_CATALOG</c> - An AWS Glue Data Catalog, or an AWS Glue connection that
        /// fronts a federated AWS data source.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BEDROCK_KNOWLEDGE_BASE</c> - An Amazon Bedrock knowledge base.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DATABRICKS</c> - A Databricks third-party catalog.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SNOWFLAKE</c> - A Snowflake third-party catalog.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public ConnectionType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
