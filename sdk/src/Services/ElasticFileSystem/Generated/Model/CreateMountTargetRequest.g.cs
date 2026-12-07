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

namespace Amazon.ElasticFileSystem.Model
{
    /// <summary>
    /// Container for the parameters to the CreateMountTarget operation. Creates a mount target
    /// for a file system. You can then mount the file system on EC2 instances by using the
    /// mount target. For more information about mount targets, see <a href="https://docs.aws.amazon.com/efs/latest/ug/accessing-fs.html">Managing
    /// mount targets</a>. <para> To create a mount target for an EFS file system, the file
    /// system's lifecycle state must be <c>available</c>. For more information, see <a>DescribeFileSystems</a>.
    /// </para> <para> After creating the mount target, Amazon EFS returns a response that
    /// includes a <c>MountTargetId</c> and an IP address (<c>IpAddress</c> or <c>Ipv6Address</c>).
    /// You use this IP address when mounting the file system in an EC2 instance. You can
    /// also use the mount target's DNS name when mounting the file system. The EC2 instance
    /// on which you mount the file system by using the mount target can resolve the mount
    /// target's DNS name to its IP address. For more information, see <a href="https://docs.aws.amazon.com/efs/latest/ug/how-it-works.html">How
    /// Amazon EFS works</a>. </para> <para> Note that you can create mount targets for a
    /// file system in only one VPC, and there can be only one mount target per Availability
    /// Zone. For more information, see <a href="https://docs.aws.amazon.com/efs/latest/ug/manage-fs-access-create-delete-mount-targets.html">Creating
    /// mount targets</a>. </para> <para> If the request satisfies the requirements, Amazon
    /// EFS does the following: </para> <ul> <li> <para> Creates a new mount target in the
    /// specified subnet. </para> </li> <li> <para> Creates a new network interface in the
    /// subnet with the folowing: </para> <ul> <li> <para> The description <c>Mount target
    /// <i>fsmt-id</i> for file system <i>fs-id</i> </c> where <c> <i>fsmt-id</i> </c> is
    /// the mount target ID, and <c> <i>fs-id</i> </c> is the <c>FileSystemId</c>. </para>
    /// </li> <li> <para> The <c>requesterManaged</c> property of the network interface set
    /// to <c>true</c>, and the <c>requesterId</c> value set to <c>EFS</c>. </para> </li>
    /// </ul> <para> Each mount target has one corresponding requester-managed EC2 network
    /// interface. After the network interface is created, Amazon EFS sets the <c>NetworkInterfaceId</c>
    /// field in the mount target's description to the network interface ID, and the IP address
    /// to its address. If network interface creation fails, the entire <c>CreateMountTarget</c>
    /// operation fails. </para> </li> </ul> <note> <para> The <c>CreateMountTarget</c> call
    /// returns only after creating the network interface, but while the mount target state
    /// is still <c>creating</c>, you can check the mount target creation status by calling
    /// the <a>DescribeMountTargets</a> operation, which among other things returns the mount
    /// target state. </para> </note> <para> This operation requires permissions for the following
    /// action on the file system: </para> <ul> <li> <para> <c>elasticfilesystem:CreateMountTarget</c>
    /// </para> </li> </ul> <para> Unless you use the <a href="https://docs.aws.amazon.com/efs/latest/ug/using-service-linked-roles.html">Amazon
    /// EFS service-linked role</a>, which performs these actions on your behalf by default,
    /// this operation also requires permissions for the following Amazon EC2 actions: </para>
    /// <ul> <li> <para> <c>ec2:DescribeSubnets</c> </para> </li> <li> <para> <c>ec2:DescribeNetworkInterfaces</c>
    /// </para> </li> <li> <para> <c>ec2:CreateNetworkInterface</c> </para> </li> </ul>
    /// </summary>
    public partial class CreateMountTargetRequest : AmazonElasticFileSystemRequest
    {
        /// <summary>
        /// Gets and sets the property FileSystemId. 
        /// <para>
        /// The ID of the file system for which to create the mount target.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 128)]
        public string FileSystemId { get; set; }

