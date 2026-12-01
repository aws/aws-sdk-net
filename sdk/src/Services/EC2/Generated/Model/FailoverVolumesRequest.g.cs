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
    /// Container for the parameters to the FailoverVolumes operation. Initiates a failover
    /// for a single Multi-Availability Zone (Multi-AZ) EBS volume, or fails over all Multi-AZ
    /// volumes that are attached to an instance and have their active replica in the instance's
    /// Availability Zone. During a failover, EBS promotes the standby replica to the active
    /// replica. After the failover, the volume's active and standby Availability Zones are
    /// swapped. <para> Specify either a <c>VolumeId</c> or an <c>InstanceId</c>: </para>
    /// <ul> <li> <para> <c>VolumeId</c>: Fails over the specified volume. </para> </li> <li>
    /// <para> <c>InstanceId</c>: Fails over all Multi-AZ volumes that are attached to the
    /// instance and have their active replica in the instance's Availability Zone. The following
    /// attached volumes are not failed over: </para> <ul> <li> <para> Volumes that are not
    /// Multi-AZ volumes. </para> </li> <li> <para> Multi-AZ volumes whose standby replica
    /// is in the instance's Availability Zone. </para> </li> </ul> <para> When you specify
    /// <c>InstanceId</c>, all of the volumes fail over together, and the failover is crash-consistent
    /// across all of the volumes. The failover is atomic: either all of the volumes fail
    /// over, or none of them do. </para> </li> </ul>
    /// </summary>
    public partial class FailoverVolumesRequest : AmazonEC2Request
    {
        /// <summary>
        /// Gets and sets the property DryRun. 
        /// <para>
        /// Checks whether you have the required permissions for the action, without actually
        /// making the request, and provides an error response. If you have the required permissions,
        /// the error response is <c>DryRunOperation</c>. Otherwise, it is <c>UnauthorizedOperation</c>.
        /// </para>
        /// </summary>
        public bool? DryRun { get; set; }

        /// <summary>
        /// Checks to see if the DryRun property is set.
        /// </summary>
        internal bool IsSetDryRun() => this.DryRun.HasValue;

        /// <summary>
        /// Gets and sets the property InstanceId. 
        /// <para>
        /// The ID of the instance. The instance must be in the Availability Zone specified by
        /// <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>. EBS
        /// fails over all Multi-AZ volumes that are attached to the instance and have their active
        /// replica in the specified Availability Zone.
        /// </para>
        ///  
        /// <para>
        /// Either <c>VolumeId</c> or <c>InstanceId</c> must be specified, but not both.
        /// </para>
        /// </summary>
        public string InstanceId { get; set; }

        /// <summary>
        /// Checks to see if the InstanceId property is set.
        /// </summary>
        internal bool IsSetInstanceId() => this.InstanceId != null;

        /// <summary>
        /// Gets and sets the property SourceActiveAvailabilityZone. 
        /// <para>
        /// The name of the Availability Zone that the volume's active replica is in, or that
        /// the instance is in. For example, <c>us-east-1a</c>.
        /// </para>
        ///  
        /// <para>
        /// Either <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>
        /// must be specified, but not both.
        /// </para>
        /// </summary>
        public string SourceActiveAvailabilityZone { get; set; }

        /// <summary>
        /// Checks to see if the SourceActiveAvailabilityZone property is set.
        /// </summary>
        internal bool IsSetSourceActiveAvailabilityZone() => this.SourceActiveAvailabilityZone != null;

        /// <summary>
        /// Gets and sets the property SourceActiveAvailabilityZoneId. 
        /// <para>
        /// The ID of the Availability Zone that the volume's active replica is in, or that the
        /// instance is in. For example, <c>use1-az1</c>.
        /// </para>
        ///  
        /// <para>
        /// Either <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>
        /// must be specified, but not both.
        /// </para>
        /// </summary>
        public string SourceActiveAvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the SourceActiveAvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetSourceActiveAvailabilityZoneId() => this.SourceActiveAvailabilityZoneId != null;

        /// <summary>
        /// Gets and sets the property VolumeId. 
        /// <para>
        /// The ID of the Multi-AZ volume to fail over. The Multi-AZ volume's active replica must
        /// be in the Availability Zone specified by <c>SourceActiveAvailabilityZone</c> or <c>SourceActiveAvailabilityZoneId</c>.
        /// </para>
        ///  
        /// <para>
        /// Either <c>VolumeId</c> or <c>InstanceId</c> must be specified, but not both.
        /// </para>
        /// </summary>
        public string VolumeId { get; set; }

        /// <summary>
        /// Checks to see if the VolumeId property is set.
        /// </summary>
        internal bool IsSetVolumeId() => this.VolumeId != null;
    }
}
