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
    /// Describes a single volume that was failed over, including its active and standby Availability
    /// Zones before and after the failover.
    /// </summary>
    public partial class VolumeFailoverInfo
    {
        /// <summary>
        /// Gets and sets the property SourceActiveAvailabilityZone. 
        /// <para>
        /// The name of the Availability Zone that was active before the failover.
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
        /// The ID of the Availability Zone that was active before the failover.
        /// </para>
        /// </summary>
        public string SourceActiveAvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the SourceActiveAvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetSourceActiveAvailabilityZoneId() => this.SourceActiveAvailabilityZoneId != null;

        /// <summary>
        /// Gets and sets the property SourceStandbyAvailabilityZones. 
        /// <para>
        /// The Availability Zone that was standby before the failover. Each entry includes the
        /// Availability Zone name and ID.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<FailoverAvailabilityZone> SourceStandbyAvailabilityZones { get; set; } = AWSConfigs.InitializeCollections ? new List<FailoverAvailabilityZone>() : null;

        /// <summary>
        /// Checks to see if the SourceStandbyAvailabilityZones property is set.
        /// </summary>
        internal bool IsSetSourceStandbyAvailabilityZones() => this.SourceStandbyAvailabilityZones != null && (this.SourceStandbyAvailabilityZones.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TargetActiveAvailabilityZone. 
        /// <para>
        /// The name of the Availability Zone that will become active after the failover.
        /// </para>
        /// </summary>
        public string TargetActiveAvailabilityZone { get; set; }

        /// <summary>
        /// Checks to see if the TargetActiveAvailabilityZone property is set.
        /// </summary>
        internal bool IsSetTargetActiveAvailabilityZone() => this.TargetActiveAvailabilityZone != null;

        /// <summary>
        /// Gets and sets the property TargetActiveAvailabilityZoneId. 
        /// <para>
        /// The ID of the Availability Zone that will become active after the failover.
        /// </para>
        /// </summary>
        public string TargetActiveAvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the TargetActiveAvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetTargetActiveAvailabilityZoneId() => this.TargetActiveAvailabilityZoneId != null;

        /// <summary>
        /// Gets and sets the property TargetStandbyAvailabilityZones. 
        /// <para>
        /// The Availability Zone that will become standby after the failover. Each entry includes
        /// the Availability Zone name and ID.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<FailoverAvailabilityZone> TargetStandbyAvailabilityZones { get; set; } = AWSConfigs.InitializeCollections ? new List<FailoverAvailabilityZone>() : null;

        /// <summary>
        /// Checks to see if the TargetStandbyAvailabilityZones property is set.
        /// </summary>
        internal bool IsSetTargetStandbyAvailabilityZones() => this.TargetStandbyAvailabilityZones != null && (this.TargetStandbyAvailabilityZones.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property VolumeId. 
        /// <para>
        /// The ID of the volume.
        /// </para>
        /// </summary>
        public string VolumeId { get; set; }

        /// <summary>
        /// Checks to see if the VolumeId property is set.
        /// </summary>
        internal bool IsSetVolumeId() => this.VolumeId != null;
    }
}
