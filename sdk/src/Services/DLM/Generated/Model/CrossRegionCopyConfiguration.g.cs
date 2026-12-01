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

namespace Amazon.DLM.Model
{
    /// <summary>
    /// <b>[MultiAvailabilityZone policies only]</b> Specifies the cross-Region copy settings
    /// for a MultiAvailabilityZone policy, including the copy interval and destination Regions.
    /// </summary>
    public partial class CrossRegionCopyConfiguration
    {
        /// <summary>
        /// Gets and sets the property CopyInterval. 
        /// <para>
        /// Specifies how often the policy copies snapshots to the destination Regions. The first
        /// cross-Region copy is created after the first snapshot of the volume completes in-region.
        /// After that, the policy copies cross-Region at the specified interval, each time copying
        /// the most recent completed snapshot of the volume.
        /// </para>
        /// </summary>
        public CopyInterval CopyInterval { get; set; }

        /// <summary>
        /// Checks to see if the CopyInterval property is set.
        /// </summary>
        internal bool IsSetCopyInterval() => this.CopyInterval != null;

        /// <summary>
        /// Gets and sets the property Destinations. 
        /// <para>
        /// The destination Regions for the snapshot copies, specified as a list of <c>CrossRegionCopyTarget</c>.
        /// You can specify up to 3 destinations. You can specify each Region only once, and you
        /// can't specify the Region in which the policy is created.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 3)]
        public List<CrossRegionCopyTarget> Destinations { get; set; } = AWSConfigs.InitializeCollections ? new List<CrossRegionCopyTarget>() : null;

        /// <summary>
        /// Checks to see if the Destinations property is set.
        /// </summary>
        internal bool IsSetDestinations() => this.Destinations != null && (this.Destinations.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
