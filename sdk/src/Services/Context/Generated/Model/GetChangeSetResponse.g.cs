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
    /// This is the response object from the GetChangeSet operation.
    /// </summary>
    public partial class GetChangeSetResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccessControl. 
        /// <para>
        /// See <c>AccessControl</c>. The service returns it on every item.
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
        /// The agent context's ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property ChangeSetVersion. 
        /// <para>
        /// The change set's latest version. Pass it to <c>UpdateChangeSet</c>. Each version is
        /// immutable. The number increases by one on each edit and each status change.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? ChangeSetVersion { get; set; }

        /// <summary>
        /// Checks to see if the ChangeSetVersion property is set.
        /// </summary>
        internal bool IsSetChangeSetVersion() => this.ChangeSetVersion.HasValue;

        /// <summary>
        /// Gets and sets the property ConnectionArn. 
        /// <para>
        /// The ARN of the connection that produced this change set. Absent for a change that
        /// no connection produced, such as a direct <c>CreateChangeSet</c> call, and for every
        /// <c>ACL_RESTRICTED</c> change set, because the connection would identify the source
        /// of the restricted content.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string ConnectionArn { get; set; }

        /// <summary>
        /// Checks to see if the ConnectionArn property is set.
        /// </summary>
        internal bool IsSetConnectionArn() => this.ConnectionArn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the change set was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property GeneratedBy. 
        /// <para>
        /// The activity that generated the change set. A change set that an <c>IMPORT_ONTOLOGY</c>
        /// task writes carries <c>IMPORT_ONTOLOGY_TASK</c>, and one that a <c>CreateChangeSet</c>
        /// call makes carries <c>DIRECT_MODIFICATION</c>. A sync of a connected data source's
        /// own metadata, such as an AWS Glue Data Catalog sync, carries <c>DATA_SOURCE_INGESTION</c>.
        /// To list the change sets that carry a value, filter <c>ListChangeSets</c> on it.
        /// </para>
        ///  
        /// <para>
        /// This member can be absent, so handle a change set that has no activity. For example,
        /// it's absent on a change set that records a connection's removal, on a change set that
        /// AWS Context wrote when it loaded an ontology's schema, and on a change set whose activity
        /// this API version doesn't recognize.
        /// </para>
        /// </summary>
        public Activity GeneratedBy { get; set; }

        /// <summary>
        /// Checks to see if the GeneratedBy property is set.
        /// </summary>
        internal bool IsSetGeneratedBy() => this.GeneratedBy != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The change set's opaque instance ID. Requests take it as <c>changeSetId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the change set. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DRAFT</c> - AWS Context is evaluating the change set against the agent context's
        /// curation policies.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING</c> - Held for review as a curation proposal. While the change set is
        /// <c>PENDING</c>, you can remove operations from it with <c>UpdateChangeSet</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AUTHORIZED</c> - The change set is approved, and AWS Context is applying it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SUPPRESSED</c> - AWS Context won't apply the change set, because a curation policy
        /// denied it or its curation proposal was closed without approval.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PUBLISHED</c> - AWS Context applied the change set to the agent context.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - AWS Context couldn't apply the change set.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        ///  <c>SUPPRESSED</c> and <c>PUBLISHED</c> are final. A <c>FAILED</c> change set can
        /// still change to <c>PUBLISHED</c> or <c>PENDING</c> if AWS Context retries applying
        /// it. New values can be added, so handle a status that you don't recognize.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ChangeSetStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Why AWS Context created or closed the change set, for example because a connection
        /// was removed from the agent context. AWS Context keeps it across later status changes,
        /// including a curator's decision. Absent when AWS Context gave no reason.
        /// </para>
        /// </summary>
        public StatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the change set was last updated, such as when its status changed
        /// or its operations were edited.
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
