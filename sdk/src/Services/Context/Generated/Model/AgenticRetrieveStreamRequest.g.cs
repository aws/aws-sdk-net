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
    /// Container for the parameters to the AgenticRetrieveStream operation. Answers a natural-language
    /// question against an agent context and streams the work as it happens. The response
    /// is an event stream that contains progress events while AWS Context searches the agent
    /// context, the answer in chunks as it is generated, and a final result. The final result
    /// contains the answer and the ranked retrieved context.
    /// </summary>
    public partial class AgenticRetrieveStreamRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context to retrieve from, by its ID or ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property AnalysisConfiguration. 
        /// <para>
        /// Optional controls for post-call analysis of the retrieval: whether its trace is stored
        /// for analysis. Trace events are streamed either way.
        /// </para>
        /// </summary>
        public AnalysisConfiguration AnalysisConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AnalysisConfiguration property is set.
        /// </summary>
        internal bool IsSetAnalysisConfiguration() => this.AnalysisConfiguration != null;

        /// <summary>
        /// Gets and sets the property Messages. 
        /// <para>
        /// The conversation, as an ordered list of turns. A single-question caller sends one
        /// user message. The list carries multi-turn history so a follow-up resolves against
        /// earlier turns.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public List<Message> Messages { get; set; } = AWSConfigs.InitializeCollections ? new List<Message>() : null;

        /// <summary>
        /// Checks to see if the Messages property is set.
        /// </summary>
        internal bool IsSetMessages() => this.Messages != null && (this.Messages.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property RetrievalConfiguration. 
        /// <para>
        /// Optional bounds and configuration for the agent loop.
        /// </para>
        /// </summary>
        public StreamRetrievalConfiguration RetrievalConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the RetrievalConfiguration property is set.
        /// </summary>
        internal bool IsSetRetrievalConfiguration() => this.RetrievalConfiguration != null;

        /// <summary>
        /// Gets and sets the property SessionId. 
        /// <para>
        /// Optional. A key that you supply to group related calls, for example the turns of one
        /// conversation, for trace storage and analysis. Grouping is per account, across agent
        /// contexts, so use a value that is unique to each conversation.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string SessionId { get; set; }

        /// <summary>
        /// Checks to see if the SessionId property is set.
        /// </summary>
        internal bool IsSetSessionId() => this.SessionId != null;
    }
}
