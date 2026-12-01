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
    /// The database settings that are in effect on a branch. A member is absent when its
    /// value isn't available.
    /// </summary>
    public partial class BranchDatabaseConfiguration
    {
        /// <summary>
        /// Gets and sets the property BackupRetentionDays. 
        /// <para>
        /// The number of days that automated backups are kept.
        /// </para>
        /// </summary>
        public int? BackupRetentionDays { get; set; }

        /// <summary>
        /// Checks to see if the BackupRetentionDays property is set.
        /// </summary>
        internal bool IsSetBackupRetentionDays() => this.BackupRetentionDays.HasValue;

        /// <summary>
        /// Gets and sets the property MaxBackendCapacityUnits. 
        /// <para>
        /// The maximum number of backend capacity units that the branch's database can scale
        /// to.
        /// </para>
        /// </summary>
        public int? MaxBackendCapacityUnits { get; set; }

        /// <summary>
        /// Checks to see if the MaxBackendCapacityUnits property is set.
        /// </summary>
        internal bool IsSetMaxBackendCapacityUnits() => this.MaxBackendCapacityUnits.HasValue;
    }
}
