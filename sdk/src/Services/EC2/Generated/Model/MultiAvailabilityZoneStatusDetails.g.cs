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

namespace Amazon.EC2.Model
{
    /// <summary>
    /// The status information related to a Multi-Availability Zone volume.
    /// </summary>
    public partial class MultiAvailabilityZoneStatusDetails
    {
        /// <summary>
        /// Gets and sets the property CatchupProgress. 
        /// <para>
        /// When <c>replicationDataState</c> is <c>catching-up</c>, the data that was written
        /// to the active replica while the volume was out-of-sync is being replicated to the
        /// standby replica. This value is the percentage of that data that has been replicated,
        /// from 0 to 100.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public int? CatchupProgress { get; set; }

        /// <summary>
        /// Checks to see if the CatchupProgress property is set.
        /// </summary>
        internal bool IsSetCatchupProgress() => this.CatchupProgress.HasValue;

        /// <summary>
        /// Gets and sets the property CatchupTotalBytes. 
        /// <para>
        /// When <c>replicationDataState</c> is <c>catching-up</c>, the total number of bytes
        /// that were written to the active replica while the volume was out-of-sync and must
        /// be replicated to the standby replica. This value does not change during the catch-up.
        /// Use <c>catchupProgress</c> to monitor how much has been replicated.
        /// </para>
        /// </summary>
        public long? CatchupTotalBytes { get; set; }

        /// <summary>
        /// Checks to see if the CatchupTotalBytes property is set.
        /// </summary>
        internal bool IsSetCatchupTotalBytes() => this.CatchupTotalBytes.HasValue;

        /// <summary>
        /// Gets and sets the property FailoverReadiness. 
        /// <para>
        /// The readiness of the volume to fail over to its standby Availability Zone. Failover
        /// readiness reflects both the health of the standby Availability Zone infrastructure
        /// and the data replication state. This value is based on the most recent metric view
        /// and might not reflect the real-time state. If you need to fail over, call <c>FailoverVolumes</c>,
        /// which performs a real-time readiness check.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ready</c>: The volume can fail over to its standby Availability Zone.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>not-ready</c>: The volume cannot fail over at this time.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>insufficient-data</c>: There is not enough data to determine failover readiness.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public FailoverReadiness FailoverReadiness { get; set; }

        /// <summary>
        /// Checks to see if the FailoverReadiness property is set.
        /// </summary>
        internal bool IsSetFailoverReadiness() => this.FailoverReadiness != null;

        /// <summary>
        /// Gets and sets the property ReplicationDataState. 
        /// <para>
        /// The state of data replication between the active and standby replicas of the volume.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>in-sync</c>: The standby replica maintains the same data as the active replica.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>catching-up</c>: Replication has resumed and is catching up on data that was written
        /// to the active replica while the volume was out-of-sync.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>out-of-sync</c>: Replication has stopped and the volume was out-of-sync.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>insufficient-data</c>: There is not enough data to determine the replication data
        /// state.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public ReplicationDataState ReplicationDataState { get; set; }

        /// <summary>
        /// Checks to see if the ReplicationDataState property is set.
        /// </summary>
        internal bool IsSetReplicationDataState() => this.ReplicationDataState != null;
    }
}
