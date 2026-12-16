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
    /// The Amazon Bedrock AgentCore harness that generates the reply.
    /// </summary>
    public partial class AgentCoreHarnessReplyEngine
    {
        /// <summary>
        /// Gets and sets the property AgentHarnessArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the AgentCore harness that generates the reply.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string AgentHarnessArn { get; set; }

        /// <summary>
        /// Checks to see if the AgentHarnessArn property is set.
        /// </summary>
        internal bool IsSetAgentHarnessArn() => this.AgentHarnessArn != null;

        /// <summary>
        /// Gets and sets the property HarnessQualifier. 
        /// <para>
        /// The name of the AgentCore harness endpoint. AgentCore uses <c>DEFAULT</c> when you
        /// omit this value.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 48)]
        public string HarnessQualifier { get; set; }

        /// <summary>
        /// Checks to see if the HarnessQualifier property is set.
        /// </summary>
        internal bool IsSetHarnessQualifier() => this.HarnessQualifier != null;
    }
}
