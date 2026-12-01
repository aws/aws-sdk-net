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
    /// The settings for one of the environments that Amplify creates with an app.
    /// </summary>
    public partial class DefaultEnvironmentConfiguration
    {
        /// <summary>
        /// Gets and sets the property Backend. 
        /// <para>
        /// The backend settings for the environment. You can specify this only when the app has
        /// a backend.
        /// </para>
        /// </summary>
        public EnvironmentBackendConfigRequest Backend { get; set; }

        /// <summary>
        /// Checks to see if the Backend property is set.
        /// </summary>
        internal bool IsSetBackend() => this.Backend != null;

        /// <summary>
        /// Gets and sets the property EnvironmentNetworkConfig. 
        /// <para>
        /// The VPC network configuration for the environment's build and server-side rendering
        /// compute.
        /// </para>
        /// </summary>
        public EnvironmentNetworkConfigRequest EnvironmentNetworkConfig { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentNetworkConfig property is set.
        /// </summary>
        internal bool IsSetEnvironmentNetworkConfig() => this.EnvironmentNetworkConfig != null;

        /// <summary>
        /// Gets and sets the property EnvironmentPermissionsConfig. 
        /// <para>
        /// The IAM role settings for the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EnvironmentPermissionsConfigRequest EnvironmentPermissionsConfig { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentPermissionsConfig property is set.
        /// </summary>
        internal bool IsSetEnvironmentPermissionsConfig() => this.EnvironmentPermissionsConfig != null;

        /// <summary>
        /// Gets and sets the property EnvironmentType. 
        /// <para>
        /// The type of the environment that these settings apply to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AppEnvironmentType EnvironmentType { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentType property is set.
        /// </summary>
        internal bool IsSetEnvironmentType() => this.EnvironmentType != null;
    }
}
