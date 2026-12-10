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
    /// Container for the parameters to the CreateVolume operation. Creates an EBS volume
    /// that can be attached to an instance in the same Availability Zone. <para> You can
    /// create a new empty volume or restore a volume from an EBS snapshot. Any Amazon Web
    /// Services Marketplace product codes from the snapshot are propagated to the volume.
    /// </para> <para> You can create encrypted volumes. Encrypted volumes must be attached
    /// to instances that support Amazon EBS encryption. Volumes that are created from encrypted
    /// snapshots are also automatically encrypted. For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-encryption.html">Amazon
    /// EBS encryption</a> in the <i>Amazon EBS User Guide</i>. </para> <para> You can tag
    /// your volumes during creation. For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/Using_Tags.html">Tag
    /// your Amazon EC2 resources</a> in the <i>Amazon EC2 User Guide</i>. </para> <para>
    /// For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-creating-volume.html">Create
    /// an Amazon EBS volume</a> in the <i>Amazon EBS User Guide</i>. </para>
    /// </summary>
    public partial class CreateVolumeRequest : AmazonEC2Request
    {
        /// <summary>
        /// Empty constructor used to set properties independently even when a simple constructor is available
        /// </summary>
        public CreateVolumeRequest() { }

        /// <summary>
        /// Instantiates CreateVolumeRequest with the parameterized properties
        /// </summary>
        /// <param name="availabilityZone">The name of the Availability Zone in which to create the volume. For example, <c>us-east-1a</c>.   Either <c>AvailabilityZone</c> or <c>AvailabilityZoneId</c> must be specified,   but not both.</param>
        /// <param name="size">The size of the volume, in GiBs. You must specify either a snapshot ID or a volume size.   If you specify a snapshot, the default is the snapshot size, and you can specify a volume size    that is equal to or larger than the snapshot size.   Valid sizes:   <ul>   <li>      gp2: <c>1 - 16,384</c> GiB   </li>   <li>      gp3: <c>1 - 65,536</c> GiB   </li>   <li>      gp3a: <c>1 - 65,536</c> GiB   </li>   <li>      io1: <c>4 - 16,384</c> GiB   </li>   <li>      io2: <c>4 - 65,536</c> GiB   </li>   <li>      io2a: <c>4 - 65,536</c> GiB   </li>   <li>      st1 and sc1: <c>125 - 16,384</c> GiB   </li>   <li>      standard: <c>1 - 1024</c> GiB   </li>   </ul></param>
        public CreateVolumeRequest(string availabilityZone, int? size)
        {
            this.AvailabilityZone = availabilityZone;
            this.Size = size;
        }

        /// <summary>
        /// Instantiates CreateVolumeRequest with the parameterized properties
        /// </summary>
        /// <param name="availabilityZone">The name of the Availability Zone in which to create the volume. For example, <c>us-east-1a</c>.   Either <c>AvailabilityZone</c> or <c>AvailabilityZoneId</c> must be specified,   but not both.</param>
        /// <param name="snapshotId">The snapshot from which to create the volume. You must specify either a snapshot ID or a volume size.</param>
        public CreateVolumeRequest(string availabilityZone, string snapshotId)
        {
            this.AvailabilityZone = availabilityZone;
            this.SnapshotId = snapshotId;
        }

        /// <summary>
        /// Gets and sets the property AvailabilityZone. 
        /// <para>
        /// The name of the Availability Zone in which to create the volume. For example, <c>us-east-1a</c>.
        /// </para>
        ///  
        /// <para>
        /// Either <c>AvailabilityZone</c> or <c>AvailabilityZoneId</c> must be specified, but
        /// not both.
        /// </para>
        /// </summary>
        public string AvailabilityZone { get; set; }

        /// <summary>
        /// Checks to see if the AvailabilityZone property is set.
        /// </summary>
        internal bool IsSetAvailabilityZone() => this.AvailabilityZone != null;

        /// <summary>
        /// Gets and sets the property AvailabilityZoneId. 
        /// <para>
        /// The ID of the Availability Zone in which to create the volume. For example, <c>use1-az1</c>.
        /// </para>
        ///  
        /// <para>
        /// Either <c>AvailabilityZone</c> or <c>AvailabilityZoneId</c> must be specified, but
        /// not both.
        /// </para>
        /// </summary>
        public string AvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the AvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetAvailabilityZoneId() => this.AvailabilityZoneId != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the
        /// request. For more information, see <a href="https://docs.aws.amazon.com/ec2/latest/devguide/ec2-api-idempotency.html">Ensure
        /// Idempotency</a>.
        /// </para>
        /// </summary>
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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
        /// Gets and sets the property Encrypted. 
        /// <para>
        /// Indicates whether the volume should be encrypted. The effect of setting the encryption
        /// state to <c>true</c> depends on the volume origin (new or from a snapshot), starting
        /// encryption state, ownership, and whether encryption by default is enabled. For more
        /// information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/work-with-ebs-encr.html#encryption-by-default">Encryption
        /// by default</a> in the <i>Amazon EBS User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Encrypted Amazon EBS volumes must be attached to instances that support Amazon EBS
        /// encryption. For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-encryption-requirements.html#ebs-encryption_supported_instances">Supported
        /// instance types</a>.
        /// </para>
        /// </summary>
        public bool? Encrypted { get; set; }

        /// <summary>
        /// Checks to see if the Encrypted property is set.
        /// </summary>
        internal bool IsSetEncrypted() => this.Encrypted.HasValue;

        /// <summary>
        /// Gets and sets the property Iops. 
        /// <para>
        /// The number of I/O operations per second (IOPS) to provision for the volume. Required
        /// for <c>io1</c>, <c>io2</c>, and <c>io2a</c> volumes. Optional for <c>gp3</c> and <c>gp3a</c>
        /// volumes. Omit for all other volume types. 
        /// </para>
        ///  
        /// <para>
        /// Valid ranges:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// gp3: <c>3,000 </c>(<i>default</i>)<c> - 80,000</c> IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// gp3a: <c>1,000 - 80,000</c> IOPS. Default: <c>3,000</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// io1: <c>100 - 64,000</c> IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// io2: <c>100 - 256,000</c> IOPS
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// io2a: <c>100 - 256,000</c> IOPS
        /// </para>
        ///  </li> </ul> <note> 
        /// <para>
        ///  <a href="https://docs.aws.amazon.com/ec2/latest/instancetypes/ec2-nitro-instances.html">
        /// Instances built on the Nitro System</a> can support up to 256,000 IOPS. Other instances
        /// can support up to 32,000 IOPS.
        /// </para>
        ///  </note>
        /// </summary>
        public int? Iops { get; set; }

        /// <summary>
        /// Checks to see if the Iops property is set.
        /// </summary>
        internal bool IsSetIops() => this.Iops.HasValue;

        /// <summary>
        /// Gets and sets the property KmsKeyId. 
        /// <para>
        /// The identifier of the KMS key to use for Amazon EBS encryption. If this parameter
        /// is not specified, your KMS key for Amazon EBS is used. If <c>KmsKeyId</c> is specified,
        /// the encrypted state must be <c>true</c>.
        /// </para>
        ///  
        /// <para>
        /// You can specify the KMS key using any of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// Key ID. For example, 1234abcd-12ab-34cd-56ef-1234567890ab.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Key alias. For example, alias/ExampleAlias.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Key ARN. For example, arn:aws:kms:us-east-1:012345678910:key/1234abcd-12ab-34cd-56ef-1234567890ab.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Alias ARN. For example, arn:aws:kms:us-east-1:012345678910:alias/ExampleAlias.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Amazon Web Services authenticates the KMS key asynchronously. Therefore, if you specify
        /// an ID, alias, or ARN that is not valid, the action can appear to complete, but eventually
        /// fails.
        /// </para>
        /// </summary>
        public string KmsKeyId { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyId property is set.
        /// </summary>
        internal bool IsSetKmsKeyId() => this.KmsKeyId != null;

        /// <summary>
        /// Gets and sets the property MultiAttachEnabled. 
        /// <para>
        /// Indicates whether to enable Amazon EBS Multi-Attach. If you enable Multi-Attach, you
        /// can attach the volume to up to 16 <a href="https://docs.aws.amazon.com/ec2/latest/instancetypes/ec2-nitro-instances.html">Instances
        /// built on the Nitro System</a> in the same Availability Zone. This parameter is supported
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
        /// The Multi-Availability Zone configuration for the volume. To create a Multi-Availability
        /// Zone volume, specify the configuration type and the standby Availability Zone.
        /// </para>
        /// </summary>
        public MultiAvailabilityZoneVolumeConfigurationRequest MultiAvailabilityZoneConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MultiAvailabilityZoneConfiguration property is set.
        /// </summary>
        internal bool IsSetMultiAvailabilityZoneConfiguration() => this.MultiAvailabilityZoneConfiguration != null;

        /// <summary>
        /// Gets and sets the property Operator. 
        /// <para>
        /// Reserved for internal use.
        /// </para>
        /// </summary>
        public OperatorRequest Operator { get; set; }

        /// <summary>
        /// Checks to see if the Operator property is set.
        /// </summary>
        internal bool IsSetOperator() => this.Operator != null;

        /// <summary>
        /// Gets and sets the property OutpostArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Outpost on which to create the volume.
        /// </para>
        ///  
        /// <para>
        /// If you intend to use a volume with an instance running on an outpost, then you must
        /// create the volume on the same outpost as the instance. You can't use a volume created
        /// in an Amazon Web Services Region with an instance on an Amazon Web Services outpost,
        /// or the other way around.
        /// </para>
        /// </summary>
        public string OutpostArn { get; set; }

        /// <summary>
        /// Checks to see if the OutpostArn property is set.
        /// </summary>
        internal bool IsSetOutpostArn() => this.OutpostArn != null;

        /// <summary>
        /// Gets and sets the property Size. 
        /// <para>
        /// The size of the volume, in GiBs. You must specify either a snapshot ID or a volume
        /// size. If you specify a snapshot, the default is the snapshot size, and you can specify
        /// a volume size that is equal to or larger than the snapshot size.
        /// </para>
        ///  
        /// <para>
        /// Valid sizes:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// gp2: <c>1 - 16,384</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// gp3: <c>1 - 65,536</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// gp3a: <c>1 - 65,536</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// io1: <c>4 - 16,384</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// io2: <c>4 - 65,536</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// io2a: <c>4 - 65,536</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// st1 and sc1: <c>125 - 16,384</c> GiB
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// standard: <c>1 - 1024</c> GiB
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// Checks to see if the Size property is set.
        /// </summary>
        internal bool IsSetSize() => this.Size.HasValue;

        /// <summary>
        /// Gets and sets the property SnapshotId. 
        /// <para>
        /// The snapshot from which to create the volume. You must specify either a snapshot ID
        /// or a volume size.
        /// </para>
        /// </summary>
        public string SnapshotId { get; set; }

        /// <summary>
        /// Checks to see if the SnapshotId property is set.
        /// </summary>
        internal bool IsSetSnapshotId() => this.SnapshotId != null;

        /// <summary>
        /// Gets and sets the property TagSpecifications. 
        /// <para>
        /// The tags to apply to the volume during creation.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TagSpecification> TagSpecifications { get; set; } = AWSConfigs.InitializeCollections ? new List<TagSpecification>() : null;

        /// <summary>
        /// Checks to see if the TagSpecifications property is set.
        /// </summary>
        internal bool IsSetTagSpecifications() => this.TagSpecifications != null && (this.TagSpecifications.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Throughput. 
        /// <para>
        /// The throughput to provision for the volume, in MiB/s. Supported for <c>gp3</c> and
        /// <c>gp3a</c> volumes only. Omit for all other volume types.
        /// </para>
        ///  
        /// <para>
        /// Valid Range: <c>125 - 2000</c> MiB/s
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
        /// If you omit this parameter, the default is <c>enabled</c> for <c>gp3a</c> and <c>io2a</c>
        /// volumes, and <c>disabled</c> for <c>gp2</c>, <c>gp3</c>, <c>io1</c>, <c>io2</c>, <c>sc1</c>,
        /// and <c>st1</c> volumes.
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
        /// Gets and sets the property VolumeInitializationRate. 
        /// <para>
        /// Specifies the Amazon EBS Provisioned Rate for Volume Initialization (volume initialization
        /// rate), in MiB/s, at which to download the snapshot blocks from Amazon S3 to the volume.
        /// This is also known as <i>volume initialization</i>. Specifying a volume initialization
        /// rate ensures that the volume is initialized at a predictable and consistent rate after
        /// creation.
        /// </para>
        ///  
        /// <para>
        /// This parameter is supported only for volumes created from snapshots. Omit this parameter
        /// if:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// You want to create the volume using fast snapshot restore. You must specify a snapshot
        /// that is enabled for fast snapshot restore. In this case, the volume is fully initialized
        /// at creation.
        /// </para>
        ///  <note> 
        /// <para>
        /// If you specify a snapshot that is enabled for fast snapshot restore and a volume initialization
        /// rate, the volume will be initialized at the specified rate instead of fast snapshot
        /// restore.
        /// </para>
        ///  </note> </li> <li> 
        /// <para>
        /// You want to create a volume that is initialized at the default rate.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/initalize-volume.html">
        /// Initialize Amazon EBS volumes</a> in the <i>Amazon EC2 User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Valid range: 100 - 300 MiB/s
        /// </para>
        /// </summary>
        public int? VolumeInitializationRate { get; set; }

        /// <summary>
        /// Checks to see if the VolumeInitializationRate property is set.
        /// </summary>
        internal bool IsSetVolumeInitializationRate() => this.VolumeInitializationRate.HasValue;

        /// <summary>
        /// Gets and sets the property VolumePlacement. 
        /// <para>
        /// Reserved for future use.
        /// </para>
        /// </summary>
        public VolumePlacement VolumePlacement { get; set; }

        /// <summary>
        /// Checks to see if the VolumePlacement property is set.
        /// </summary>
        internal bool IsSetVolumePlacement() => this.VolumePlacement != null;

        /// <summary>
        /// Gets and sets the property VolumeType. 
        /// <para>
        /// The volume type. This parameter can be one of the following values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// General Purpose SSD: <c>gp2</c> | <c>gp3</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// General Purpose Adaptive SSD: <c>gp3a</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Provisioned IOPS SSD: <c>io1</c> | <c>io2</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Provisioned IOPS Adaptive SSD: <c>io2a</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Throughput Optimized HDD: <c>st1</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Cold HDD: <c>sc1</c> 
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// Magnetic: <c>standard</c> 
        /// </para>
        ///  </li> </ul> <important> 
        /// <para>
        /// Throughput Optimized HDD (<c>st1</c>) and Cold HDD (<c>sc1</c>) volumes can't be used
        /// as boot volumes.
        /// </para>
        ///  </important> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/ebs/latest/userguide/ebs-volume-types.html">Amazon
        /// EBS volume types</a> in the <i>Amazon EBS User Guide</i>.
        /// </para>
        ///  
        /// <para>
        /// Default: <c>gp2</c> 
        /// </para>
        /// </summary>
        public VolumeType VolumeType { get; set; }

        /// <summary>
        /// Checks to see if the VolumeType property is set.
        /// </summary>
        internal bool IsSetVolumeType() => this.VolumeType != null;
    }
}
