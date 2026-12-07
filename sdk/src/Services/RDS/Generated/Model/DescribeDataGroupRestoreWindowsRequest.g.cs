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
    /// Container for the parameters to the DescribeDataGroupRestoreWindows operation. Returns
    /// the times to which you can restore a data group. <para> Specify <c>DataGroupIdentifier</c>
    /// to return the restore windows of a data group. To return only the restore window that
    /// contains a specific time, also specify <c>RestoreToTime</c>. Or specify <c>DBClusterAutomatedBackupsArn</c>
    /// and <c>RestoreToTime</c> to return the data groups that an automated backup contains
    /// at that time. </para>
    /// </summary>
    public partial class DescribeDataGroupRestoreWindowsRequest : AmazonRDSRequest
    {
        /// <summary>
        /// Gets and sets the property DBClusterAutomatedBackupsArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the automated backup of the DB cluster to return
        /// data group restore windows for.
        /// </para>
        ///  
        /// <para>
        /// If you specify this parameter, you must also specify <c>RestoreToTime</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string DBClusterAutomatedBackupsArn { get; set; }

        /// <summary>
        /// Checks to see if the DBClusterAutomatedBackupsArn property is set.
        /// </summary>
        internal bool IsSetDBClusterAutomatedBackupsArn() => this.DBClusterAutomatedBackupsArn != null;

        /// <summary>
        /// Gets and sets the property DataGroupIdentifier. 
        /// <para>
        /// The data group to return restore windows for. You can specify:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The data group identifier.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The data group ARN.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string DataGroupIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DataGroupIdentifier property is set.
        /// </summary>
        internal bool IsSetDataGroupIdentifier() => this.DataGroupIdentifier != null;

        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// An optional pagination token provided by a previous <c>DescribeDataGroupRestoreWindows</c>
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
        /// Default: 100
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
        /// Gets and sets the property RestoreToTime. 
        /// <para>
        /// The time to return restore windows for, in Universal Coordinated Time (UTC).
        /// </para>
        ///  
        /// <para>
        /// If you specify <c>DataGroupIdentifier</c>, Amazon RDS returns the restore window of
        /// the data group that contains this time. If you specify <c>DBClusterAutomatedBackupsArn</c>,
        /// Amazon RDS returns the data groups that the automated backup contains at this time.
        /// </para>
        ///  
        /// <para>
        /// Required if you specify <c>DBClusterAutomatedBackupsArn</c>.
        /// </para>
        /// </summary>
        public DateTime? RestoreToTime { get; set; }

        /// <summary>
        /// Checks to see if the RestoreToTime property is set.
        /// </summary>
        internal bool IsSetRestoreToTime() => this.RestoreToTime.HasValue;
    }
}
