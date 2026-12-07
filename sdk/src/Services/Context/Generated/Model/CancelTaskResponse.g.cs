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
    /// This is the response object from the CancelTask operation.
    /// </summary>
    public partial class CancelTaskResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context's ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the task.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the task was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the task, as given to StartTask.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the task. Pass it as <c>taskId</c> to GetTask or CancelTask.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property InputConfiguration. 
        /// <para>
        /// A summary of the input that the task was started with. Each document is returned as
        /// its name, size, and content type, not its content, and each ontology is returned as
        /// its ARN and, if set, its version.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TaskInputConfigurationSummary InputConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the InputConfiguration property is set.
        /// </summary>
        internal bool IsSetInputConfiguration() => this.InputConfiguration != null;

        /// <summary>
        /// Gets and sets the property Outputs. 
        /// <para>
        /// What the task created, in creation order. Set when it finishes.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<TaskOutput> Outputs { get; set; } = AWSConfigs.InitializeCollections ? new List<TaskOutput>() : null;

        /// <summary>
        /// Checks to see if the Outputs property is set.
        /// </summary>
        internal bool IsSetOutputs() => this.Outputs != null && (this.Outputs.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Statistics. 
        /// <para>
        /// Counts of the documents that the task analyzed and the change sets that it created.
        /// The counts are final once the task is <c>COMPLETED</c>, <c>FAILED</c>, or <c>CANCELLED</c>.
        /// </para>
        /// </summary>
        public TaskStatistics Statistics { get; set; }

        /// <summary>
        /// Checks to see if the Statistics property is set.
        /// </summary>
        internal bool IsSetStatistics() => this.Statistics != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the task. A task moves from <c>PENDING</c> to <c>IN_PROGRESS</c> and
        /// ends <c>COMPLETED</c>, <c>FAILED</c>, or <c>CANCELLED</c>. After CancelTask, it is
        /// <c>CANCELLING</c> until it stops.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TaskStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusMessage. 
        /// <para>
        /// The reason the task failed. Present only when status is FAILED.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 2048)]
        public string StatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the StatusMessage property is set.
        /// </summary>
        internal bool IsSetStatusMessage() => this.StatusMessage != null;

        /// <summary>
        /// Gets and sets the property StatusReasonCode. 
        /// <para>
        /// The code for why the task failed. Present only when <c>status</c> is <c>FAILED</c>.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>GRAPH_NOT_ACTIVE</c> - The agent context was deleted, or was not yet available,
        /// while the task ran.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ONTOLOGY_INVALID</c> - An ontology is missing, has no loadable source, or its
        /// source is unsafe or too large.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ONTOLOGY_IMPORT_UNAVAILABLE</c> - An ontology couldn't be imported because of
        /// a temporary problem. Start a new task.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ONTOLOGY_ALREADY_IMPORTED</c> - This ontology version is already imported into
        /// the agent context.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public TaskStatusReasonCode StatusReasonCode { get; set; }

        /// <summary>
        /// Checks to see if the StatusReasonCode property is set.
        /// </summary>
        internal bool IsSetStatusReasonCode() => this.StatusReasonCode != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of the task. It is set by the <c>inputConfiguration</c> member that the task
        /// was started with: <c>IMPORT_DATA_DICTIONARY</c>, <c>IMPORT_VERIFIED_QUERIES</c>, or
        /// <c>IMPORT_ONTOLOGY</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public TaskType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the task was last updated, such as when its status changed.
        /// Equal to <c>createdAt</c> until the task first changes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
