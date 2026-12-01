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
    /// Container for the parameters to the CancelTask operation. Cancels a task that is <c>PENDING</c>
    /// or <c>IN_PROGRESS</c>. The task moves to <c>CANCELLING</c>, and then to <c>CANCELLED</c>
    /// when it stops. AWS Context keeps the change sets that the task already created. Canceling
    /// a <c>CANCELLED</c> task returns it unchanged. Canceling a <c>CANCELLING</c> task returns
    /// it unchanged, unless the task's work has already stopped, in which case the cancel
    /// completes and the task is returned as <c>CANCELLED</c>. Canceling a <c>COMPLETED</c>
    /// or <c>FAILED</c> task fails with <c>ConflictException</c>.
    /// </summary>
    public partial class CancelTaskRequest : AmazonContextRequest
    {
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
        /// Gets and sets the property TaskId. 
        /// <para>
        /// The ID of the task to cancel.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string TaskId { get; set; }

        /// <summary>
        /// Checks to see if the TaskId property is set.
        /// </summary>
        internal bool IsSetTaskId() => this.TaskId != null;
    }
}
