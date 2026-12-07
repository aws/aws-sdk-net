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
    /// Container for the parameters to the GetFlag operation. Returns one flag of a feature
    /// flag configuration profile from the Extension's local cache. For a profile with variants,
    /// the flag's rules are evaluated locally against the request context.
    /// </summary>
    public partial class GetFlagRequest : AmazonAppConfigCloudExtensionRequest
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
        /// Gets and sets the property Configuration. The name or ID of the feature flag configuration
        /// profile.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Configuration { get; set; }

        /// <summary>
        /// Checks to see if the Configuration property is set.
        /// </summary>
        internal bool IsSetConfiguration() => this.Configuration != null;

        /// <summary>
        /// Gets and sets the property Context. The request context that the flag's variant rules
        /// are evaluated against.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public Dictionary<string, string> Context { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Context property is set.
        /// </summary>
        internal bool IsSetContext() => this.Context != null && (this.Context.Count > 0 || !AWSConfigs.InitializeCollections);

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

        /// <summary>
        /// Gets and sets the property Flag. The key of the flag to return.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Flag { get; set; }

        /// <summary>
        /// Checks to see if the Flag property is set.
        /// </summary>
        internal bool IsSetFlag() => this.Flag != null;
    }
}
