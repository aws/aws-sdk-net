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

namespace Amazon.AmplifyGen3.Model
{
    /// <summary>
    /// Container for the parameters to the CreateEnvironment operation. Creates an environment
    /// for a Gen 3 app.
    /// </summary>
    public partial class CreateEnvironmentRequest : AmazonAmplifyGen3Request
    {
        /// <summary>
        /// Gets and sets the property AppName. 
        /// <para>
        /// The name of the app.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string AppName { get; set; }

        /// <summary>
        /// Checks to see if the AppName property is set.
        /// </summary>
        internal bool IsSetAppName() => this.AppName != null;

        /// <summary>
        /// Gets and sets the property Backend. 
        /// <para>
        /// The backend settings for the environment. You can specify this only when the app has
        /// a backend. If you omit this, the default authentication settings and the plan's default
        /// database settings are used.
        /// </para>
        /// </summary>
        public EnvironmentBackendConfigRequest Backend { get; set; }

        /// <summary>
        /// Checks to see if the Backend property is set.
        /// </summary>
        internal bool IsSetBackend() => this.Backend != null;

        /// <summary>
        /// Gets and sets the property EnvironmentName. 
        /// <para>
        /// The name of the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 40)]
        public string EnvironmentName { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentName property is set.
        /// </summary>
        internal bool IsSetEnvironmentName() => this.EnvironmentName != null;

        /// <summary>
        /// Gets and sets the property EnvironmentRoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role for the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string EnvironmentRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentRoleArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentRoleArn() => this.EnvironmentRoleArn != null;

        /// <summary>
        /// Gets and sets the property EnvironmentRolePermissionMode. 
        /// <para>
        /// The permission mode for the environment's IAM role.
        /// </para>
        /// </summary>
        public EnvironmentRolePermissionMode EnvironmentRolePermissionMode { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentRolePermissionMode property is set.
        /// </summary>
        internal bool IsSetEnvironmentRolePermissionMode() => this.EnvironmentRolePermissionMode != null;

        /// <summary>
        /// Gets and sets the property GradualRolloutConfig. 
        /// <para>
        /// The gradual rollout settings for the environment.
        /// </para>
        /// </summary>
        public GradualRolloutConfig GradualRolloutConfig { get; set; }

        /// <summary>
        /// Checks to see if the GradualRolloutConfig property is set.
        /// </summary>
        internal bool IsSetGradualRolloutConfig() => this.GradualRolloutConfig != null;

        /// <summary>
        /// Gets and sets the property NetworkConfig. 
        /// <para>
        /// The VPC network configuration for the environment.
        /// </para>
        /// </summary>
        public EnvironmentNetworkConfigRequest NetworkConfig { get; set; }

        /// <summary>
        /// Checks to see if the NetworkConfig property is set.
        /// </summary>
        internal bool IsSetNetworkConfig() => this.NetworkConfig != null;

        /// <summary>
        /// Gets and sets the property SourceConfig. 
        /// <para>
        /// The source configuration for the environment.
        /// </para>
        /// </summary>
        public EnvironmentSourceConfigRequest SourceConfig { get; set; }

        /// <summary>
        /// Checks to see if the SourceConfig property is set.
        /// </summary>
        internal bool IsSetSourceConfig() => this.SourceConfig != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to apply to the resource.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Web. 
        /// <para>
        /// The web hosting settings for the environment.
        /// </para>
        /// </summary>
        public EnvironmentWebConfigRequest Web { get; set; }

        /// <summary>
        /// Checks to see if the Web property is set.
        /// </summary>
        internal bool IsSetWeb() => this.Web != null;
    }
}
