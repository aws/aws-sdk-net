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
    /// The Multi-Availability Zone configuration to apply to a volume.
    /// </summary>
    public partial class MultiAvailabilityZoneVolumeConfigurationRequest
    {
        /// <summary>
        /// Gets and sets the property ConfigurationType. 
        /// <para>
        /// The type of Multi-Availability Zone configuration for the volume.
        /// </para>
        ///  
        /// <para>
        /// Valid values: <c>multi-az-1</c>. For this configuration, the volume is synchronously
        /// replicated to a standby replica in a second Availability Zone.
        /// </para>
        /// </summary>
        public MultiAzConfigurationType ConfigurationType { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationType property is set.
        /// </summary>
        internal bool IsSetConfigurationType() => this.ConfigurationType != null;

        /// <summary>
        /// Gets and sets the property StandbyAvailabilityZones. 
        /// <para>
        /// The standby Availability Zone for the Multi-Availability Zone volume. You must specify
        /// exactly one.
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
