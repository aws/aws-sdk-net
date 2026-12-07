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
    /// Container for the parameters to the CreateDeployment operation. Creates a deployment
    /// for an environment of a Gen 3 app.
    /// </summary>
    public partial class CreateDeploymentRequest : AmazonAmplifyGen3Request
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
        /// Gets and sets the property BranchArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the branch to deploy to. This applies only to an
        /// app with a backend. The branch must belong to the same app and environment. In the
        /// Production environment, it must be the production branch. If you omit this, Amplify
        /// chooses the branch and creates it if it doesn't exist.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string BranchArn { get; set; }

        /// <summary>
        /// Checks to see if the BranchArn property is set.
        /// </summary>
        internal bool IsSetBranchArn() => this.BranchArn != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the deployment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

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
        /// Gets and sets the property PublishableKeyAction. 
        /// <para>
        /// Specifies what the deployment does with the branch's publishable key, for an app with
        /// a backend. CREATE_NEW creates a new key that this deployment and later deployments
        /// use. The previous key stays active until you revoke it with RevokeApiKey. REUSE, the
        /// default, uses the branch's current key.
        /// </para>
        /// </summary>
        public PublishableKeyAction PublishableKeyAction { get; set; }

        /// <summary>
        /// Checks to see if the PublishableKeyAction property is set.
        /// </summary>
        internal bool IsSetPublishableKeyAction() => this.PublishableKeyAction != null;

        /// <summary>
        /// Gets and sets the property SourceConfig. 
        /// <para>
        /// The source to deploy.
        /// </para>
        /// </summary>
        public DeploymentSourceConfigRequest SourceConfig { get; set; }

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
    }
}
