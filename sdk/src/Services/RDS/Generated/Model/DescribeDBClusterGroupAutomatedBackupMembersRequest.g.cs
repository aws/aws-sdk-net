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
    /// Container for the parameters to the DescribeDBClusterGroupAutomatedBackupMembers operation.
    /// Returns the DB clusters that were members of a DB cluster group at a specified point
    /// in time, from the automated backups of the DB cluster group, and the time interval
    /// during which each DB cluster was a member. Use this operation to find the DB clusters
    /// that you can restore to that point in time. <para> You must specify <c>RestoreToTime</c>,
    /// and either <c>DBClusterGroupIdentifier</c> or <c>DBClusterGroupResourceId</c>. </para>
    /// </summary>
    public partial class DescribeDBClusterGroupAutomatedBackupMembersRequest : AmazonRDSRequest
    {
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
        /// The resource ID of the DB cluster group. Use the resource ID for a DB cluster group
        /// that was deleted.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DBClusterGroupResourceId { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupResourceId property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupResourceId() => this.DBClusterGroupResourceId != null;

        /// <summary>
        /// Gets and sets the property DBClusterResourceId. 
        /// <para>
        /// The resource ID of a DB cluster. If you specify it, Amazon RDS returns only the backup
        /// members for that DB cluster.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string DBClusterResourceId { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterResourceId property is set.
        /// </summary>
        internal bool IsSetDBClusterResourceId() => this.DBClusterResourceId != null;

        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// An optional pagination token provided by a previous <c>DescribeDBClusterGroupAutomatedBackupMembers</c>
        /// request. If this parameter is specified, the response includes only records beyond
        /// the marker, up to the value specified by <c>MaxRecords</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 340)]
        public string Marker { get; set; }

        /// <summary>
        /// Checks to see if the Marker property is set.
        /// </summary>
        internal bool IsSetMarker() => this.Marker != null;

        /// <summary>
        /// Gets and sets the property MaxRecords. 
        /// <para>
        /// The maximum number of records to include in the response. If more records exist than
        /// the specified <c>MaxRecords</c> value, the response includes a pagination token called
        /// a marker that you can use to retrieve the remaining results.
        /// </para>
        ///  
        /// <para>
        /// Default: If you don't specify this parameter, the response includes up to 100 records.
        /// </para>
        ///  
        /// <para>
        /// Constraints: Minimum 20, maximum 100.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 100)]
        public int? MaxRecords { get; set; }

        /// <summary>
        /// Checks to see if the MaxRecords property is set.
        /// </summary>
        internal bool IsSetMaxRecords() => this.MaxRecords.HasValue;

        /// <summary>
        /// Gets and sets the property RestoreToTime. 
        /// <para>
        /// The point in time for which to list the member DB clusters, in Universal Coordinated
        /// Time (UTC). Amazon RDS returns the DB clusters that were members of the DB cluster
        /// group at that time.
        /// </para>
        ///  
        /// <para>
        /// This parameter is required.
        /// </para>
        ///  
        /// <para>
        /// Constraints: Must be within the restore window of the automated backups of the DB
        /// cluster group.
        /// </para>
        /// </summary>
        public DateTime? RestoreToTime { get; set; }

        /// <summary>
        /// Checks to see if the RestoreToTime property is set.
        /// </summary>
        internal bool IsSetRestoreToTime() => this.RestoreToTime.HasValue;
    }
}
