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
    /// The web hosting settings to update for an environment.
    /// </summary>
    public partial class EnvironmentUpdateWebConfigRequest
    {
        /// <summary>
        /// Gets and sets the property AccessLogConfig. 
        /// <para>
        /// The access log delivery settings.
        /// </para>
        /// </summary>
        public AccessLogConfigRequest AccessLogConfig { get; set; }

        /// <summary>
        /// Checks to see if the AccessLogConfig property is set.
        /// </summary>
        internal bool IsSetAccessLogConfig() => this.AccessLogConfig != null;

        /// <summary>
        /// Gets and sets the property EnvironmentAliasConfig. 
        /// <para>
        /// The alias routing settings for the environment.
        /// </para>
        /// </summary>
        public EnvironmentAliasConfig EnvironmentAliasConfig { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentAliasConfig property is set.
        /// </summary>
        internal bool IsSetEnvironmentAliasConfig() => this.EnvironmentAliasConfig != null;

        /// <summary>
        /// Gets and sets the property SkewProtectionConfig. 
        /// <para>
        /// The version skew protection settings.
        /// </para>
        /// </summary>
        public SkewProtectionConfig SkewProtectionConfig { get; set; }

        /// <summary>
        /// Checks to see if the SkewProtectionConfig property is set.
        /// </summary>
        internal bool IsSetSkewProtectionConfig() => this.SkewProtectionConfig != null;
    }
}
