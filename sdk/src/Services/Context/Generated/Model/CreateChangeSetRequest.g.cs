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
    /// Container for the parameters to the CreateChangeSet operation. Proposes a change to
    /// an agent context, as ChangeSetOperation items (the same items that ListChangeSetOperations
    /// returns), each setting one of <c>put</c>, <c>update</c>, or <c>delete</c>.
    /// </summary>
    public partial class CreateChangeSetRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AccessControlConfig. 
        /// <para>
        /// Who can read the nodes that this change set writes. AWS Context refuses it on a change
        /// set that only deletes. If you omit it, every reader of the agent context can read
        /// a node that the change creates, and every other node keeps its access control. If
        /// you specify it, it replaces the access control of every node that the change set writes,
        /// and an absent or empty <c>accessControlList</c> lets nobody read them.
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
        /// The agent context to change, by its ID or ARN.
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
        /// A unique, case-sensitive identifier that you provide to make the request idempotent.
        /// A retry with the same token returns the same change set.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Operations. 
        /// <para>
        /// The operations to write, each a <c>ChangeSetOperation</c>, from 1 to 1,000. If the
        /// list is empty or names the same entity twice, the request fails with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 1000)]
        public List<ChangeSetOperation> Operations { get; set; } = AWSConfigs.InitializeCollections ? new List<ChangeSetOperation>() : null;

        /// <summary>
        /// Checks to see if the Operations property is set.
        /// </summary>
        internal bool IsSetOperations() => this.Operations != null && (this.Operations.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
