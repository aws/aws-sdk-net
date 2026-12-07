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
    /// Container for the parameters to the TraverseAgentContext operation. Returns the neighbors
    /// of a seed node in an agent context, each with its properties, hop distance, and the
    /// edges that connect it to the seed. To get the seed node ID, call SearchAgentContext.
    /// </summary>
    public partial class TraverseAgentContextRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context to traverse, by ID or full Amazon Resource Name (ARN).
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
        /// Maximum total neighbors to return per page.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// Opaque continuation token from a prior response. Omit on the first page.
        /// </para>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property NodeId. 
        /// <para>
        /// The ID of the seed node to start traversal from.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 2048)]
        public string NodeId { get; set; }

        /// <summary>
        /// Checks to see if the NodeId property is set.
        /// </summary>
        internal bool IsSetNodeId() => this.NodeId != null;

        /// <summary>
        /// Gets and sets the property TraversalStrategy. 
        /// <para>
        /// Traversal directives: which edge types to follow, direction, and max depth.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TraversalStrategy TraversalStrategy { get; set; }

        /// <summary>
        /// Checks to see if the TraversalStrategy property is set.
        /// </summary>
        internal bool IsSetTraversalStrategy() => this.TraversalStrategy != null;
    }
}
