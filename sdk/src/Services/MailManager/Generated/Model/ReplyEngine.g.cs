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

namespace Amazon.MailManager.Model
{
    /// <summary>
    /// The engine that generates the reply. You must specify exactly one member.
    /// </summary>
    public partial class ReplyEngine
    {
        /// <summary>
        /// Gets and sets the property AgentCoreHarness. 
        /// <para>
        /// An Amazon Bedrock AgentCore harness that generates the reply.
        /// </para>
        /// </summary>
        public AgentCoreHarnessReplyEngine AgentCoreHarness { get; set; }

        /// <summary>
        /// Checks to see if the AgentCoreHarness property is set.
        /// </summary>
        internal bool IsSetAgentCoreHarness() => this.AgentCoreHarness != null;

        /// <summary>
        /// Gets and sets the property AgentCoreRuntime. 
        /// <para>
        /// An Amazon Bedrock AgentCore Runtime that generates the reply.
        /// </para>
        /// </summary>
        public AgentCoreRuntimeReplyEngine AgentCoreRuntime { get; set; }

        /// <summary>
        /// Checks to see if the AgentCoreRuntime property is set.
        /// </summary>
        internal bool IsSetAgentCoreRuntime() => this.AgentCoreRuntime != null;

        /// <summary>
        /// Gets and sets the property Lambda. 
        /// <para>
        /// An Amazon Web Services Lambda function that generates the reply.
        /// </para>
        /// </summary>
        public LambdaReplyEngine Lambda { get; set; }

        /// <summary>
        /// Checks to see if the Lambda property is set.
        /// </summary>
        internal bool IsSetLambda() => this.Lambda != null;
    }
}
