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
    /// The backend settings to update for an environment. If you omit a member, that setting
    /// is unchanged.
    /// </summary>
    public partial class EnvironmentUpdateBackendRequest
    {
        /// <summary>
        /// Gets and sets the property Auth. 
        /// <para>
        /// The authentication settings for the environment's backend, as a JSON document. If
        /// you omit this, the stored settings are unchanged. Specify an empty JSON object ({})
        /// to reset the settings to the defaults.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 2, Max = 32768)]
        public string Auth { get; set; }

        /// <summary>
        /// Checks to see if the Auth property is set.
        /// </summary>
        internal bool IsSetAuth() => this.Auth != null;

        /// <summary>
        /// Gets and sets the property Database. 
        /// <para>
        /// The database settings for the environment. If you omit this, the stored settings are
        /// unchanged. If you specify this, it replaces the stored settings, so a member that
        /// you omit uses the plan's default. A value above the limit of the account's plan causes
        /// the next deployment to fail, not this request, because the plan can change between
        /// the two.
        /// </para>
        /// </summary>
        public DatabaseConfigRequest Database { get; set; }

        /// <summary>
        /// Checks to see if the Database property is set.
        /// </summary>
        internal bool IsSetDatabase() => this.Database != null;

        /// <summary>
        /// Gets and sets the property DatabaseLogConfig. 
        /// <para>
        /// The delivery settings for the environment's database logs. If you omit this, the stored
        /// settings are unchanged. You can specify this only when the app has a backend, unless
        /// the request only turns off delivery destinations.
        /// </para>
        /// </summary>
        public DatabaseLogConfigRequest DatabaseLogConfig { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseLogConfig property is set.
        /// </summary>
        internal bool IsSetDatabaseLogConfig() => this.DatabaseLogConfig != null;
    }
}
