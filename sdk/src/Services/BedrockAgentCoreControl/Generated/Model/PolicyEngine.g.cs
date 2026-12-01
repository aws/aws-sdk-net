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
    /// Represents a policy engine resource within the AgentCore Policy system. Policy engines
    /// serve as containers for grouping related policies and provide the execution context
    /// for policy evaluation and management. Each policy engine can be associated with one
    /// Gateway (one engine per Gateway), where it intercepts all agent tool calls and evaluates
    /// them against the contained policies before allowing tools to execute. The policy engine
    /// maintains the Cedar schema generated from the Gateway's tool manifest, ensuring that
    /// policies are validated against the actual tools and parameters available. Policy engines
    /// support two enforcement modes that can be configured when associating with a Gateway:
    /// log-only mode for testing (evaluates decisions without blocking) and enforce mode
    /// for production (actively allows or denies based on policy evaluation).
    /// </summary>
    public partial class PolicyEngine
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The timestamp when the policy engine was originally created. This is automatically
        /// set by the service and used for auditing and lifecycle management.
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
        /// A human-readable description of the policy engine's purpose and scope. Limited to
        /// 4,096 characters, this helps administrators understand the policy engine's role in
        /// the overall governance strategy.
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
        /// The customer-assigned immutable name for the policy engine. This human-readable identifier
        /// must be unique within the account and cannot exceed 48 characters.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 48)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property PolicyEngineArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the policy engine. This globally unique identifier
        /// can be used for cross-service references and IAM policy statements.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 75, Max = 135)]
        public string PolicyEngineArn { get; set; }

        /// <summary>
        /// Checks to see if the PolicyEngineArn property is set.
        /// </summary>
        internal bool IsSetPolicyEngineArn() => this.PolicyEngineArn != null;

        /// <summary>
        /// Gets and sets the property PolicyEngineId. 
        /// <para>
        /// The unique identifier for the policy engine. This system-generated identifier consists
        /// of the user name plus a 10-character generated suffix and serves as the primary key
        /// for policy engine operations.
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
        /// The guardrail providers registered on this policy engine, keyed by provider ID, including
        /// the built-in <c>BedrockGuardrails</c> provider.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 7)]
        public Dictionary<string, PolicyInformationProviderConfiguration> PolicyInformationProviderConfiguration { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, PolicyInformationProviderConfiguration>() : null;

        /// <summary>
        /// Checks to see if the PolicyInformationProviderConfiguration property is set.
        /// </summary>
        internal bool IsSetPolicyInformationProviderConfiguration() => this.PolicyInformationProviderConfiguration != null && (this.PolicyInformationProviderConfiguration.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current status of the policy engine.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PolicyEngineStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusReasons. 
        /// <para>
        /// Additional information about the policy engine status. This provides details about
        /// any failures or the current state of the policy engine lifecycle.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<string> StatusReasons { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the StatusReasons property is set.
        /// </summary>
        internal bool IsSetStatusReasons() => this.StatusReasons != null && (this.StatusReasons.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The timestamp when the policy engine was last modified. This tracks the most recent
        /// changes to the policy engine configuration or metadata.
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
