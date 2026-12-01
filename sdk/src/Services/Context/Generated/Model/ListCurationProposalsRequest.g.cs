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
    /// Container for the parameters to the ListCurationProposals operation. Lists an agent
    /// context's curation proposals, newest first. A curation proposal holds a change to
    /// the agent context for review.
    /// </summary>
    public partial class ListCurationProposalsRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessControl. 
        /// <para>
        /// The <c>accessControl</c> value to list proposals for. If you omit it, every proposal
        /// in the status is listed, each with its <c>accessControl</c>. If you specify a value
        /// that isn't listed, the request fails with <c>ValidationException</c>.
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
        /// The agent context whose proposals you want to list, by its ID or ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// Maximum number of results per page (upper bound, not a target). The service might
        /// return fewer. Defaults to 50. A value outside 1–100 fails with <c>ValidationException</c>.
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
        /// The status to scope the queue to, for example, PENDING_REVIEW for the review queue.
        /// Required: a request lists one status, so list each status you want in its own request.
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
    }
}
