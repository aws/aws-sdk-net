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
    /// The backup configuration for an Oracle database.
    /// </summary>
    public partial class ResourceTargetConfigurationForOracledbDatabase
    {
        /// <summary>
        /// Gets and sets the property BackupChannelCount. The number of backup channels to use
        /// for the Oracle database.
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public int? BackupChannelCount { get; set; }

        /// <summary>
        /// Checks to see if the BackupChannelCount property is set.
        /// </summary>
        internal bool IsSetBackupChannelCount() => this.BackupChannelCount.HasValue;

        /// <summary>
        /// Gets and sets the property BackupNodeHostName. Hostname of the node to use as the
        /// backup leader.
        /// </summary>
        [AWSProperty(Min = 1, Max = 253)]
        public string BackupNodeHostName { get; set; }

        /// <summary>
        /// Checks to see if the BackupNodeHostName property is set.
        /// </summary>
        internal bool IsSetBackupNodeHostName() => this.BackupNodeHostName != null;

        /// <summary>
        /// Gets and sets the property FullBackupAfterDays. A required threshold, in days, that
        /// decides whether a backup job takes a full or an incremental backup. When an on-demand
        /// or scheduled backup job runs, the job takes a full backup if the target's most recent
        /// full backup is older than this many days; otherwise it takes an incremental backup,
        /// falling back to a full backup if an incremental is not possible.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 31)]
        public int? FullBackupAfterDays { get; set; }

        /// <summary>
        /// Checks to see if the FullBackupAfterDays property is set.
        /// </summary>
        internal bool IsSetFullBackupAfterDays() => this.FullBackupAfterDays.HasValue;

        /// <summary>
        /// Gets and sets the property FullBackupAfterScheduleExpression. An optional schedule
        /// expression that decides whether a backup job takes a full or an incremental backup.
        /// When a backup job runs, the job takes a full backup if none has been taken since the
        /// most recent point this expression matched. It is evaluated alongside `FullBackupAfterDays`;
        /// if either matches, a full backup is taken. This is not a backup schedule and does
        /// not start backup jobs. Only cron expressions are supported. Example: `cron(0 3 ? *
        /// SUN *)` for every Sunday at 03:00 UTC.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public string FullBackupAfterScheduleExpression { get; set; }

        /// <summary>
        /// Checks to see if the FullBackupAfterScheduleExpression property is set.
        /// </summary>
        internal bool IsSetFullBackupAfterScheduleExpression() => this.FullBackupAfterScheduleExpression != null;

        /// <summary>
        /// Gets and sets the property LogBackupFrequencyInMinutes. If log backup is enabled,
        /// the frequency for log backup in minutes
        /// </summary>
        [AWSProperty(Min = 15, Max = 1440)]
        public int? LogBackupFrequencyInMinutes { get; set; }

        /// <summary>
        /// Checks to see if the LogBackupFrequencyInMinutes property is set.
        /// </summary>
        internal bool IsSetLogBackupFrequencyInMinutes() => this.LogBackupFrequencyInMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property LogRetentionOnHostInHours. The log retention period for
        /// the host in hours.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? LogRetentionOnHostInHours { get; set; }

        /// <summary>
        /// Checks to see if the LogRetentionOnHostInHours property is set.
        /// </summary>
        internal bool IsSetLogRetentionOnHostInHours() => this.LogRetentionOnHostInHours.HasValue;
    }
}
