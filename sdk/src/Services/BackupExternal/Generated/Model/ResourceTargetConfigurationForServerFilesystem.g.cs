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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// The backup configuration for a server filesystem.
    /// </summary>
    public partial class ResourceTargetConfigurationForServerFilesystem
    {
        /// <summary>
        /// Gets and sets the property BackupConsistency.
        /// </summary>
        public ServerFilesystemBackupConsistency BackupConsistency { get; set; }

        /// <summary>
        /// Checks to see if the BackupConsistency property is set.
        /// </summary>
        internal bool IsSetBackupConsistency() => this.BackupConsistency != null;

        /// <summary>
        /// Gets and sets the property PostBackupScript.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public ServerFilesystemPostBackupScript PostBackupScript { get; set; }

        /// <summary>
        /// Checks to see if the PostBackupScript property is set.
        /// </summary>
        internal bool IsSetPostBackupScript() => this.PostBackupScript != null;

        /// <summary>
        /// Gets and sets the property PreBackupScript.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public ServerFilesystemPreBackupScript PreBackupScript { get; set; }

        /// <summary>
        /// Checks to see if the PreBackupScript property is set.
        /// </summary>
        internal bool IsSetPreBackupScript() => this.PreBackupScript != null;
    }
}
