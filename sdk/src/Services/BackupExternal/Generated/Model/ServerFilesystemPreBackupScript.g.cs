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
    /// Script to run before a backup.
    /// </summary>
    public partial class ServerFilesystemPreBackupScript
    {
        /// <summary>
        /// Gets and sets the property ContinueBackupOnScriptFailure. Specifies whether to continue
        /// the backup if the pre-backup script fails.
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? ContinueBackupOnScriptFailure { get; set; }

        /// <summary>
        /// Checks to see if the ContinueBackupOnScriptFailure property is set.
        /// </summary>
        internal bool IsSetContinueBackupOnScriptFailure() => this.ContinueBackupOnScriptFailure.HasValue;

        /// <summary>
        /// Gets and sets the property ScriptParams. The parameters to pass to the backup script.
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string ScriptParams { get; set; }

        /// <summary>
        /// Checks to see if the ScriptParams property is set.
        /// </summary>
        internal bool IsSetScriptParams() => this.ScriptParams != null;

        /// <summary>
        /// Gets and sets the property ScriptPath.
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 1, Max = 256)]
        public string ScriptPath { get; set; }

        /// <summary>
        /// Checks to see if the ScriptPath property is set.
        /// </summary>
        internal bool IsSetScriptPath() => this.ScriptPath != null;

        /// <summary>
        /// Gets and sets the property TimeoutInMinutes. The timeout for the backup script, in
        /// minutes.
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? TimeoutInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the TimeoutInMinutes property is set.
        /// </summary>
        internal bool IsSetTimeoutInMinutes() => this.TimeoutInMinutes.HasValue;
    }
}
