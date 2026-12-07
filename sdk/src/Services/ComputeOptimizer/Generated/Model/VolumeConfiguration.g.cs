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

namespace Amazon.ComputeOptimizer.Model
{
    /// <summary>
    /// Describes the configuration of an Amazon Elastic Block Store (Amazon EBS) volume.
    /// </summary>
    public partial class VolumeConfiguration
    {
        /// <summary>
        /// Gets and sets the property RootVolume. 
        /// <para>
        ///  Contains the image used to boot the instance during launch. 
        /// </para>
        /// </summary>
        public bool? RootVolume { get; set; }

        /// <summary>
        /// Checks to see if the RootVolume property is set.
        /// </summary>
        internal bool IsSetRootVolume() => this.RootVolume.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeBaselineIOPS. 
        /// <para>
        /// The baseline IOPS of the volume.
        /// </para>
        /// </summary>
        public int? VolumeBaselineIOPS { get; set; }

        /// <summary>
        /// Checks to see if the VolumeBaselineIOPS property is set.
        /// </summary>
        internal bool IsSetVolumeBaselineIOPS() => this.VolumeBaselineIOPS.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeBaselineThroughput. 
        /// <para>
        /// The baseline throughput of the volume.
        /// </para>
        /// </summary>
        public int? VolumeBaselineThroughput { get; set; }

        /// <summary>
        /// Checks to see if the VolumeBaselineThroughput property is set.
        /// </summary>
        internal bool IsSetVolumeBaselineThroughput() => this.VolumeBaselineThroughput.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeBurstIOPS. 
        /// <para>
        /// The burst IOPS of the volume.
        /// </para>
        /// </summary>
        public int? VolumeBurstIOPS { get; set; }

        /// <summary>
        /// Checks to see if the VolumeBurstIOPS property is set.
        /// </summary>
        internal bool IsSetVolumeBurstIOPS() => this.VolumeBurstIOPS.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeBurstThroughput. 
        /// <para>
        /// The burst throughput of the volume.
        /// </para>
        /// </summary>
        public int? VolumeBurstThroughput { get; set; }

        /// <summary>
        /// Checks to see if the VolumeBurstThroughput property is set.
        /// </summary>
        internal bool IsSetVolumeBurstThroughput() => this.VolumeBurstThroughput.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeSize. 
        /// <para>
        /// The size of the volume, in GiB.
        /// </para>
        /// </summary>
        public int? VolumeSize { get; set; }

        /// <summary>
        /// Checks to see if the VolumeSize property is set.
        /// </summary>
        internal bool IsSetVolumeSize() => this.VolumeSize.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeType. 
        /// <para>
        /// The volume type.
        /// </para>
        ///  
        /// <para>
        /// The volume types can be the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// General Purpose SSD <c>gp2</c>, <c>gp3</c>, and <c>gp3a</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Provisioned IOPS SSD <c>io1</c>, <c>io2</c>, <c>io2 Block Express</c>, and <c>io2a</c>
        /// 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Throughput Optimized HDD <c>st1</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Cold HDD <c>sc1</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Magnetic volumes <c>standard</c> 
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public string VolumeType { get; set; }

        /// <summary>
        /// Checks to see if the VolumeType property is set.
        /// </summary>
        internal bool IsSetVolumeType() => this.VolumeType != null;
    }
}
