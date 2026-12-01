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
    /// The backend settings for an app, with defaults applied.
    /// </summary>
    public partial class AppBackend
    {
        /// <summary>
        /// Gets and sets the property DatabaseUsage. 
        /// <para>
        /// The usage of the backend's databases. Absent when the usage can't be read.
        /// </para>
        /// </summary>
        public BackendDatabaseUsage DatabaseUsage { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseUsage property is set.
        /// </summary>
        internal bool IsSetDatabaseUsage() => this.DatabaseUsage != null;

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

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the app's backend. The backend is created asynchronously, so wait until
        /// the status is READY before you deploy. Absent when the status can't be read. An absent
        /// status doesn't indicate a failure.
        /// </para>
        /// </summary>
        public BackendStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
