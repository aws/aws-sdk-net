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

namespace Amazon.RDS.Model
{
    /// <summary>
    /// Contains the details of the automated backups of a DB cluster group, including the
    /// restore window, retention period, and status.
    /// </summary>
    public partial class DBClusterGroupAutomatedBackup
    {
        /// <summary>
        /// Gets and sets the property BackupRetentionPeriod. 
        /// <para>
        /// The number of days for which the automated backups are retained.
        /// </para>
        /// </summary>
        public int? BackupRetentionPeriod { get; set; }

        /// <summary>
        /// Checks to see if the BackupRetentionPeriod property is set.
        /// </summary>
        internal bool IsSetBackupRetentionPeriod() => this.BackupRetentionPeriod.HasValue;

        /// <summary>
        /// Gets and sets the property DBClusterGroupArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) for the DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupArn property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupArn() => this.DBClusterGroupArn != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupAutomatedBackupArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) for the automated backups of the DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterGroupAutomatedBackupArn { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupAutomatedBackupArn property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupAutomatedBackupArn() => this.DBClusterGroupAutomatedBackupArn != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupCreateTime. 
        /// <para>
        /// The time when the DB cluster group was created, in Universal Coordinated Time (UTC).
        /// </para>
        /// </summary>
        public DateTime? DBClusterGroupCreateTime { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupCreateTime property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupCreateTime() => this.DBClusterGroupCreateTime.HasValue;

        /// <summary>
        /// Gets and sets the property DBClusterGroupIdentifier. 
        /// <para>
        /// The identifier of the DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string DBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupIdentifier() => this.DBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupResourceId. 
        /// <para>
        /// The resource ID of the DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DBClusterGroupResourceId { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupResourceId property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupResourceId() => this.DBClusterGroupResourceId != null;

        /// <summary>
        /// Gets and sets the property Engine. 
        /// <para>
        /// The database engine used by the DB cluster group.
        /// </para>
        /// </summary>
        public DBClusterGroupEngine Engine { get; set; }

        /// <summary>
        /// Checks to see if the Engine property is set.
        /// </summary>
        internal bool IsSetEngine() => this.Engine != null;

        /// <summary>
        /// Gets and sets the property PreferredBackupWindow. 
        /// <para>
        /// The daily time range during which automated backups are created, in Universal Coordinated
        /// Time (UTC).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string PreferredBackupWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredBackupWindow property is set.
        /// </summary>
        internal bool IsSetPreferredBackupWindow() => this.PreferredBackupWindow != null;

        /// <summary>
        /// Gets and sets the property Region. 
        /// <para>
        /// The Amazon Web Services Region of the automated backups.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string Region { get; set; }

        /// <summary>
        /// Checks to see if the Region property is set.
        /// </summary>
        internal bool IsSetRegion() => this.Region != null;

        /// <summary>
        /// Gets and sets the property RestoreWindow. 
        /// <para>
        /// The earliest and latest times to which you can restore the DB cluster group from these
        /// automated backups.
        /// </para>
        /// </summary>
        public RestoreWindow RestoreWindow { get; set; }

        /// <summary>
        /// Checks to see if the RestoreWindow property is set.
        /// </summary>
        internal bool IsSetRestoreWindow() => this.RestoreWindow != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the automated backups.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>creating</c> - Amazon RDS is creating the automated backups.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>active</c> - Amazon RDS is backing up the DB cluster group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>retained</c> - The DB cluster group was deleted and Amazon RDS kept its automated
        /// backups.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>deleting</c> - Amazon RDS is deleting the automated backups.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// The status is <c>retained</c> for the automated backups of a deleted DB cluster group.
        /// </para>
        /// </summary>
        public DBClusterGroupAutomatedBackupStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TagList. 
        /// <para>
        /// The tags assigned to the automated backups of the DB cluster group.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> TagList { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the TagList property is set.
        /// </summary>
        internal bool IsSetTagList() => this.TagList != null && (this.TagList.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
