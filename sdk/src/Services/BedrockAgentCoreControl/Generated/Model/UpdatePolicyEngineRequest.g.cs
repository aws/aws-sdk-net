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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// Container for the parameters to the UpdatePolicyEngine operation. Updates an existing
    /// policy engine within the AgentCore Policy system. This operation allows modification
    /// of the policy engine description while maintaining its identity. This is an asynchronous
    /// operation. Use the <c>GetPolicyEngine</c> operation to poll the <c>status</c> field
    /// to track completion.
    /// </summary>
    public partial class UpdatePolicyEngineRequest : AmazonBedrockAgentCoreControlRequest
    {
        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The new description for the policy engine.
        /// </para>
        /// </summary>
        public UpdatedDescription Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property PolicyEngineId. 
        /// <para>
        /// The unique identifier of the policy engine to be updated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 59)]
        public string PolicyEngineId { get; set; }

        /// <summary>
        /// Checks to see if the PolicyEngineId property is set.
        /// </summary>
        internal bool IsSetPolicyEngineId() => this.PolicyEngineId != null;

        /// <summary>
        /// Gets and sets the property PolicyInformationProviderConfiguration. 
        /// <para>
        /// Specifies the changes to make to the third-party guardrail providers registered on
        /// the policy engine, keyed by provider ID. Only the providers and fields that you include
        /// change. For each provider ID, do one of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// To register the provider or change its configuration, set the <c>providerConfiguration</c>
        /// field of the entry.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To remove the provider from the policy engine, send an empty object as the entry.
        /// You can't remove a provider while a policy in the policy engine depends on it.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Valid provider IDs are <c>CheckPoint</c>, <c>Netskope</c>, <c>PromptSecurity</c>,
        /// <c>Rubrik</c>, and <c>Zscaler</c>. You can't include the built-in <c>BedrockGuardrails</c>
        /// provider in this map.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 7)]
        public Dictionary<string, UpdatedPolicyInformationProviderConfiguration> PolicyInformationProviderConfiguration { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, UpdatedPolicyInformationProviderConfiguration>() : null;

        /// <summary>
        /// Checks to see if the PolicyInformationProviderConfiguration property is set.
        /// </summary>
        internal bool IsSetPolicyInformationProviderConfiguration() => this.PolicyInformationProviderConfiguration != null && (this.PolicyInformationProviderConfiguration.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
