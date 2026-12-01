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
    /// Container for the parameters to the StartTask operation. Starts a task that imports
    /// a data dictionary, verified queries, or ontologies into an agent context. The task
    /// runs asynchronously and records the changes it makes as change sets. GetTask returns
    /// its status.
    /// </summary>
    public partial class StartTaskRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessControlConfig. 
        /// <para>
        /// Who can see the content that the task adds to the agent context. AWS Context supports
        /// only one entry: <c>ALLOW</c> with <c>principalId</c> <c>*</c>, so that every reader
        /// of the agent context can see it. If you omit it or send no entries, AWS Context uses
        /// that entry. If you name any other principal, include a <c>DENY</c> entry, or send
        /// more than one entry, the request fails with <c>ValidationException</c>, and no task
        /// is started.
        /// </para>
        /// </summary>
        public AccessControlConfig AccessControlConfig { get; set; }

        /// <summary>
        /// Checks to see if the AccessControlConfig property is set.
        /// </summary>
        internal bool IsSetAccessControlConfig() => this.AccessControlConfig != null;

        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context, as an ID or ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the request completes
        /// no more than one time. The token is scoped to your account and the agent context.
        /// If you reuse a token on the same agent context with different parameters, the request
        /// fails with <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the task. Up to 1,024 characters, with no control characters.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property InputConfiguration. 
        /// <para>
        /// What the task imports. Set exactly one member. The member that you set determines
        /// the task's <c>type</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TaskInputConfiguration InputConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the InputConfiguration property is set.
        /// </summary>
        internal bool IsSetInputConfiguration() => this.InputConfiguration != null;
    }
}
