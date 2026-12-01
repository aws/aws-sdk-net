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
    /// An agent context's agentic trace analysis settings.
    /// </summary>
    public partial class TraceAnalysisConfig
    {
        /// <summary>
        /// Gets and sets the property IncludeContextAgentTraces. 
        /// <para>
        /// Specifies whether trace analysis includes traces from the agents built into AWS Context,
        /// such as the retrieval agent. Uses <c>traceAnalysisRole</c> and takes effect only while
        /// <c>status</c> is <c>ENABLED</c>. An agent context that has never set it reads <c>ENABLED</c>.
        /// </para>
        /// </summary>
        public ContextAgentTracesStatus IncludeContextAgentTraces { get; set; }

        /// <summary>
        /// Checks to see if the IncludeContextAgentTraces property is set.
        /// </summary>
        internal bool IsSetIncludeContextAgentTraces() => this.IncludeContextAgentTraces != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether you allow AWS Context to use <c>traceAnalysisRole</c> to analyze
        /// this agent context's agent traces, and to capture its own agents' traces as <c>includeContextAgentTraces</c>
        /// specifies. Defaults to <c>ENABLED</c> when you set <c>traceAnalysisConfig</c> on CreateAgentContext.
        /// Setting it to <c>ENABLED</c> requires <c>traceAnalysisRole</c>. Setting it to <c>DISABLED</c>
        /// removes the role. An agent context that has never set it reads <c>ENABLED</c> when
        /// it has a <c>traceAnalysisRole</c>, and <c>DISABLED</c> otherwise.
        /// </para>
        /// </summary>
        public TraceAnalysisStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TraceAnalysisRole. 
        /// <para>
        /// The IAM role that AWS Context assumes to access the agent context's connected source
        /// data when it analyzes agent traces. The role must be in the same account as the agent
        /// context. Its trust policy must allow the AWS Context service principal, with <c>aws:SourceArn</c>
        /// set to the agent context's ARN and <c>aws:SourceAccount</c> set to its account. You
        /// must have <c>iam:PassRole</c> permission on the role to pass it to AWS Context. Otherwise,
        /// the request fails with <c>AccessDeniedException</c>. Required to set <c>status</c>
        /// to <c>ENABLED</c>. You can't set it while <c>status</c> is <c>DISABLED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 1011)]
        public string TraceAnalysisRole { get; set; }

        /// <summary>
        /// Checks to see if the TraceAnalysisRole property is set.
        /// </summary>
        internal bool IsSetTraceAnalysisRole() => this.TraceAnalysisRole != null;
    }
}
