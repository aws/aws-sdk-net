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
    /// The backend settings that a deployment captured when it was created.
    /// </summary>
    public partial class DeploymentBackend
    {
        /// <summary>
        /// Gets and sets the property Auth. 
        /// <para>
        /// The authentication settings that the deployment sent to its branch, as a JSON document,
        /// whether or not the deployment succeeded.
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
        /// The database settings that the deployment sent to its branch, whether or not the deployment
        /// succeeded.
        /// </para>
        /// </summary>
        public DatabaseConfig Database { get; set; }

        /// <summary>
        /// Checks to see if the Database property is set.
        /// </summary>
        internal bool IsSetDatabase() => this.Database != null;

        /// <summary>
        /// Gets and sets the property MigrationsDirectory. 
        /// <para>
        /// The directory that contains the migration files, relative to the root of the source.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string MigrationsDirectory { get; set; }

        /// <summary>
        /// Checks to see if the MigrationsDirectory property is set.
        /// </summary>
        internal bool IsSetMigrationsDirectory() => this.MigrationsDirectory != null;
    }
}
