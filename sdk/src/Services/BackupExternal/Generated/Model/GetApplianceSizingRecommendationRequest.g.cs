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

namespace Amazon.BackupExternal.Model
{
    /// <summary>
    /// Container for the parameters to the GetApplianceSizingRecommendation operation. Returns
    /// appliance sizing recommendations for the specified workloads and projection period.
    /// </summary>
    public partial class GetApplianceSizingRecommendationRequest : AmazonBackupExternalRequest
    {
        /// <summary>
        /// Gets and sets the property NodeFaultTolerance. The number of node failures that the
        /// appliance can tolerate.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2)]
        public int? NodeFaultTolerance { get; set; }

        /// <summary>
        /// Checks to see if the NodeFaultTolerance property is set.
        /// </summary>
        internal bool IsSetNodeFaultTolerance() => this.NodeFaultTolerance.HasValue;

        /// <summary>
        /// Gets and sets the property NodeType. The type of appliance node to use in the sizing
        /// calculation.
        /// </summary>
        [AWSProperty(Required = true)]
        public SizingNodeType NodeType { get; set; }

        /// <summary>
        /// Checks to see if the NodeType property is set.
        /// </summary>
        internal bool IsSetNodeType() => this.NodeType != null;

        /// <summary>
        /// Gets and sets the property ProjectionYears. The number of years for which to calculate
        /// appliance sizing projections.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 5)]
        public int? ProjectionYears { get; set; }

        /// <summary>
        /// Checks to see if the ProjectionYears property is set.
        /// </summary>
        internal bool IsSetProjectionYears() => this.ProjectionYears.HasValue;

        /// <summary>
        /// Gets and sets the property Workloads. The workloads for which to calculate appliance
        /// sizing recommendations.
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 500)]
        public List<SizingWorkload> Workloads { get; set; } = AWSConfigs.InitializeCollections ? new List<SizingWorkload>() : null;

        /// <summary>
        /// Checks to see if the Workloads property is set.
        /// </summary>
        internal bool IsSetWorkloads() => this.Workloads != null && (this.Workloads.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
