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
    /// Describes a DB cluster group, including its settings, status, member DB clusters,
    /// and routing endpoint.
    /// 
    ///  
    /// <para>
    /// This data type is used as a response element in the <c>CreateDBClusterGroup</c>, <c>DeleteDBClusterGroup</c>,
    /// <c>DescribeDBClusterGroups</c>, <c>ModifyDBClusterGroup</c>, <c>RestoreDBClusterGroupFromSnapshot</c>,
    /// and <c>RestoreDBClusterGroupToPointInTime</c> actions.
    /// </para>
    /// </summary>
    public partial class DBClusterGroup
    {
        /// <summary>
        /// Gets and sets the property AdminUsername. 
        /// <para>
        /// The name of the admin user that the routing endpoint uses to connect to the member
        /// DB clusters.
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
        /// The number of days for which automated backups of the DB cluster group are retained.
        /// </para>
        /// </summary>
        public int? BackupRetentionPeriod { get; set; }

        /// <summary>
        /// Checks to see if the BackupRetentionPeriod property is set.
        /// </summary>
        internal bool IsSetBackupRetentionPeriod() => this.BackupRetentionPeriod.HasValue;

        /// <summary>
        /// Gets and sets the property CopyTagsToSnapshot. 
        /// <para>
        /// Specifies whether tags are copied from the DB cluster group to snapshots of the DB
        /// cluster group.
        /// </para>
        /// </summary>
        public bool? CopyTagsToSnapshot { get; set; }

        /// <summary>
        /// Checks to see if the CopyTagsToSnapshot property is set.
        /// </summary>
        internal bool IsSetCopyTagsToSnapshot() => this.CopyTagsToSnapshot.HasValue;

        /// <summary>
        /// Gets and sets the property DBClusterGroupArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) for the DB cluster group.
        /// </para>
        /// </summary>
        public string DBClusterGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupArn property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupArn() => this.DBClusterGroupArn != null;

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
        /// Gets and sets the property DBClusterGroupMembers. 
        /// <para>
        /// The DB clusters that are members of the DB cluster group.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<DBClusterGroupMember> DBClusterGroupMembers { get; set; } = AWSConfigs.InitializeCollections ? new List<DBClusterGroupMember>() : null;

        /// <summary>
        /// Checks to see if the DBClusterGroupMembers property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupMembers() => this.DBClusterGroupMembers != null && (this.DBClusterGroupMembers.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DBClusterGroupResourceId. 
        /// <para>
        /// The Amazon Web Services Region-unique, immutable identifier for the DB cluster group.
        /// </para>
        /// </summary>
        public string DBClusterGroupResourceId { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupResourceId property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupResourceId() => this.DBClusterGroupResourceId != null;

        /// <summary>
        /// Gets and sets the property DeletionProtection. 
        /// <para>
        /// Specifies whether the DB cluster group has deletion protection enabled. You can't
        /// delete the DB cluster group when deletion protection is enabled.
        /// </para>
        /// </summary>
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// Checks to see if the DeletionProtection property is set.
        /// </summary>
        internal bool IsSetDeletionProtection() => this.DeletionProtection.HasValue;

        /// <summary>
        /// Gets and sets the property EarliestRestorableTime. 
        /// <para>
        /// The earliest time to which the DB cluster group can be restored with point-in-time
        /// restore.
        /// </para>
        /// </summary>
        public DateTime? EarliestRestorableTime { get; set; }

        /// <summary>
        /// Checks to see if the EarliestRestorableTime property is set.
        /// </summary>
        internal bool IsSetEarliestRestorableTime() => this.EarliestRestorableTime.HasValue;

        /// <summary>
        /// Gets and sets the property Engine. 
        /// <para>
        /// The database engine used by the DB cluster group.
        /// </para>
        /// </summary>
        public string Engine { get; set; }

        /// <summary>
        /// Checks to see if the Engine property is set.
        /// </summary>
        internal bool IsSetEngine() => this.Engine != null;

        /// <summary>
        /// Gets and sets the property LatestRestorableTime. 
        /// <para>
        /// The latest time to which the DB cluster group can be restored with point-in-time restore.
        /// </para>
        /// </summary>
        public DateTime? LatestRestorableTime { get; set; }

        /// <summary>
        /// Checks to see if the LatestRestorableTime property is set.
        /// </summary>
        internal bool IsSetLatestRestorableTime() => this.LatestRestorableTime.HasValue;

        /// <summary>
        /// Gets and sets the property MaxEngineVersion. 
        /// <para>
        /// The highest engine version among the member DB clusters of the DB cluster group.
        /// </para>
        /// </summary>
        public string MaxEngineVersion { get; set; }

        /// <summary>
        /// Checks to see if the MaxEngineVersion property is set.
        /// </summary>
        internal bool IsSetMaxEngineVersion() => this.MaxEngineVersion != null;

        /// <summary>
        /// Gets and sets the property MinEngineVersion. 
        /// <para>
        /// The lowest engine version among the member DB clusters of the DB cluster group.
        /// </para>
        /// </summary>
        public string MinEngineVersion { get; set; }

        /// <summary>
        /// Checks to see if the MinEngineVersion property is set.
        /// </summary>
        internal bool IsSetMinEngineVersion() => this.MinEngineVersion != null;

        /// <summary>
        /// Gets and sets the property PendingModifiedValues. 
        /// <para>
        /// Changes to the DB cluster group that are pending.
        /// </para>
        /// </summary>
        public DBClusterGroupPendingModifiedValues PendingModifiedValues { get; set; }

        /// <summary>
        /// Checks to see if the PendingModifiedValues property is set.
        /// </summary>
        internal bool IsSetPendingModifiedValues() => this.PendingModifiedValues != null;

        /// <summary>
        /// Gets and sets the property PreferredBackupWindow. 
        /// <para>
        /// The daily time range during which automated backups are created, in Universal Coordinated
        /// Time (UTC).
        /// </para>
        /// </summary>
        public string PreferredBackupWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredBackupWindow property is set.
        /// </summary>
        internal bool IsSetPreferredBackupWindow() => this.PreferredBackupWindow != null;

        /// <summary>
        /// Gets and sets the property PreferredMaintenanceWindow. 
        /// <para>
        /// The weekly time range during which system maintenance can occur, in Universal Coordinated
        /// Time (UTC).
        /// </para>
        /// </summary>
        public string PreferredMaintenanceWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredMaintenanceWindow property is set.
        /// </summary>
        internal bool IsSetPreferredMaintenanceWindow() => this.PreferredMaintenanceWindow != null;

        /// <summary>
        /// Gets and sets the property RoutingEnabled. 
        /// <para>
        /// Specifies whether routing is enabled for the DB cluster group.
        /// </para>
        /// </summary>
        public bool? RoutingEnabled { get; set; }

        /// <summary>
        /// Checks to see if the RoutingEnabled property is set.
        /// </summary>
        internal bool IsSetRoutingEnabled() => this.RoutingEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property RoutingEndpointConfigurationInfo. 
        /// <para>
        /// The details of the routing endpoint of the DB cluster group. This element is returned
        /// only when routing is enabled.
        /// </para>
        /// </summary>
        public RoutingEndpointConfigurationInfo RoutingEndpointConfigurationInfo { get; set; }

        /// <summary>
        /// Checks to see if the RoutingEndpointConfigurationInfo property is set.
        /// </summary>
        internal bool IsSetRoutingEndpointConfigurationInfo() => this.RoutingEndpointConfigurationInfo != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the DB cluster group.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>creating</c> - Amazon RDS is creating the DB cluster group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>available</c> - The DB cluster group is ready to use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>modifying</c> - Amazon RDS is applying a change to the DB cluster group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>upgrading</c> - Amazon RDS is upgrading the DB cluster group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>deleting</c> - Amazon RDS is deleting the DB cluster group.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>incompatible-restore</c> - Amazon RDS couldn't restore the DB cluster group.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DBClusterGroupStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TagList. 
        /// <para>
        /// The tags assigned to the DB cluster group.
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
