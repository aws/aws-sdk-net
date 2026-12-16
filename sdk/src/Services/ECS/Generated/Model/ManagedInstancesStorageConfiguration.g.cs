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

namespace Amazon.ECS.Model
{
    /// <summary>
    /// The storage configuration for Amazon ECS Managed Instances. This defines the data
    /// volume configuration for the instances.
    /// </summary>
    public partial class ManagedInstancesStorageConfiguration
    {
        /// <summary>
        /// Gets and sets the property Iops. 
        /// <para>
        /// The number of I/O operations per second (IOPS) to provision for the data volume. This
        /// parameter maps 1:1 with the <c>Iops</c> parameter of the CreateVolume API. The supported
        /// range depends on the volume type and size. For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/API_CreateVolume.html">CreateVolume</a>
        /// in the <i>Amazon EC2 API Reference</i>.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify IOPS, Amazon EC2 uses the default for the volume type.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? Iops { get; set; }

        /// <summary>
        /// Checks to see if the Iops property is set.
        /// </summary>
        internal bool IsSetIops() => this.Iops.HasValue;

        /// <summary>
        /// Gets and sets the property StorageSizeGiB. 
        /// <para>
        /// The size of the data volume, in GiB. If you don't specify a size, Amazon ECS uses
        /// 80 GiB.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 10)]
        public int? StorageSizeGiB { get; set; }

        /// <summary>
        /// Checks to see if the StorageSizeGiB property is set.
        /// </summary>
        internal bool IsSetStorageSizeGiB() => this.StorageSizeGiB.HasValue;

        /// <summary>
        /// Gets and sets the property ThroughputMiBps. 
        /// <para>
        /// The throughput to provision for the data volume, in MiB/s. This parameter maps 1:1
        /// with the <c>Throughput</c> parameter of the CreateVolume API. The supported range
        /// depends on the volume type. For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/API_CreateVolume.html">CreateVolume</a>
        /// in the <i>Amazon EC2 API Reference</i>.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify throughput, Amazon EC2 uses the default for the volume type.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? ThroughputMiBps { get; set; }

        /// <summary>
        /// Checks to see if the ThroughputMiBps property is set.
        /// </summary>
        internal bool IsSetThroughputMiBps() => this.ThroughputMiBps.HasValue;

        /// <summary>
        /// Gets and sets the property VolumeType. 
        /// <para>
        /// The EBS volume type of the data volume. This parameter maps 1:1 with the <c>VolumeType</c>
        /// parameter of the CreateVolume API. For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/APIReference/API_CreateVolume.html">CreateVolume</a>
        /// in the <i>Amazon EC2 API Reference</i> and <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/ebs-volume-types.html">Amazon
        /// EBS volume types</a> in the <i>Amazon EC2 User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// If you don't specify a volume type, Amazon ECS uses <c>gp3</c>.
        /// </para>
        /// </summary>
        public string VolumeType { get; set; }

        /// <summary>
        /// Checks to see if the VolumeType property is set.
        /// </summary>
        internal bool IsSetVolumeType() => this.VolumeType != null;
    }
}
