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
    /// Container for the parameters to the ModifyVolume operation. You can modify several
    /// parameters of an existing EBS volume, including volume size, volume type, and IOPS
    /// capacity. If your EBS volume is attached to a current-generation EC2 instance type,
    /// you might be able to apply these changes without stopping the instance or detaching
    /// the volume from it. For more information about modifying EBS volumes, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-modify-volume.html">Amazon
    /// EBS Elastic Volumes</a> in the <i>Amazon EBS User Guide</i>. <para> When you complete
    /// a resize operation on your volume, you need to extend the volume's file-system size
    /// to take advantage of the new storage capacity. For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/recognize-expanded-volume-linux.html">Extend
    /// the file system</a>. </para> <para> For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/monitoring-volume-modifications.html">Monitor
    /// the progress of volume modifications</a> in the <i>Amazon EBS User Guide</i>. </para>
    /// <para> With previous-generation instance types, resizing an EBS volume might require
    /// detaching and reattaching the volume or stopping and restarting the instance. </para>
    /// <para> After you initiate a volume modification, you must wait for that modification
    /// to reach the <c>completed</c> state before you can initiate another modification for
    /// the same volume. You can modify a volume up to four times within a rolling 24-hour
    /// period, as long as the volume is in the <c>in-use</c> or <c>available</c> state, and
    /// all previous modifications for that volume are <c>completed</c>. If you exceed this
    /// limit, you get an error message that indicates when you can perform your next modification.
    /// </para>
    /// </summary>
    public partial class ModifyVolumeRequest : AmazonEC2Request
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
        /// Gets and sets the property Iops. 
        /// <para>
        /// The target IOPS rate of the volume. This parameter is valid only for <c>gp3</c>, <c>gp3a</c>,
        /// <c>io1</c>, <c>io2</c>, and <c>io2a</c> volumes.
        /// </para>
        ///  
        /// <para>
        /// The following are the supported values for each volume type:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>gp3</c>: 3,000 - 80,000 IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>gp3a</c>: 1,000 - 80,000 IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>io1</c>: 100 - 64,000 IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>io2</c>: 100 - 256,000 IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>io2a</c>: 100 - 256,000 IOPS
        /// </para>
        ///  </li> </ul> <note> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/ec2/latest/instancetypes/ec2-nitro-instances.html">
        /// Instances built on the Nitro System</a> can support up to 256,000 IOPS. Other instances
        /// can support up to 32,000 IOPS.
        /// </para>
        ///  </note> 
        /// <para>
        /// Default: The existing value is retained if you keep the same volume type. If you change
        /// the volume type to <c>io1</c>, <c>io2</c>, <c>io2a</c>, <c>gp3</c>, or <c>gp3a</c>,
        /// the default is 3,000.
        /// </para>
        /// </summary>
        public int? Iops { get; set; }

        /// <summary>
        /// Checks to see if the Iops property is set.
        /// </summary>
        internal bool IsSetIops() => this.Iops.HasValue;

        /// <summary>
        /// Gets and sets the property MultiAttachEnabled. 
        /// <para>
        /// Specifies whether to enable Amazon EBS Multi-Attach. If you enable Multi-Attach, you
        /// can attach the volume to up to 16 <a href="https://docs.aws.amazon.com/ec2/latest/instancetypes/ec2-nitro-instances.html">
        /// Nitro-based instances</a> in the same Availability Zone. This parameter is supported
        /// with <c>io1</c>, <c>io2</c>, and <c>io2a</c> volumes only. For more information, see
        /// <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-volumes-multi.html">
        /// Amazon EBS Multi-Attach</a> in the <i>Amazon EBS User Guide</i>.
        /// </para>
        /// </summary>
        public bool? MultiAttachEnabled { get; set; }

        /// <summary>
        /// Checks to see if the MultiAttachEnabled property is set.
        /// </summary>
        internal bool IsSetMultiAttachEnabled() => this.MultiAttachEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property MultiAvailabilityZoneConfiguration. 
        /// <para>
        /// The Multi-Availability Zone configuration for the volume. To move the standby replica
        /// to a different Availability Zone, specify the new standby Availability Zone in <c>StandbyAvailabilityZones</c>.
        /// </para>
        /// </summary>
        public MultiAvailabilityZoneVolumeConfigurationModifyRequest MultiAvailabilityZoneConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MultiAvailabilityZoneConfiguration property is set.
        /// </summary>
        internal bool IsSetMultiAvailabilityZoneConfiguration() => this.MultiAvailabilityZoneConfiguration != null;

        /// <summary>
        /// Gets and sets the property Size. 
        /// <para>
        /// The target size of the volume, in GiB. The target volume size must be greater than
        /// or equal to the existing size of the volume.
        /// </para>
        ///  
        /// <para>
        /// The following are the supported volumes sizes for each volume type:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>gp2</c>: 1 - 16,384 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>gp3</c>: 1 - 65,536 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>gp3a</c>: 1 - 65,536 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>io1</c>: 4 - 16,384 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>io2</c>: 4 - 65,536 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>io2a</c>: 4 - 65,536 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>st1</c> and <c>sc1</c>: 125 - 16,384 GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>standard</c>: 1 - 1024 GiB
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Default: The existing size is retained.
        /// </para>
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// Checks to see if the Size property is set.
        /// </summary>
        internal bool IsSetSize() => this.Size.HasValue;

        /// <summary>
        /// Gets and sets the property Throughput. 
        /// <para>
        /// The target throughput of the volume, in MiB/s. This parameter is valid only for <c>gp3</c>
        /// and <c>gp3a</c> volumes. The maximum value is 2,000.
        /// </para>
        ///  
        /// <para>
        /// Default: The existing value is retained if the source and target volume type is <c>gp3</c>
        /// or <c>gp3a</c>. Otherwise, the default value is 125.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: Minimum value of 125. Maximum value of 2,000.
        /// </para>
        /// </summary>
        public int? Throughput { get; set; }

        /// <summary>
        /// Checks to see if the Throughput property is set.
        /// </summary>
        internal bool IsSetThroughput() => this.Throughput.HasValue;

        /// <summary>
        /// Gets and sets the property TrimOnAttach. 
        /// <para>
        /// Specifies whether the volume reports TRIM support to the operating system when the
        /// volume is attached to an EC2 instance. Amazon EBS applies this intent only when the
        /// volume attaches to an EC2 instance, and TRIM support on the volume stays the same
        /// for the life of the attachment. To check whether an attached volume is reporting TRIM
        /// support, use <c>TrimState</c> in the attachments of the volume using <c>DescribeVolumes</c>.
        /// Volumes created from a snapshot don't inherit the source volume's setting. For more
        /// information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-trim.html">Amazon
        /// EBS TRIM</a> in the <i>Amazon EBS User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// If you use <c>ModifyVolume</c> to change this setting, you must detach and reattach
        /// the volume to the EC2 instance.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>enabled</c>: The volume reports TRIM support to the operating system.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>disabled</c>: The volume does not report TRIM support to the operating system.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public TrimOnAttach TrimOnAttach { get; set; }

        /// <summary>
        /// Checks to see if the TrimOnAttach property is set.
        /// </summary>
        internal bool IsSetTrimOnAttach() => this.TrimOnAttach != null;

        /// <summary>
        /// Gets and sets the property VolumeId. 
        /// <para>
        /// The ID of the volume.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string VolumeId { get; set; }

        /// <summary>
        /// Checks to see if the VolumeId property is set.
        /// </summary>
        internal bool IsSetVolumeId() => this.VolumeId != null;

        /// <summary>
        /// Gets and sets the property VolumeType. 
        /// <para>
        /// The target EBS volume type of the volume. For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-volume-types.html">Amazon
        /// EBS volume types</a> in the <i>Amazon EBS User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Default: The existing type is retained.
        /// </para>
        /// </summary>
        public VolumeType VolumeType { get; set; }

        /// <summary>
        /// Checks to see if the VolumeType property is set.
        /// </summary>
        internal bool IsSetVolumeType() => this.VolumeType != null;
    }
}
