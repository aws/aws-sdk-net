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
    /// Contains the details of a DB cluster group snapshot, including its type, status, and
    /// the snapshots of its member DB clusters.
    /// </summary>
    public partial class DBClusterGroupSnapshot
    {
        /// <summary>
        /// Gets and sets the property AdminUsername. 
        /// <para>
        /// The name of the admin user of the DB cluster group when the snapshot was taken.
        /// </para>
        /// </summary>
        public string AdminUsername { get; set; }

        /// <summary>
        /// Checks to see if the AdminUsername property is set.
        /// </summary>
        internal bool IsSetAdminUsername() => this.AdminUsername != null;

        /// <summary>
        /// Gets and sets the property BackupRetentionPeriod. 
        /// <para>
        /// The backup retention period of the DB cluster group when the snapshot was taken.
        /// </para>
        /// </summary>
        public int? BackupRetentionPeriod { get; set; }

        /// <summary>
        /// Checks to see if the BackupRetentionPeriod property is set.
        /// </summary>
        internal bool IsSetBackupRetentionPeriod() => this.BackupRetentionPeriod.HasValue;

        /// <summary>
        /// Gets and sets the property DBClusterGroupIdentifier. 
        /// <para>
        /// The identifier of the DB cluster group that the snapshot was created from.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string DBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupIdentifier() => this.DBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupMemberSnapshots. 
        /// <para>
        /// The snapshots of the member DB clusters.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<DBClusterGroupMemberSnapshot> DBClusterGroupMemberSnapshots { get; set; } = AWSConfigs.InitializeCollections ? new List<DBClusterGroupMemberSnapshot>() : null;

        /// <summary>
        /// Checks to see if the DBClusterGroupMemberSnapshots property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupMemberSnapshots() => this.DBClusterGroupMemberSnapshots != null && (this.DBClusterGroupMemberSnapshots.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DBClusterGroupResourceId. 
        /// <para>
        /// The resource ID of the DB cluster group that the snapshot was created from.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DBClusterGroupResourceId { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupResourceId property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupResourceId() => this.DBClusterGroupResourceId != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupSnapshotArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) for the DB cluster group snapshot.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterGroupSnapshotArn { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupSnapshotArn property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupSnapshotArn() => this.DBClusterGroupSnapshotArn != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupSnapshotIdentifier. 
        /// <para>
        /// The identifier of the DB cluster group snapshot.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterGroupSnapshotIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupSnapshotIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupSnapshotIdentifier() => this.DBClusterGroupSnapshotIdentifier != null;

        /// <summary>
        /// Gets and sets the property Engine. 
        /// <para>
        /// The database engine of the DB cluster group that the snapshot was created from.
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
        /// The preferred backup window of the DB cluster group when the snapshot was taken.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string PreferredBackupWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredBackupWindow property is set.
        /// </summary>
        internal bool IsSetPreferredBackupWindow() => this.PreferredBackupWindow != null;

        /// <summary>
        /// Gets and sets the property SnapshotCreateTime. 
        /// <para>
        /// The time when the snapshot was taken, in Universal Coordinated Time (UTC).
        /// </para>
        /// </summary>
        public DateTime? SnapshotCreateTime { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotCreateTime property is set.
        /// </summary>
        internal bool IsSetSnapshotCreateTime() => this.SnapshotCreateTime.HasValue;

        /// <summary>
        /// Gets and sets the property SnapshotDatabaseTime. 
        /// <para>
        /// The point in time that the data in the snapshot reflects, in Universal Coordinated
        /// Time (UTC).
        /// </para>
        /// </summary>
        public DateTime? SnapshotDatabaseTime { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotDatabaseTime property is set.
        /// </summary>
        internal bool IsSetSnapshotDatabaseTime() => this.SnapshotDatabaseTime.HasValue;

        /// <summary>
        /// Gets and sets the property SnapshotType. 
        /// <para>
        /// The type of the DB cluster group snapshot.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>manual</c> - You created the snapshot.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>automated</c> - Amazon RDS created the snapshot as an automated backup.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>awsbackup</c> - Amazon Web Services Backup created the snapshot.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DBClusterGroupSnapshotType SnapshotType { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotType property is set.
        /// </summary>
        internal bool IsSetSnapshotType() => this.SnapshotType != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the DB cluster group snapshot.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>creating</c> - Amazon RDS is creating the snapshot.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>available</c> - The snapshot is ready to use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>deleting</c> - Amazon RDS is deleting the snapshot.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>failed</c> - Amazon RDS couldn't create the snapshot.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DBClusterGroupSnapshotStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TagList. 
        /// <para>
        /// The tags assigned to the DB cluster group snapshot.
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
