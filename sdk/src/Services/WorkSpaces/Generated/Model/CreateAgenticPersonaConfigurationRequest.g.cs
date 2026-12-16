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
    /// Container for the parameters to the CreateAgenticPersonaConfiguration operation. Creates
    /// an Amazon WorkSpaces agentic persona configuration with the specified models, connectors,
    /// contexts, and enforced policies. The name must be unique among the persona configurations
    /// in your account. <para> If the name is in use, the operation returns <c>ConflictException</c>,
    /// and its <c>ResourceId</c> identifies the existing persona configuration. If you exceed
    /// the persona or tag limit, it returns <c>ServiceQuotaExceededException</c>. </para>
    /// </summary>
    public partial class CreateAgenticPersonaConfigurationRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property AgentEnforcedPolicyId. 
        /// <para>
        /// The identifier of the agent-enforced policy to apply to WorkSpaces created with this
        /// configuration.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 13, Max = 64)]
        public string AgentEnforcedPolicyId { get; set; }

        /// <summary>
        /// Checks to see if the AgentEnforcedPolicyId property is set.
        /// </summary>
        internal bool IsSetAgentEnforcedPolicyId() => this.AgentEnforcedPolicyId != null;

        /// <summary>
        /// Gets and sets the property AgenticConnectorIds. 
        /// <para>
        /// The identifiers of the connectors to add to WorkSpaces created with this configuration.
        /// The connectors must be activated for your account.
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
        /// The identifiers of the contexts to add to WorkSpaces created with this configuration.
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
        /// The management mode of WorkSpaces that you create with this persona configuration.
        /// The management mode specifies who manages the agent. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>AMAZON_MANAGED</c> – WorkSpaces applies the configuration's models, connectors,
        /// contexts, and policies to the WorkSpace, and routes the agent's model requests through
        /// the WorkSpaces gateway.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SELF_MANAGED</c> – You manage how the agent is configured and used, and users
        /// sign in with the methods that you allow. WorkSpaces stores the configuration but doesn't
        /// apply any of it or use the WorkSpaces gateway. WorkSpaces that you create with this
        /// configuration don't enforce its WorkSpace-enforced or agent-enforced policies.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you don't specify a management mode, the persona configuration is <c>AMAZON_MANAGED</c>.
        /// </para>
        ///  
        /// <para>
        /// You can't change the management mode after you create the configuration.
        /// </para>
        /// </summary>
        public AgenticManagementMode AgenticManagementMode { get; set; }

        /// <summary>
        /// Checks to see if the AgenticManagementMode property is set.
        /// </summary>
        internal bool IsSetAgenticManagementMode() => this.AgenticManagementMode != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure that the operation
        /// completes no more than one time. If this token matches a previous request with the
        /// same parameters, the service returns the result of that request and doesn't create
        /// another persona configuration.
        /// </para>
        ///  
        /// <para>
        /// If you reuse the token with different parameters, the operation returns <c>ValidationException</c>.
        /// If you deleted the persona configuration created with this token, the operation returns
        /// <c>ResourceNotFoundException</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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
        /// Gets and sets the property ModelIds. 
        /// <para>
        /// The identifiers of the models that WorkSpaces created with this configuration can
        /// use. Specify 1–25 models. The models must be on your account's model list.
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
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to add to the persona configuration.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property WorkspaceEnforcedPolicyId. 
        /// <para>
        /// The identifier of the WorkSpace-enforced policy to apply to WorkSpaces created with
        /// this configuration.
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
