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
    /// The build settings for a Gen 3 app.
    /// </summary>
    public partial class AppBuildConfig
    {
        /// <summary>
        /// Gets and sets the property BuildCommand. 
        /// <para>
        /// The command that builds the application.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string BuildCommand { get; set; }

        /// <summary>
        /// Checks to see if the BuildCommand property is set.
        /// </summary>
        internal bool IsSetBuildCommand() => this.BuildCommand != null;

        /// <summary>
        /// Gets and sets the property InstallCommand. 
        /// <para>
        /// The command that installs dependencies during the build.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1024)]
        public string InstallCommand { get; set; }

        /// <summary>
        /// Checks to see if the InstallCommand property is set.
        /// </summary>
        internal bool IsSetInstallCommand() => this.InstallCommand != null;

        /// <summary>
        /// Gets and sets the property OutputDirectory. 
        /// <para>
        /// The directory that contains the build output to deploy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string OutputDirectory { get; set; }

        /// <summary>
        /// Checks to see if the OutputDirectory property is set.
        /// </summary>
        internal bool IsSetOutputDirectory() => this.OutputDirectory != null;

        /// <summary>
        /// Gets and sets the property RootDirectory. 
        /// <para>
        /// The directory in the repository that contains the application source.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string RootDirectory { get; set; }

        /// <summary>
        /// Checks to see if the RootDirectory property is set.
        /// </summary>
        internal bool IsSetRootDirectory() => this.RootDirectory != null;
    }
}
