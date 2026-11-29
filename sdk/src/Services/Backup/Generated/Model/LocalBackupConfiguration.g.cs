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

namespace Amazon.Backup.Model
{
    /// <summary>
    /// Specifies how Backup handles backups of resources that you register with a backup
    /// appliance. Backups of these resources are stored in the local backup vault of the
    /// appliance. By default, Backup then copies each backup to the target backup vault of
    /// the backup rule.
    /// 
    ///  
    /// <para>
    /// Retention that you set here applies only to the backup in the local backup vault.
    /// It doesn't apply to copies in other vaults. Local backup vaults don't support cold
    /// storage.
    /// </para>
    /// </summary>
    public partial class LocalBackupConfiguration
    {
        /// <summary>
        /// Gets and sets the property BackupToLocalVaultOnly. 
        /// <para>
        /// If the value is true, Backup stores backups only in the local backup vault of the
        /// appliance and doesn't copy them to the target backup vault of the backup rule. The
        /// default is false.
        /// </para>
        /// </summary>
        public bool? BackupToLocalVaultOnly { get; set; }

        /// <summary>
        /// Checks to see if the BackupToLocalVaultOnly property is set.
        /// </summary>
        internal bool IsSetBackupToLocalVaultOnly() => this.BackupToLocalVaultOnly.HasValue;

        /// <summary>
        /// Gets and sets the property DeleteAfterDays. 
        /// <para>
        /// The number of days after creation that a backup in the local backup vault is deleted.
        /// This retention period applies only to the local backup, not to its copies in other
        /// backup vaults.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public long? DeleteAfterDays { get; set; }

        /// <summary>
        /// Checks to see if the DeleteAfterDays property is set.
        /// </summary>
        internal bool IsSetDeleteAfterDays() => this.DeleteAfterDays.HasValue;

        /// <summary>
        /// Gets and sets the property DeleteAfterNextBackup. 
        /// <para>
        /// If the value is true, Backup deletes a backup in the local backup vault only when
        /// both of the following are true: a newer backup of the same resource exists in the
        /// same local backup vault, and the scheduled copy of the backup to the target backup
        /// vault has completed successfully. If <c>BackupToLocalVaultOnly</c> is true, there
        /// is no copy, so only the first condition applies. The backup is also deleted when the
        /// <c>DeleteAfterDays</c> retention period ends, whichever happens first.
        /// </para>
        ///  
        /// <para>
        /// This setting applies only to snapshot backups. Log backups follow the <c>DeleteAfterDays</c>
        /// retention period.
        /// </para>
        /// </summary>
        public bool? DeleteAfterNextBackup { get; set; }

        /// <summary>
        /// Checks to see if the DeleteAfterNextBackup property is set.
        /// </summary>
        internal bool IsSetDeleteAfterNextBackup() => this.DeleteAfterNextBackup.HasValue;
    }
}
