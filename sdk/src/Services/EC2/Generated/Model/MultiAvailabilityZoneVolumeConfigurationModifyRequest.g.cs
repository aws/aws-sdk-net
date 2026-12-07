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
    /// The Multi-Availability Zone configuration to apply when modifying a volume.
    /// </summary>
    public partial class MultiAvailabilityZoneVolumeConfigurationModifyRequest
    {
        /// <summary>
        /// Gets and sets the property ConfigurationType. 
        /// <para>
        /// The type of Multi-Availability Zone configuration for the volume. To change the standby
        /// Availability Zone, you do not need to specify this parameter, only <c>StandbyAvailabilityZones</c>.
        /// </para>
        ///  
        /// <para>
        /// Valid values: <c>multi-az-1</c> 
        /// </para>
        /// </summary>
        public MultiAzConfigurationType ConfigurationType { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationType property is set.
        /// </summary>
        internal bool IsSetConfigurationType() => this.ConfigurationType != null;

        /// <summary>
        /// Gets and sets the property ForceDetachStandby. 
        /// <para>
        /// Specifies whether to force-detach the volume from any instance in the current standby
        /// Availability Zone as part of relocating the standby replica. Before EBS can relocate
        /// the standby replica, the volume must be detached from the current standby Availability
        /// Zone. Set this parameter to <c>true</c> to have EBS detach it for you instead of detaching
        /// it yourself first. If the volume is attached and you do not set this parameter, the
        /// request fails. Setting it to <c>true</c> is highly recommended when the standby Availability
        /// Zone is unavailable, because a normal detach might not complete.
        /// </para>
        /// </summary>
        public bool? ForceDetachStandby { get; set; }

        /// <summary>
        /// Checks to see if the ForceDetachStandby property is set.
        /// </summary>
        internal bool IsSetForceDetachStandby() => this.ForceDetachStandby.HasValue;

        /// <summary>
        /// Gets and sets the property StandbyAvailabilityZones. 
        /// <para>
        /// The Availability Zone to move the standby replica to. You must specify exactly one.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<StandbyVolumeAvailabilityZoneRequest> StandbyAvailabilityZones { get; set; } = AWSConfigs.InitializeCollections ? new List<StandbyVolumeAvailabilityZoneRequest>() : null;

        /// <summary>
        /// Checks to see if the StandbyAvailabilityZones property is set.
        /// </summary>
        internal bool IsSetStandbyAvailabilityZones() => this.StandbyAvailabilityZones != null && (this.StandbyAvailabilityZones.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
