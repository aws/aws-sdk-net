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
    /// Container for the parameters to the CreatePolicyEngine operation. Creates a new policy
    /// engine within the AgentCore Policy system. A policy engine is a collection of policies
    /// that evaluates and authorizes agent tool calls. When associated with Gateways (each
    /// Gateway can be associated with at most one policy engine, but multiple Gateways can
    /// be associated with the same engine), the policy engine intercepts all agent requests
    /// and determines whether to allow or deny each action based on the defined policies.
    /// This is an asynchronous operation. Use the <a href="https://docs.aws.amazon.com/bedrock-agentcore-control/latest/APIReference/API_GetPolicyEngine.html">GetPolicyEngine</a>
    /// operation to poll the <c>status</c> field to track completion.
    /// </summary>
    public partial class CreatePolicyEngineRequest : AmazonBedrockAgentCoreControlRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If you retry a request with the same client token, the service returns
        /// the same response without creating a duplicate policy engine.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 33, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A human-readable description of the policy engine's purpose and scope (1-4,096 characters).
        /// This helps administrators understand the policy engine's role in the overall governance
        /// strategy. Document which Gateway this engine will be associated with, what types of
        /// tools or workflows it governs, and the team or service responsible for maintaining
        /// it. Clear descriptions are essential when managing multiple policy engines across
        /// different services or environments.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 4096)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EncryptionKeyArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the KMS key used to encrypt the policy engine data.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string EncryptionKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionKeyArn property is set.
        /// </summary>
        internal bool IsSetEncryptionKeyArn() => this.EncryptionKeyArn != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The customer-assigned immutable name for the policy engine. This name identifies the
        /// policy engine and cannot be changed after creation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 48)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PolicyInformationProviderConfiguration. 
        /// <para>
        /// The third-party guardrail providers to register on the policy engine, keyed by provider
        /// ID. After you register a provider, the policies in the policy engine can call its
        /// checks in a guardrails condition block (<c>when guardrails</c> or <c>unless guardrails</c>).
        /// Valid provider IDs:
        /// </para>
        ///  <dl> <dt>CheckPoint</dt> <dd> 
        /// <para>
        /// Check Point AI Guardrails
        /// </para>
        ///  </dd> <dt>Netskope</dt> <dd> 
        /// <para>
        /// Netskope AI Guardrails
        /// </para>
        ///  </dd> <dt>PromptSecurity</dt> <dd> 
        /// <para>
        /// Prompt Security
        /// </para>
        ///  </dd> <dt>Rubrik</dt> <dd> 
        /// <para>
        /// Rubrik Agent Cloud
        /// </para>
        ///  </dd> <dt>Zscaler</dt> <dd> 
        /// <para>
        /// Zscaler AI Guard
        /// </para>
        ///  </dd> </dl> 
        /// <para>
        /// For more information about each provider, see <a href="https://docs.aws.amazon.com/bedrock-agentcore/latest/devguide/policy-third-party-guardrails.html#policy-3p-supported-providers">Supported
        /// providers</a>. Amazon Bedrock Guardrails (<c>BedrockGuardrails</c>) is a built-in
        /// provider on every policy engine. You can't include it in this map.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 7)]
        public Dictionary<string, CreatePolicyInformationProviderConfiguration> PolicyInformationProviderConfiguration { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, CreatePolicyInformationProviderConfiguration>() : null;

        /// <summary>
        /// Checks to see if the PolicyInformationProviderConfiguration property is set.
        /// </summary>
        internal bool IsSetPolicyInformationProviderConfiguration() => this.PolicyInformationProviderConfiguration != null && (this.PolicyInformationProviderConfiguration.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// A map of tag keys and values to assign to an AgentCore Policy. Tags enable you to
        /// categorize your resources in different ways, for example, by purpose, owner, or environment.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
