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
    /// Container for the parameters to the ListChangeSetOperations operation. Returns what
    /// one change set wrote: every operation it holds (the nodes and relationships it adds,
    /// updates, or deletes), one page at a time, in order. This is the only read that returns
    /// a change set's contents.
    /// </summary>
    public partial class ListChangeSetOperationsRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context that owns the change set, as an ID or ARN. Authorization is on this
        /// agent context's ARN, and a change set of another agent context is a ResourceNotFoundException.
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
        /// The change set whose operations to page through, by its opaque instance ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ChangeSetId { get; set; }

        /// <summary>
        /// Checks to see if the ChangeSetId property is set.
        /// </summary>
        internal bool IsSetChangeSetId() => this.ChangeSetId != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// Maximum number of operations per page (upper bound, not a target). Defaults to 50.
        /// A value outside 1–100 fails with <c>ValidationException</c>.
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
        /// The pagination token from a previous response. Omit it for the first page.
        /// </para>
        ///  
        /// <para>
        /// The request fails with <c>ValidationException</c>, and you must start again without
        /// a token, in these cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The token was issued before an <c>UpdateChangeSet</c> edit, and the change set is
        /// still <c>PENDING</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The token was issued while an edited change set was <c>PENDING</c>, and the change
        /// set's status has since changed.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The token was issued to another end user or for another change set.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// On an <c>ACL_RESTRICTED</c> change set, AWS Context checks access before it reads
        /// the token, so a caller without access gets <c>AccessDeniedException</c> whatever token
        /// it sends. For an allowed end user, the token also carries the access decision, which
        /// expires after a few minutes. AWS Context then checks access again before it returns
        /// the page.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4096)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;
    }
}
