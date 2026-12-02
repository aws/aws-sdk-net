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
    /// Container for the parameters to the ModifyDBClusterGroup operation. Modifies the settings
    /// of a DB cluster group.
    /// </summary>
    public partial class ModifyDBClusterGroupRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property AdminUserPassword. 
        /// <para>
        /// The password for the admin user that the routing endpoint uses to connect to the member
        /// DB clusters.
        /// </para>
        ///  
        /// <para>
        /// If you specify <c>AdminUserPassword</c>, you must also specify <c>AdminUsername</c>.
        /// </para>
        ///  
        /// <para>
        /// Default: None. An admin user is required when you enable routing.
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
        /// If you specify <c>AdminUsername</c>, you must also specify <c>AdminUserPassword</c>.
        /// </para>
        ///  
        /// <para>
        /// Default: None. An admin user is required when you enable routing.
        /// </para>
        /// </summary>
        public string AdminUsername { get; set; }

        /// <summary>
        /// Checks to see if the AdminUsername property is set.
        /// </summary>
        internal bool IsSetAdminUsername() => this.AdminUsername != null;

        /// <summary>
        /// Gets and sets the property ApplyImmediately. 
        /// <para>
        /// Specifies whether to apply the engine version upgrade as soon as possible, regardless
        /// of the <c>PreferredMaintenanceWindow</c> setting for the DB cluster group. If this
        /// parameter is disabled, the upgrade is applied during the next maintenance window.
        /// </para>
        ///  
        /// <para>
        /// Default: <c>false</c> 
        /// </para>
        /// </summary>
        public bool? ApplyImmediately { get; set; }

        /// <summary>
        /// Checks to see if the ApplyImmediately property is set.
        /// </summary>
        internal bool IsSetApplyImmediately() => this.ApplyImmediately.HasValue;

        /// <summary>
        /// Gets and sets the property BackupRetentionPeriod. 
        /// <para>
        /// The number of days for which automated backups of the DB cluster group are retained.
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
        /// The identifier of the DB cluster group to modify.
        /// </para>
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
        /// Specifies whether to enable or disable routing for the DB cluster group.
        /// </para>
        ///  
        /// <para>
        /// When you enable routing, you must specify <c>VpcSubnetIds</c> in <c>RoutingEndpointConfiguration</c>.
        /// </para>
        /// </summary>
        public bool? EnableRouting { get; set; }

        /// <summary>
        /// Checks to see if the EnableRouting property is set.
        /// </summary>
        internal bool IsSetEnableRouting() => this.EnableRouting.HasValue;

        /// <summary>
        /// Gets and sets the property EngineVersion. 
        /// <para>
        /// The engine version to upgrade the member DB clusters of the DB cluster group to. Until
        /// the upgrade is applied, the version is shown in the <c>PendingModifiedValues</c> of
        /// the DB cluster group.
        /// </para>
        /// </summary>
        public string EngineVersion { get; set; }

        /// <summary>
        /// Checks to see if the EngineVersion property is set.
        /// </summary>
        internal bool IsSetEngineVersion() => this.EngineVersion != null;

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
        /// Constraints: Must be at least 30 minutes. Must not overlap the preferred maintenance
        /// window of the DB cluster group or the preferred maintenance window of any member DB
        /// cluster.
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
        /// Constraints: Must be at least 30 minutes. Must not overlap the preferred backup window.
        /// </para>
        ///  
        /// <para>
        /// The maintenance window of the DB cluster group can overlap the maintenance windows
        /// of its member DB clusters.
        /// </para>
        /// </summary>
        public string PreferredMaintenanceWindow { get; set; }

        /// <summary>
        /// Checks to see if the PreferredMaintenanceWindow property is set.
        /// </summary>
        internal bool IsSetPreferredMaintenanceWindow() => this.PreferredMaintenanceWindow != null;

        /// <summary>
        /// Gets and sets the property RoutingEndpointConfiguration. 
        /// <para>
        /// The settings of the routing endpoint. Specify this parameter with <c>EnableRouting</c>
        /// set to <c>true</c>, including <c>VpcSubnetIds</c>, or to change <c>Parameters</c>
        /// while routing is enabled.
        /// </para>
        /// </summary>
        public RoutingEndpointConfiguration RoutingEndpointConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the RoutingEndpointConfiguration property is set.
        /// </summary>
        internal bool IsSetRoutingEndpointConfiguration() => this.RoutingEndpointConfiguration != null;
    }
}
