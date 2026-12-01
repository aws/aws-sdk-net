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
    /// Container for the parameters to the GetCurationProposal operation. Returns a curation
    /// proposal and a summary of the change that it holds for review. ListChangeSetOperations
    /// returns the change's individual operations.
    /// </summary>
    public partial class GetCurationProposalRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context that the proposal belongs to, by its ID or ARN. If the proposal
        /// belongs to another agent context, the request fails with <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property CurationProposalId. 
        /// <para>
        /// The proposal to fetch, by its opaque instance ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CurationProposalId { get; set; }

        /// <summary>
        /// Checks to see if the CurationProposalId property is set.
        /// </summary>
        internal bool IsSetCurationProposalId() => this.CurationProposalId != null;
    }
}
