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
    /// This is the response object from the AcceptCurationProposal operation.
    /// </summary>
    public partial class AcceptCurationProposalResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccessControl. 
        /// <para>
        /// Who can read the authorizing change set's content. See <c>AccessControl</c>. If the
        /// value is <c>ACL_RESTRICTED</c>, <c>ListChangeSetOperations</c> on <c>changeSetId</c>
        /// returns the operations only to an allowed end user. Any other caller gets <c>AccessDeniedException</c>,
        /// and <c>GetChangeSet</c> returns only metadata, and the proposal's title has no node
        /// names or edge endpoints. The service returns <c>accessControl</c> on every proposal.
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
        /// Gets and sets the property ChangeSetId. 
        /// <para>
        /// The change set this proposal reviews. UpdateChangeSet edits that change set in place,
        /// so this ID never changes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ChangeSetId { get; set; }

        /// <summary>
        /// Checks to see if the ChangeSetId property is set.
        /// </summary>
        internal bool IsSetChangeSetId() => this.ChangeSetId != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the curation proposal was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The date and time when the review window closes, which is when a holding policy's
        /// <c>autoRejectAfterSeconds</c> elapses. If no curator has decided the proposal by then,
        /// AWS Context rejects it with <c>statusReasonCode</c> <c>REQUEST_EXPIRED</c>. Present
        /// only while <c>status</c> is <c>PENDING_REVIEW</c> and a holding policy set a window.
        /// Absent on every other status.
        /// </para>
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property GeneratedBy. 
        /// <para>
        /// The activity that generated the change set (see <c>Activity</c>). This member can
        /// be absent, so handle a proposal that has no activity. For example, it's absent when
        /// the change set is unreadable, when AWS Context wrote the change set to load an ontology's
        /// schema, when the change set records a connection's removal, and when this API version
        /// doesn't recognize the activity.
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
        /// The proposal's opaque instance ID. Requests take it as <c>curationProposalId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property RevisionId. 
        /// <para>
        /// An opaque revision token. Pass it back as <c>revisionId</c> when you accept or reject
        /// the proposal.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RevisionId { get; set; }

        /// <summary>
        /// Checks to see if the RevisionId property is set.
        /// </summary>
        internal bool IsSetRevisionId() => this.RevisionId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the curation proposal, such as <c>PENDING_REVIEW</c> while it waits
        /// for a decision, <c>APPROVED</c> or <c>REJECTED</c> once it is decided, or <c>ARCHIVED</c>
        /// when the connection that produced it was removed from the agent context. New values
        /// can be added, so handle a status that you don't recognize.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PENDING_REVIEW</c> - Waiting for a curator's decision. The only status Accept
        /// and Reject act on.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>APPROVED</c> - A curator accepted it. Its change set is published or publishing.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>REJECTED</c> - Closed without applying its change set: a curator rejected it,
        /// or the service did when a holding policy's review window passed with no decision (<c>statusReasonCode</c>
        /// REQUEST_EXPIRED).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SUPERSEDED</c> - A newer proposal for the same document replaced it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - The proposal was accepted, but publishing its change set failed.
        /// This status is final. To apply the change, submit it again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PUBLISHING</c> - Accepted and publishing asynchronously (an ontology-schema publish).
        /// The status then changes to APPROVED or FAILED.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ARCHIVED</c> - The connection that produced it was removed from the agent context.
        /// <c>statusReason.code</c> is CONNECTION_REMOVED.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public CurationProposalStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReason. 
        /// <para>
        /// Why AWS Context closed the proposal. Set on an <c>ARCHIVED</c> proposal. Absent otherwise.
        /// </para>
        /// </summary>
        public StatusReason StatusReason { get; set; }

        /// <summary>
        /// Checks to see if the StatusReason property is set.
        /// </summary>
        internal bool IsSetStatusReason() => this.StatusReason != null;

        /// <summary>
        /// Gets and sets the property StatusReasonCode. 
        /// <para>
        /// Why the service decided the proposal, when it did: REQUEST_EXPIRED when a holding
        /// policy's auto-reject window passed with no decision. Absent when a curator decided
        /// it.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>REQUEST_EXPIRED</c> - The auto-reject window of a policy that held the proposal
        /// passed with no decision, so the service rejected it.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CONNECTION_REMOVED</c> - The connection was removed from the agent context. AWS
        /// Context removes the data that only that connection produced, and archives the connection's
        /// pending proposals.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public StatusReasonCode StatusReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the StatusReasonCode property is set.
        /// </summary>
        internal bool IsSetStatusReasonCode() => this.StatusReasonCode != null;

        /// <summary>
        /// Gets and sets the property Title. 
        /// <para>
        /// A one-line English title that AWS Context composes for the proposal, at most 1,024
        /// characters. For example, <c>Add 'orders' and 2 more entities, and 20 relationships</c>,
        /// <c>Add 'orders → customers' and 2 more relationships</c>, or <c>Associate ontology
        /// 'my-ontology' version 2</c>. The title names the lead node (the node that starts the
        /// most edges, otherwise the first node) by its name, or by its ID if it has no name.
        /// For an edge-only change, it names the lead relationship's two node IDs. For an ontology
        /// load, it names the ontology ID and version. The title is for display only. It is not
        /// translated and is not meant to be parsed.
        /// </para>
        ///  
        /// <para>
        /// For an <c>ACL_RESTRICTED</c> change set (see <c>accessControl</c>), the title contains
        /// only the verb and the counts, with no node, edge, type, or ontology. The title is
        /// absent when the change set is unreadable or has nothing to describe, such as a change
        /// set that records a connection's removal. A node name or ID, ontology ID, or ontology
        /// version longer than 128 characters is truncated to 128 characters, ending in <c>…</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 1024)]
        public string Title { get; set; }

        /// <summary>
        /// Checks to see if the Title property is set.
        /// </summary>
        internal bool IsSetTitle() => this.Title != null;

        /// <summary>
        /// Gets and sets the property TriggeringPolicies. 
        /// <para>
        /// The policies that routed this change set to review (the <c>HOLD_FOR_REVIEW</c> entries
        /// in the change set's evaluation). Absent if none held it.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<TriggeringPolicy> TriggeringPolicies { get; set; } = AWSConfigs.InitializeCollections ? new List<TriggeringPolicy>() : null;

        /// <summary>
        /// Checks to see if the TriggeringPolicies property is set.
        /// </summary>
        internal bool IsSetTriggeringPolicies() => this.TriggeringPolicies != null && (this.TriggeringPolicies.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the curation proposal was last updated, such as when its change
        /// set was edited or the proposal was decided. Equal to <c>createdAt</c> until the first
        /// update.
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
