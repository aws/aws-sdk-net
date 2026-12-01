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
    /// Container for the parameters to the PutTrace operation. Submits an agent's execution
    /// traces so that AWS Context can extract reusable knowledge and skills from them. Call
    /// it when an agent finishes a task or session that is worth learning from. In <c>agentContextArns</c>,
    /// name the agent contexts that the traces are about. AWS Context analyzes the traces
    /// for each of them. <para> Each <c>traceDocuments</c> entry is one raw trace document
    /// in the trace schema that <c>format</c> selects. You can send 1–100 documents per call.
    /// Each document can be up to 5 MiB before encoding. If you use an AWS SDK, pass each
    /// document's raw bytes. If you call PutTrace through the agent context's MCP server
    /// or another JSON client, send each document as a base64-encoded string. To send a larger
    /// trace, split it across calls that share a <c>sessionId</c>. </para> <para> <c>sessionId</c>
    /// groups related calls into one session. If you omit it, AWS Context generates one and
    /// returns it in the response so that you can reuse it. </para> <para> Each agent context
    /// can hold up to 100,000 trace documents. If a request would exceed this quota, it fails
    /// with <c>ServiceQuotaExceededException</c>, and AWS Context stores no documents. If
    /// a request fails for any other reason, AWS Context might have stored some of its documents.
    /// To store the rest without duplicates, retry with the same <c>clientToken</c>. </para>
    /// </summary>
    public partial class PutTraceRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessControlConfig. 
        /// <para>
        /// The principals who can see the insights that AWS Context generates from the traces.
        /// If you provide entries, the caller is not included unless an entry names it.
        /// </para>
        ///  
        /// <para>
        /// If you provide no entries (<c>accessControlConfig</c> absent, or <c>accessControlList</c>
        /// absent or empty), only the end user that the caller's trusted identity propagation
        /// session names can see the insights. If the session names no end user, or there is
        /// no session, the call fails with <c>ValidationException</c> and stores nothing. In
        /// that case, name the principals, or send <c>ALLOW</c> for <c>*</c> so that every reader
        /// of the agent contexts can see the insights.
        /// </para>
        ///  
        /// <para>
        /// An entry other than <c>*</c> without <c>principalType</c>, a <c>principalId</c> that
        /// is not valid Unicode, or entries that total more than 65,536 bytes of UTF-8 are rejected
        /// with <c>ValidationException</c>. AWS Context stores principal IDs as given and does
        /// not verify them against a directory. A session's access control is the union of its
        /// traces' entries. A call that would take that union over 100 entries, or over 65,536
        /// bytes of UTF-8, fails with <c>ValidationException</c> and stores nothing.
        /// </para>
        /// </summary>
        public AccessControlConfig AccessControlConfig { get; set; }

        /// <summary>
        /// Checks to see if the AccessControlConfig property is set.
        /// </summary>
        internal bool IsSetAccessControlConfig() => this.AccessControlConfig != null;

        /// <summary>
        /// Gets and sets the property AgentContextArns. 
        /// <para>
        /// The ARNs of the agent contexts that the traces are about: 1–10 <c>agent-context/</c>
        /// ARNs that name at most 5 distinct agent contexts, in this Region and partition, all
        /// in your account. If you name more, the request fails with <c>ValidationException</c>.
        /// AWS Context authorizes <c>context:PutTrace</c> once for each agent context. If any
        /// authorization is denied, the whole call fails with <c>AccessDeniedException</c>, and
        /// nothing is stored. After authorization, if trace analysis is disabled for an agent
        /// context, the call fails with <c>ValidationException</c>, and nothing is stored.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 10)]
        public List<string> AgentContextArns { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AgentContextArns property is set.
        /// </summary>
        internal bool IsSetAgentContextArns() => this.AgentContextArns != null && (this.AgentContextArns.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Makes the call idempotent. A retry with the same token and the same request returns
        /// the same <c>sessionId</c> and does not write the traces again. Reusing the token fails
        /// with <c>ValidationException</c> if the request is different, or if another caller
        /// reuses it when <c>accessControlConfig</c> names no entries. A token is honored for
        /// 8 hours after its first use. When <c>accessControlConfig</c> names no entries and
        /// the caller's end user cannot be resolved at the time of the retry, the retry fails
        /// with <c>ValidationException</c> even if the first attempt stored traces. To complete
        /// them, resend with explicit entries under a new token.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Format. 
        /// <para>
        /// The format of the documents in <c>traceDocuments</c>. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>OTEL</c> - OpenTelemetry traces in OTLP/JSON.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ANTHROPIC</c> - Claude Code session logs, one log line per document.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>BEDROCK_CONVERSE</c> - Amazon Bedrock Converse messages, one message (<c>role</c>
        /// and <c>content</c>) per document, in conversation order.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>KIRO</c> - Kiro IDE or Kiro CLI session logs.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public TraceFormat Format { get; set; }

        /// <summary>
        /// Checks to see if the Format property is set.
        /// </summary>
        internal bool IsSetFormat() => this.Format != null;

        /// <summary>
        /// Gets and sets the property SessionId. 
        /// <para>
        /// The agent session this trace belongs to and the grouping key: multiple PutTrace calls
        /// with the same <c>sessionId</c> are one session. Optional. If you omit it, the service
        /// generates one and returns it in the response. It is not the <c>traceId</c>: an OTLP
        /// batch carries many trace_ids under one session.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string SessionId { get; set; }

        /// <summary>
        /// Checks to see if the SessionId property is set.
        /// </summary>
        internal bool IsSetSessionId() => this.SessionId != null;

        /// <summary>
        /// Gets and sets the property TraceDocuments. 
        /// <para>
        /// The raw trace documents, in the trace schema that <c>format</c> selects. You can send
        /// 1–100 documents per call, and each document can be up to 5 MiB (5,242,880 bytes) before
        /// encoding. If you use an AWS SDK, pass each document's raw bytes. If you call PutTrace
        /// through the agent context's MCP server or another JSON client, send each document
        /// as a base64-encoded string.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 100)]
        public List<MemoryStream> TraceDocuments { get; set; } = AWSConfigs.InitializeCollections ? new List<MemoryStream>() : null;

        /// <summary>
        /// Checks to see if the TraceDocuments property is set.
        /// </summary>
        internal bool IsSetTraceDocuments() => this.TraceDocuments != null && (this.TraceDocuments.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TraceMetadata. 
        /// <para>
        /// Client-supplied key-value pairs, stored with the traces as-is. The key <c>analysisMode</c>
        /// is reserved. A request that sets it fails with <c>AccessDeniedException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 50)]
        public Dictionary<string, string> TraceMetadata { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the TraceMetadata property is set.
        /// </summary>
        internal bool IsSetTraceMetadata() => this.TraceMetadata != null && (this.TraceMetadata.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
