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
    /// Container for the parameters to the DescribeDBClusterGroupSnapshots operation. Returns
    /// information about DB cluster group snapshots.
    /// </summary>
    public partial class DescribeDBClusterGroupSnapshotsRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DBClusterGroupIdentifier. 
        /// <para>
        /// The identifier of a DB cluster group. If you specify it, Amazon RDS returns only snapshots
        /// of that DB cluster group.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string DBClusterGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupIdentifier() => this.DBClusterGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property DBClusterGroupSnapshotIdentifier. 
        /// <para>
        /// The identifier of a DB cluster group snapshot. If you specify it, Amazon RDS returns
        /// only information about that snapshot.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DBClusterGroupSnapshotIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterGroupSnapshotIdentifier property is set.
        /// </summary>
        internal bool IsSetDBClusterGroupSnapshotIdentifier() => this.DBClusterGroupSnapshotIdentifier != null;

        /// <summary>
        /// Gets and sets the property Filters. 
        /// <para>
        /// A filter that specifies one or more DB cluster group snapshots to describe.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Filter> Filters { get; set; } = AWSConfigs.InitializeCollections ? new List<Filter>() : null;

        /// <summary>
        /// Checks to see if the Filters property is set.
        /// </summary>
        internal bool IsSetFilters() => this.Filters != null && (this.Filters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// An optional pagination token provided by a previous <c>DescribeDBClusterGroupSnapshots</c>
        /// request. If this parameter is specified, the response includes only records beyond
        /// the marker, up to the value specified by <c>MaxRecords</c>.
        /// </para>
        /// </summary>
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
        public int? MaxRecords { get; set; }

        /// <summary>
        /// Checks to see if the MaxRecords property is set.
        /// </summary>
        internal bool IsSetMaxRecords() => this.MaxRecords.HasValue;

        /// <summary>
        /// Gets and sets the property SnapshotType. 
        /// <para>
        /// The type of DB cluster group snapshots to return.
        /// </para>
        ///  
        /// <para>
        /// Valid Values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>manual</c> - Snapshots that you created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>automated</c> - Snapshots that Amazon RDS created as automated backups.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>awsbackup</c> - Snapshots that Amazon Web Services Backup created.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DBClusterGroupSnapshotType SnapshotType { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotType property is set.
        /// </summary>
        internal bool IsSetSnapshotType() => this.SnapshotType != null;
    }
}
