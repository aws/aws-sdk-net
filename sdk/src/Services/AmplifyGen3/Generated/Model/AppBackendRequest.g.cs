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
    /// The backend settings for an app. To add a backend with the default settings, specify
    /// an empty structure.
    /// </summary>
    public partial class AppBackendRequest
    {
        /// <summary>
        /// Gets and sets the property MigrationsDirectory. 
        /// <para>
        /// The directory that contains the migration files, relative to the root of the source.
        /// The default is migrations. Specify an empty string to reset to the default.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string MigrationsDirectory { get; set; }

        /// <summary>
        /// Checks to see if the MigrationsDirectory property is set.
        /// </summary>
        internal bool IsSetMigrationsDirectory() => this.MigrationsDirectory != null;
    }
}
