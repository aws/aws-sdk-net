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

namespace Amazon.AppConfigCloudExtension.Model
{
    /// <summary>
    /// Container for the parameters to the GetConfiguration operation. Returns the latest
    /// deployed configuration for an application, environment, and configuration profile,
    /// served from the Extension's local cache. The Extension keeps the cache current by
    /// polling AWS AppConfig in the background, so repeated calls don't call AWS AppConfig.
    /// </summary>
    public partial class GetConfigurationRequest : AmazonAppConfigCloudExtensionRequest
    {
        /// <summary>
        /// Gets and sets the property Application. The name or ID of the AWS AppConfig application.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Application { get; set; }

        /// <summary>
        /// Checks to see if the Application property is set.
        /// </summary>
        internal bool IsSetApplication() => this.Application != null;

        /// <summary>
        /// Gets and sets the property Configuration. The name or ID of the AWS AppConfig configuration
        /// profile.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Configuration { get; set; }

        /// <summary>
        /// Checks to see if the Configuration property is set.
        /// </summary>
        internal bool IsSetConfiguration() => this.Configuration != null;

        /// <summary>
        /// Gets and sets the property Environment. The name or ID of the AWS AppConfig environment
        /// the configuration is deployed to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;
    }
}
