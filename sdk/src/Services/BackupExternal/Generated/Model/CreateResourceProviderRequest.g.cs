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
    /// Container for the parameters to the CreateResourceProvider operation. Creates a resource
    /// provider on the specified appliance with configuration for the provider and its resource
    /// targets.
    /// </summary>
    public partial class CreateResourceProviderRequest : AmazonBackupExternalRequest
    {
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
        /// Gets and sets the property AutoDeleteNotFoundTargetsAfterDays. The number of days
        /// after which resource targets with a status of `NOT_FOUND` are automatically deleted.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? AutoDeleteNotFoundTargetsAfterDays { get; set; }

        /// <summary>
        /// Checks to see if the AutoDeleteNotFoundTargetsAfterDays property is set.
        /// </summary>
        internal bool IsSetAutoDeleteNotFoundTargetsAfterDays() => this.AutoDeleteNotFoundTargetsAfterDays.HasValue;

        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier that you
        /// provide to ensure that the request is idempotent.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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
        /// Gets and sets the property Tags. The tags to associate with the resource provider.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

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
    }
}
