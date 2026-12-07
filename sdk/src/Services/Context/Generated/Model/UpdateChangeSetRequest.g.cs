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
    /// Container for the parameters to the UpdateChangeSet operation. Drops operations from
    /// a change set that is held for curator review. Returns the updated change set.
    /// </summary>
    public partial class UpdateChangeSetRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context that the change set belongs to, by its ID or ARN. AWS Context authorizes
        /// the request on this agent context's ARN. If the change set belongs to another agent
        /// context, the request fails with <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property ChangeSetId. 
        /// <para>
        /// The change set to edit: the <c>changeSetId</c> that GetCurationProposal returns.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string ChangeSetId { get; set; }

        /// <summary>
        /// Checks to see if the ChangeSetId property is set.
        /// </summary>
        internal bool IsSetChangeSetId() => this.ChangeSetId != null;

        /// <summary>
        /// Gets and sets the property ChangeSetVersion. 
        /// <para>
        /// The change set version that you read with GetChangeSet. The edit applies only if it's
        /// still the latest version. Otherwise, the request fails with <c>ConflictException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public int? ChangeSetVersion { get; set; }

        /// <summary>
        /// Checks to see if the ChangeSetVersion property is set.
        /// </summary>
        internal bool IsSetChangeSetVersion() => this.ChangeSetVersion.HasValue;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// For 8 hours, a retry of the same request with the same token returns the change set's
        /// latest version without writing again, and the same token used for another change set
        /// or a different request returns a <c>ValidationException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property OperationsToRemove. 
        /// <para>
        /// Operations to remove, copied unchanged from <c>ListChangeSetOperations</c>. A retry
        /// must resend the same list with the same clientToken.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1000)]
        public List<ChangeSetOperation> OperationsToRemove { get; set; } = AWSConfigs.InitializeCollections ? new List<ChangeSetOperation>() : null;

        /// <summary>
        /// Checks to see if the OperationsToRemove property is set.
        /// </summary>
        internal bool IsSetOperationsToRemove() => this.OperationsToRemove != null && (this.OperationsToRemove.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
