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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Mutable source and operating-policy settings for a code environment.
    /// </summary>
    public partial class UpdateCodeConfiguration
    {
        /// <summary>
        /// Gets and sets the property EnvironmentConfiguration. Operating-policy changes. network
        /// replaces the environment's network policy; a network without allowedDomains allows
        /// no domains. Builds accepted before the change keep the domains they were accepted
        /// with. patchCreationPolicy replaces the patch creation policy. scanFrequency updates
        /// scan cadence. focusMode replaces the focus mode and applies only to findings created
        /// after the change; findings created before it are unaffected. Omitted members preserve
        /// their stored values.
        /// </summary>
        public EnvironmentConfiguration EnvironmentConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentConfiguration property is set.
        /// </summary>
        internal bool IsSetEnvironmentConfiguration() => this.EnvironmentConfiguration != null;

        /// <summary>
        /// Gets and sets the property SourceConfiguration. Source changes. s3Sources replaces
        /// the environment's S3 source, and repositorySources replaces its repository selections.
        /// </summary>
        public EnvironmentSourceConfiguration SourceConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SourceConfiguration property is set.
        /// </summary>
        internal bool IsSetSourceConfiguration() => this.SourceConfiguration != null;
    }
}