        /// <summary>
        /// Checks to see if the FileSystemId property is set.
        /// </summary>
        internal bool IsSetFileSystemId() => this.FileSystemId != null;

        /// <summary>
        /// Gets and sets the property IpAddress. 
        /// <para>
        /// If the <c>IpAddressType</c> for the mount target is IPv4 ( <c>IPV4_ONLY</c> or <c>DUAL_STACK</c>),
        /// then specify the IPv4 address to use. If you do not specify an <c>IpAddress</c>, then
        /// Amazon EFS selects an unused IP address from the subnet specified for <c>SubnetId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 7, Max = 15)]
        public string IpAddress { get; set; }

        /// <summary>
        /// Checks to see if the IpAddress property is set.
        /// </summary>
        internal bool IsSetIpAddress() => this.IpAddress != null;

        /// <summary>
        /// Gets and sets the property IpAddressType. 
        /// <para>
        /// The IP address type for the mount target. The possible values are <c>IPV4_ONLY</c>
        /// (only IPv4 addresses), <c>IPV6_ONLY</c> (only IPv6 addresses), and <c>DUAL_STACK</c>
        /// (dual-stack, both IPv4 and IPv6 addresses). If you don’t specify an <c>IpAddressType</c>,
        /// then <c>IPV4_ONLY</c> is used.
        /// </para>
        ///  <note> 
        /// <para>
        /// The <c>IPAddressType</c> must match the IP type of the subnet. Additionally, the <c>IPAddressType</c>
        /// parameter overrides the value set as the default IP address for the subnet in the
        /// VPC. For example, if the <c>IPAddressType</c> is <c>IPV4_ONLY</c> and <c>AssignIpv6AddressOnCreation</c>
        /// is <c>true</c>, then IPv4 is used for the mount target. For more information, see
        /// <a href="https://docs.aws.amazon.com/vpc/latest/userguide/subnet-public-ip.html">Modify
        /// the IP addressing attributes of your subnet</a>.
        /// </para>
        ///  </note>
        /// </summary>
        public IpAddressType IpAddressType { get; set; }

        /// <summary>
        /// Checks to see if the IpAddressType property is set.
        /// </summary>
        internal bool IsSetIpAddressType() => this.IpAddressType != null;

        /// <summary>
        /// Gets and sets the property Ipv6Address. 
        /// <para>
        /// If the <c>IPAddressType</c> for the mount target is IPv6 (<c>IPV6_ONLY</c> or <c>DUAL_STACK</c>),
        /// then specify the IPv6 address to use. If you do not specify an <c>Ipv6Address</c>,
        /// then Amazon EFS selects an unused IP address from the subnet specified for <c>SubnetId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 39)]
        public string Ipv6Address { get; set; }

        /// <summary>
        /// Checks to see if the Ipv6Address property is set.
        /// </summary>
        internal bool IsSetIpv6Address() => this.Ipv6Address != null;

        /// <summary>
        /// Gets and sets the property SecurityGroups. 
        /// <para>
        /// VPC security group IDs, of the form <c>sg-xxxxxxxx</c>. These must be for the same
        /// VPC as the subnet specified. The maximum number of security groups depends on account
        /// quota. For more information, see <a href="https://docs.aws.amazon.com/vpc/latest/userguide/amazon-vpc-limits.html">Amazon
        /// VPC Quotas</a> in the <i>Amazon VPC User Guide</i> (see the <b>Security Groups</b>
        /// table). If you don't specify a security group, then Amazon EFS uses the default security
        /// group for the subnet's VPC.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<string> SecurityGroups { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SecurityGroups property is set.
        /// </summary>
        internal bool IsSetSecurityGroups() => this.SecurityGroups != null && (this.SecurityGroups.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SubnetId. 
        /// <para>
        /// The ID of the subnet to add the mount target in. For One Zone file systems, use the
        /// subnet that is associated with the file system's Availability Zone. The subnet type
        /// must be the same type as the <c>IpAddressType</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 15, Max = 47)]
        public string SubnetId { get; set; }

        /// <summary>
        /// Checks to see if the SubnetId property is set.
        /// </summary>
        internal bool IsSetSubnetId() => this.SubnetId != null;
    }
}
