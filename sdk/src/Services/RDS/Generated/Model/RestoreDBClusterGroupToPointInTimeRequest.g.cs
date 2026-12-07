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
    /// Container for the parameters to the RestoreDBClusterGroupToPointInTime operation.
    /// Restores a DB cluster group to a specified point in time. Amazon RDS creates a new
    /// DB cluster group and a new DB cluster for each DB cluster that was a member of the
    /// source DB cluster group at that time. The source DB cluster group is not affected.
    /// The restored DB clusters have no DB instances. Add DB instances to them with <c>CreateDBInstance</c>.
    /// </summary>
    public partial class RestoreDBClusterGroupToPointInTimeRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property AdminUserPassword. 
        /// <para>
        /// The password for the admin user. If you specify this parameter without <c>AdminUsername</c>,
        /// it changes the password of the admin user that the restored DB cluster group inherits
        /// from the source.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string AdminUserPassword { get; set; }

        /// <summary>
        /// Checks to see if the AdminUserPassword property is set.
        /// </summary>
        internal bool IsSetAdminUserPassword() => this.AdminUserPassword != null;

        /// <summary>
        /// Gets and sets the property AdminUsername. 
        /// <para>
        /// The name of the admin user that the routing endpoint uses to connect to the member
        /// DB clusters.
        /// </para>
        ///  
        /// <para>
        /// You can specify this parameter only when the source has no admin user. Otherwise,
        /// the restored DB cluster group uses the admin user of the source.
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
        /// The number of days for which automated backups of the restored DB cluster group are
        /// retained.
        /// </para>
        ///  
        /// <para>
        /// Default: The backup retention period of the source DB cluster group.
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must be a value from 1 to 35. Can't be greater than the backup retention
        /// period of any member DB cluster.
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
        /// Specifies whether to copy all tags from the DB cluster group to snapshots of the DB
        /// cluster group. The default is not to copy them.
        /// </para>
        /// </summary>
        public bool? CopyTagsToSnapshot { get; set; }

        /// <summary>
        /// Checks to see if the CopyTagsToSnapshot property is set.
        /// </summary>
        internal bool IsSetCopyTagsToSnapshot() => this.CopyTagsToSnapshot.HasValue;

        /// <summary>
        /// Gets and sets the property DBClusterGroupIdentifier. 
        /// <para>
        /// The identifier for the new DB cluster group. This parameter is stored as a lowercase
        /// string.
        /// </para>
        ///  
        /// <para>
        /// Constraints:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Must contain from 1 to 63 letters, numbers, or hyphens.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// First character must be a letter.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Can't end with a hyphen or contain two consecutive hyphens.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Must be unique for all DB cluster groups owned by your Amazon Web Services account
        /// in the current Amazon Web Services Region.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string DBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupIdentifier() => this.DBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DeletionProtection. 
        /// <para>
        /// Specifies whether the DB cluster group has deletion protection enabled. You can't
        /// delete the DB cluster group when deletion protection is enabled. By default, deletion
        /// protection isn't enabled.
        /// </para>
        /// </summary>
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// Checks to see if the DeletionProtection property is set.
        /// </summary>
        internal bool IsSetDeletionProtection() => this.DeletionProtection.HasValue;

        /// <summary>
        /// Gets and sets the property EnableRouting. 
        /// <para>
        /// Specifies whether to enable routing for the DB cluster group. When routing is enabled,
        /// Amazon RDS creates a routing endpoint that applications connect to instead of connecting
        /// to each member DB cluster.
        /// </para>
        ///  
        /// <para>
        /// When you enable routing, you must specify <c>VpcSubnetIds</c> in <c>RoutingEndpointConfiguration</c>,
        /// and you must specify <c>AdminUsername</c> and <c>AdminUserPassword</c>.
        /// </para>
        ///  
        /// <para>
        /// Default: <c>false</c>, even when routing is enabled on the source DB cluster group.
        /// </para>
        /// </summary>
        public bool? EnableRouting { get; set; }

        /// <summary>
        /// Checks to see if the EnableRouting property is set.
        /// </summary>
        internal bool IsSetEnableRouting() => this.EnableRouting.HasValue;

        /// <summary>
        /// Gets and sets the property MemberClusterOverrides. 
        /// <para>
        /// A list of per-DB cluster settings that override <c>MemberClusterProvisioningConfiguration</c>
        /// for specific source DB clusters.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<MemberClusterOverride> MemberClusterOverrides { get; set; } = AWSConfigs.InitializeCollections ? new List<MemberClusterOverride>() : null;

        /// <summary>
        /// Checks to see if the MemberClusterOverrides property is set.
        /// </summary>
        internal bool IsSetMemberClusterOverrides() => this.MemberClusterOverrides != null && (this.MemberClusterOverrides.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property MemberClusterProvisioningConfiguration. 
        /// <para>
        /// The settings to use for every DB cluster that Amazon RDS creates in the restored DB
        /// cluster group. To use different settings for specific DB clusters, use <c>MemberClusterOverrides</c>.
        /// </para>
        /// </summary>
        public MemberClusterProvisioningConfiguration MemberClusterProvisioningConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MemberClusterProvisioningConfiguration property is set.
        /// </summary>
        internal bool IsSetMemberClusterProvisioningConfiguration() => this.MemberClusterProvisioningConfiguration != null;

        /// <summary>
        /// Gets and sets the property PreferredBackupWindow. 
        /// <para>
        /// The daily time range during which automated backups are created for the DB cluster
        /// group, in Universal Coordinated Time (UTC).
        /// </para>
        ///  
        /// <para>
        /// Format: <c>hh24:mi-hh24:mi</c> 
        /// </para>
        ///  
        /// <para>
        /// Default: The preferred backup window of the source DB cluster group.
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must be at least 30 minutes. Must not overlap the preferred maintenance
        /// window of the DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string PreferredBackupWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredBackupWindow property is set.
        /// </summary>
        internal bool IsSetPreferredBackupWindow() => this.PreferredBackupWindow != null;

        /// <summary>
        /// Gets and sets the property PreferredMaintenanceWindow. 
        /// <para>
        /// The weekly time range during which system maintenance can occur for the DB cluster
        /// group, in Universal Coordinated Time (UTC).
        /// </para>
        ///  
        /// <para>
        /// Format: <c>ddd:hh24:mi-ddd:hh24:mi</c> 
        /// </para>
        ///  
        /// <para>
        /// Valid Days: Mon, Tue, Wed, Thu, Fri, Sat, Sun.
        /// </para>
        ///  
        /// <para>
        /// Default: The preferred maintenance window of the source DB cluster group.
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must be at least 30 minutes. Must not overlap the preferred backup window.
        /// </para>
        ///  
        /// <para>
        /// The maintenance window of the DB cluster group can overlap the maintenance windows
        /// of its member DB clusters.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string PreferredMaintenanceWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredMaintenanceWindow property is set.
        /// </summary>
        internal bool IsSetPreferredMaintenanceWindow() => this.PreferredMaintenanceWindow != null;

        /// <summary>
        /// Gets and sets the property RestoreToTime. 
        /// <para>
        /// The date and time to restore the DB cluster group to, in Universal Coordinated Time
        /// (UTC).
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must be within the restore window of the source DB cluster group. Can't
        /// be specified if <c>UseLatestRestorableTime</c> is enabled.
        /// </para>
        /// </summary>
        public DateTime? RestoreToTime { get; set; }

        /// <summary>
        /// Checks to see if the RestoreToTime property is set.
        /// </summary>
        internal bool IsSetRestoreToTime() => this.RestoreToTime.HasValue;

        /// <summary>
        /// Gets and sets the property RoutingEndpointConfiguration. 
        /// <para>
        /// The settings of the routing endpoint. Specify this parameter only when <c>EnableRouting</c>
        /// is <c>true</c>, and include <c>VpcSubnetIds</c>.
        /// </para>
        /// </summary>
        public RoutingEndpointConfiguration RoutingEndpointConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the RoutingEndpointConfiguration property is set.
        /// </summary>
        internal bool IsSetRoutingEndpointConfiguration() => this.RoutingEndpointConfiguration != null;

        /// <summary>
        /// Gets and sets the property SourceDBClusterGroupIdentifier. 
        /// <para>
        /// The identifier of the source DB cluster group. Specify either <c>SourceDBClusterGroupIdentifier</c>
        /// or <c>SourceDBClusterGroupResourceId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string SourceDBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the SourceDBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetSourceDBClusterGroupIdentifier() => this.SourceDBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property SourceDBClusterGroupResourceId. 
        /// <para>
        /// The resource ID of the source DB cluster group. Use the resource ID to restore from
        /// the retained automated backups of a deleted DB cluster group. Specify either <c>SourceDBClusterGroupIdentifier</c>
        /// or <c>SourceDBClusterGroupResourceId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string SourceDBClusterGroupResourceId { get; set; }

        /// <summary>
        /// Checks to see if the SourceDBClusterGroupResourceId property is set.
        /// </summary>
        internal bool IsSetSourceDBClusterGroupResourceId() => this.SourceDBClusterGroupResourceId != null;

        /// <summary>
        /// Gets and sets the property TagSpecifications. 
        /// <para>
        /// Tags to assign to resources associated with the DB cluster group.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TagSpecification> TagSpecifications { get; set; } = AWSConfigs.InitializeCollections ? new List<TagSpecification>() : null;

        /// <summary>
        /// Checks to see if the TagSpecifications property is set.
        /// </summary>
        internal bool IsSetTagSpecifications() => this.TagSpecifications != null && (this.TagSpecifications.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to assign to the restored DB cluster group.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UseLatestRestorableTime. 
        /// <para>
        /// Specifies whether to restore the DB cluster group to the latest restorable backup
        /// time. Can't be specified if <c>RestoreToTime</c> is specified.
        /// </para>
        /// </summary>
        public bool? UseLatestRestorableTime { get; set; }

        /// <summary>
        /// Checks to see if the UseLatestRestorableTime property is set.
        /// </summary>
        internal bool IsSetUseLatestRestorableTime() => this.UseLatestRestorableTime.HasValue;
    }
}
