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
    /// Container for the parameters to the SearchAgentContext operation. Searches an agent
    /// context for entities matching a query. Returns ranked entities with relevance scores
    /// and metadata. To see the edges around a result node, pass its node ID to TraverseAgentContext.
    /// </summary>
    public partial class SearchAgentContextRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context to search, by ID or full Amazon Resource Name (ARN).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property Filter. 
        /// <para>
        /// Optional filter on node attributes: a single comparison, or <c>andAll</c> of comparisons
        /// that must all match.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public SearchFilter Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property MaxResults. 
        /// <para>
        /// Maximum number of results to return per page.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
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
        /// Gets and sets the property Query. 
        /// <para>
        /// The natural-language query or keywords to search for in the agent context. AWS Context
        /// interprets it based on <c>searchType</c>: as literal text for <c>KEYWORD</c>, as a
        /// semantic concept for <c>SEMANTIC</c>, or as both for <c>AUTO</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 35000)]
        public string Query { get; set; }

        /// <summary>
        /// Checks to see if the Query property is set.
        /// </summary>
        internal bool IsSetQuery() => this.Query != null;

        /// <summary>
        /// Gets and sets the property SearchType. 
        /// <para>
        /// The search strategy to use. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>KEYWORD</c> - Full-text keyword matching (BM25).
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SEMANTIC</c> - Vector similarity of embeddings.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>AUTO</c> - Keyword matches first, then semantic matches for the remaining results.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public SearchAgentContextType SearchType { get; set; }

        /// <summary>
        /// Checks to see if the SearchType property is set.
        /// </summary>
        internal bool IsSetSearchType() => this.SearchType != null;
    }
}
