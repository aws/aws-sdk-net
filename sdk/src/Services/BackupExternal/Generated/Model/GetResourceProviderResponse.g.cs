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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// This is the response object from the GetResourceProvider operation.
    /// </summary>
    public partial class GetResourceProviderResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AgentComplianceStatus. The compliance status of the resource
        /// provider's agent version.
        /// </summary>
        public ResourceProviderAgentComplianceStatus AgentComplianceStatus { get; set; }

        /// <summary>
        /// Checks to see if the AgentComplianceStatus property is set.
        /// </summary>
        internal bool IsSetAgentComplianceStatus() => this.AgentComplianceStatus != null;

        /// <summary>
        /// Gets and sets the property AgentUpgradeStatus. The status of the resource provider's
        /// agent upgrade.
        /// </summary>
        public ResourceProviderAgentUpgradeStatus AgentUpgradeStatus { get; set; }

        /// <summary>
        /// Checks to see if the AgentUpgradeStatus property is set.
        /// </summary>
        internal bool IsSetAgentUpgradeStatus() => this.AgentUpgradeStatus != null;

        /// <summary>
        /// Gets and sets the property AgentUpgradeStatusMessage. The message describing the status
        /// of the resource provider's agent upgrade.
        /// </summary>
        public string AgentUpgradeStatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the AgentUpgradeStatusMessage property is set.
        /// </summary>
        internal bool IsSetAgentUpgradeStatusMessage() => this.AgentUpgradeStatusMessage != null;

        /// <summary>
        /// Gets and sets the property AgentVersionCurrent. The current version of the resource
        /// provider's agent.
        /// </summary>
        public string AgentVersionCurrent { get; set; }

        /// <summary>
        /// Checks to see if the AgentVersionCurrent property is set.
        /// </summary>
        internal bool IsSetAgentVersionCurrent() => this.AgentVersionCurrent != null;

        /// <summary>
        /// Gets and sets the property AgentVersionLatest. The latest version of the agent available
        /// for the resource provider.
        /// </summary>
        public string AgentVersionLatest { get; set; }

        /// <summary>
        /// Checks to see if the AgentVersionLatest property is set.
        /// </summary>
        internal bool IsSetAgentVersionLatest() => this.AgentVersionLatest != null;

        /// <summary>
        /// Gets and sets the property ApplianceArn. The Amazon Resource Name (ARN) of the appliance.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string ApplianceArn { get; set; }

        /// <summary>
        /// Checks to see if the ApplianceArn property is set.
        /// </summary>
        internal bool IsSetApplianceArn() => this.ApplianceArn != null;

        /// <summary>
        /// Gets and sets the property Arn. The Amazon Resource Name (ARN) of the resource provider.
        /// </summary>
        [AWSProperty(Required = true, Max = 256)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property AutoDeleteNotFoundTargetsAfterDays. The number of days
        /// after which resource targets with a status of `NOT_FOUND` are automatically deleted.
        /// </summary>
        public int? AutoDeleteNotFoundTargetsAfterDays { get; set; }

        /// <summary>
        /// Checks to see if the AutoDeleteNotFoundTargetsAfterDays property is set.
        /// </summary>
        internal bool IsSetAutoDeleteNotFoundTargetsAfterDays() => this.AutoDeleteNotFoundTargetsAfterDays.HasValue;

        /// <summary>
        /// Gets and sets the property CreatedAt. The date and time that the resource provider
        /// was created.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property LastSyncCompletedAt. The date and time that the resource
        /// provider's most recent synchronization completed.
        /// </summary>
        public DateTime? LastSyncCompletedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastSyncCompletedAt property is set.
        /// </summary>
        internal bool IsSetLastSyncCompletedAt() => this.LastSyncCompletedAt.HasValue;

        /// <summary>
        /// Gets and sets the property LastSyncStartedAt. The date and time that the resource
        /// provider's most recent synchronization started.
        /// </summary>
        public DateTime? LastSyncStartedAt { get; set; }

        /// <summary>
        /// Checks to see if the LastSyncStartedAt property is set.
        /// </summary>
        internal bool IsSetLastSyncStartedAt() => this.LastSyncStartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Name. The name of the resource provider.
        /// </summary>
        [AWSProperty(Min = 0, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProviderConfiguration. The configuration of the resource
        /// provider.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceProviderConfiguration ProviderConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfiguration property is set.
        /// </summary>
        internal bool IsSetProviderConfiguration() => this.ProviderConfiguration != null;

        /// <summary>
        /// Gets and sets the property ProviderMetadata. The metadata describing the resource
        /// provider.
        /// </summary>
        public ResourceProviderMetadata ProviderMetadata { get; set; }

        /// <summary>
        /// Checks to see if the ProviderMetadata property is set.
        /// </summary>
        internal bool IsSetProviderMetadata() => this.ProviderMetadata != null;

        /// <summary>
        /// Gets and sets the property ProviderType. The type of resource provider.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceProviderType ProviderType { get; set; }

        /// <summary>
        /// Checks to see if the ProviderType property is set.
        /// </summary>
        internal bool IsSetProviderType() => this.ProviderType != null;

        /// <summary>
        /// Gets and sets the property SecretConfigurationArn. The Amazon Resource Name (ARN)
        /// of the AWS Secrets Manager secret used to access the resource provider.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string SecretConfigurationArn { get; set; }

        /// <summary>
        /// Checks to see if the SecretConfigurationArn property is set.
        /// </summary>
        internal bool IsSetSecretConfigurationArn() => this.SecretConfigurationArn != null;

        /// <summary>
        /// Gets and sets the property Status. The status of the resource provider.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceProviderStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property StatusMessage. The message describing the status of the
        /// resource provider.
        /// </summary>
        public string StatusMessage { get; set; }

        /// <summary>
        /// Checks to see if the StatusMessage property is set.
        /// </summary>
        internal bool IsSetStatusMessage() => this.StatusMessage != null;

        /// <summary>
        /// Gets and sets the property TargetConfiguration. The default backup configurations
        /// for the resource provider's resource targets, by target type.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceTargetConfigurations TargetConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the TargetConfiguration property is set.
        /// </summary>
        internal bool IsSetTargetConfiguration() => this.TargetConfiguration != null;

        /// <summary>
        /// Gets and sets the property TargetTagKeysToSync. The tag keys whose values are synchronized
        /// from external resources to their resource targets.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> TargetTagKeysToSync { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the TargetTagKeysToSync property is set.
        /// </summary>
        internal bool IsSetTargetTagKeysToSync() => this.TargetTagKeysToSync != null && (this.TargetTagKeysToSync.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TargetTagsOnCreate. The tags to apply when the resource
        /// provider's resource targets are created.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public Dictionary<string, string> TargetTagsOnCreate { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the TargetTagsOnCreate property is set.
        /// </summary>
        internal bool IsSetTargetTagsOnCreate() => this.TargetTagsOnCreate != null && (this.TargetTagsOnCreate.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. The date and time that the resource provider
        /// was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
