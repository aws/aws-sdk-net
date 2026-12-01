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
    /// Container for the parameters to the ListChangeSets operation. Lists an agent context's
    /// change sets that have the specified <c>status</c>, newest first. Each item is a summary
    /// of the change set, without its operations. To see what a change set wrote, call ListChangeSetOperations
    /// with its <c>id</c> as <c>changeSetId</c>.
    /// </summary>
    public partial class ListChangeSetsRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessControl. 
        /// <para>
        /// The <c>accessControl</c> value to list change sets for. If you omit it, every change
        /// set in the status is listed, each with its <c>accessControl</c>. If you specify a
        /// value that isn't listed, the request fails with <c>ValidationException</c>.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACL_RESTRICTED</c> - Only an allowed end user can read the content (its operations),
        /// and the change set can't be edited. Every caller can read its metadata, and its proposal's
        /// <c>title</c> names no nodes or edges.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NO_ACL</c> - Every caller can read the content.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public AccessControl AccessControl { get; set; }

        /// <summary>
        /// Checks to see if the AccessControl property is set.
        /// </summary>
        internal bool IsSetAccessControl() => this.AccessControl != null;

        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context whose change sets you want to list, by its ID or ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property GeneratedBy. 
        /// <para>
        /// The activity that generated the change sets to list, for example <c>ENTITY_RESOLUTION</c>.
        /// If you omit it, change sets from every activity are listed. If you specify a value
        /// that isn't listed, the request fails with <c>ValidationException</c>. A change set
        /// without a <c>generatedBy</c>, for example one that AWS Context wrote when it loaded
        /// an ontology's schema, matches no value.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DATA_SOURCE_EXTRACTION</c> - AWS Context extracted the content from a connected
        /// data source with a model, for example from the documents of an Amazon Bedrock knowledge
        /// base.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DATA_SOURCE_INGESTION</c> - AWS Context ingested content from a connected data
        /// source as a repeatable projection of the source, such as an AWS Glue Data Catalog
        /// sync.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ENTITY_RESOLUTION</c> - AWS Context merged duplicate entities into one canonical
        /// entity.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ONTOLOGY_GROUNDING</c> - AWS Context linked an ontology class to the data entities
        /// that instantiate it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TRACE_ANALYSIS</c> - AWS Context derived skills and instructions from recorded
        /// agent sessions.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>IMPORT_DATA_DICTIONARY_TASK</c> - An <c>IMPORT_DATA_DICTIONARY</c> task wrote
        /// the content. Change sets from earlier <c>IMPORT_VERIFIED_QUERIES</c> tasks can also
        /// carry this value.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>IMPORT_VERIFIED_QUERIES_TASK</c> - An <c>IMPORT_VERIFIED_QUERIES</c> task wrote
        /// the content.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>IMPORT_ONTOLOGY_TASK</c> - An <c>IMPORT_ONTOLOGY</c> task imported an ontology.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DIRECT_MODIFICATION</c> - A person, an agent, or an application called <c>CreateChangeSet</c>
        /// directly.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public Activity GeneratedBy { get; set; }

        /// <summary>
        /// Checks to see if the GeneratedBy property is set.
        /// </summary>
        internal bool IsSetGeneratedBy() => this.GeneratedBy != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// Maximum number of results per page (upper bound, not a target). The service might
        /// return fewer.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// Opaque pagination cursor from a prior response. Omit for the first page.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4096)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the change sets to list, for example <c>PUBLISHED</c>. Required. A request
        /// lists one status, so to list several statuses, make one request for each. If you specify
        /// a value that isn't listed, the request fails with <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ChangeSetStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
