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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Describes an agentic persona configuration, which is a template of models, connectors,
    /// contexts, and enforced policies. When you create a WorkSpace with a persona configuration,
    /// the WorkSpace receives a copy of its settings.
    /// </summary>
    public partial class AgenticPersonaConfiguration
    {
        /// <summary>
        /// Gets and sets the property AgentEnforcedPolicyId. 
        /// <para>
        /// The identifier of the agent-enforced policy.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 13, Max = 64)]
        public string AgentEnforcedPolicyId { get; set; }

        /// <summary>
        /// Checks to see if the AgentEnforcedPolicyId property is set.
        /// </summary>
        internal bool IsSetAgentEnforcedPolicyId() => this.AgentEnforcedPolicyId != null;

        /// <summary>
        /// Gets and sets the property AgentRuntimeId. 
        /// <para>
        /// The identifier of the agent runtime.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 8, Max = 64)]
        public string AgentRuntimeId { get; set; }

        /// <summary>
        /// Checks to see if the AgentRuntimeId property is set.
        /// </summary>
        internal bool IsSetAgentRuntimeId() => this.AgentRuntimeId != null;

        /// <summary>
        /// Gets and sets the property AgenticConnectorIds. 
        /// <para>
        /// The identifiers of the connectors.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 25)]
        public List<string> AgenticConnectorIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AgenticConnectorIds property is set.
        /// </summary>
        internal bool IsSetAgenticConnectorIds() => this.AgenticConnectorIds != null && (this.AgenticConnectorIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AgenticContextIds. 
        /// <para>
        /// The identifiers of the contexts.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<string> AgenticContextIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AgenticContextIds property is set.
        /// </summary>
        internal bool IsSetAgenticContextIds() => this.AgenticContextIds != null && (this.AgenticContextIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AgenticManagementMode. 
        /// <para>
        /// The management mode of the persona configuration: <c>AMAZON_MANAGED</c> or <c>SELF_MANAGED</c>.
        /// For what each value means, see <c>CreateAgenticPersonaConfiguration</c>.
        /// </para>
        /// </summary>
        public AgenticManagementMode AgenticManagementMode { get; set; }

        /// <summary>
        /// Checks to see if the AgenticManagementMode property is set.
        /// </summary>
        internal bool IsSetAgenticManagementMode() => this.AgenticManagementMode != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The time when the persona configuration was created.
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
        /// The description of the persona configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the persona configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 14, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property ModelIds. 
        /// <para>
        /// The identifiers of the models.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 25)]
        public List<string> ModelIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the ModelIds property is set.
        /// </summary>
        internal bool IsSetModelIds() => this.ModelIds != null && (this.ModelIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the persona configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property WorkspaceEnforcedPolicyId. 
        /// <para>
        /// The identifier of the WorkSpace-enforced policy.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 13, Max = 64)]
        public string WorkspaceEnforcedPolicyId { get; set; }

        /// <summary>
        /// Checks to see if the WorkspaceEnforcedPolicyId property is set.
        /// </summary>
        internal bool IsSetWorkspaceEnforcedPolicyId() => this.WorkspaceEnforcedPolicyId != null;
    }
}
