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
    /// Container for the parameters to the CreateMountSession operation. Creates a mount
    /// session for an Amazon EFS file system and returns a set of endpoints that you can
    /// use to mount the file system. Each endpoint includes an IP address, a port, and a
    /// mount token that a client presents when it connects to the endpoint. <para> To create
    /// a mount session, the file system's lifecycle state must be <c>available</c>. For more
    /// information, see <a>DescribeFileSystems</a>. </para> <para> This operation requires
    /// permissions for the <c>elasticfilesystem:CreateMountSession</c> action. </para>
    /// </summary>
    public partial class CreateMountSessionRequest : AmazonElasticFileSystemRequest
    {
        /// <summary>
        /// Gets and sets the property FileSystemId. 
        /// <para>
        /// The ID of the file system for which to create the mount session.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 128)]
        public string FileSystemId { get; set; }

        /// <summary>
        /// Checks to see if the FileSystemId property is set.
        /// </summary>
        internal bool IsSetFileSystemId() => this.FileSystemId != null;

        /// <summary>
        /// Gets and sets the property NetworkOrigin. 
        /// <para>
        /// Indicates whether the client connects to the file system from within the Amazon Web
        /// Services Cloud (<c>AWS_NETWORK</c>). External network (<c>EXTERNAL_NETWORK</c>) connections
        /// are not supported.
        /// </para>
        /// </summary>
        public NetworkOrigin NetworkOrigin { get; set; }

        /// <summary>
        /// Checks to see if the NetworkOrigin property is set.
        /// </summary>
        internal bool IsSetNetworkOrigin() => this.NetworkOrigin != null;

        /// <summary>
        /// Gets and sets the property PreferredAvailabilityZoneId. 
        /// <para>
        /// The ID of the Availability Zone (for example, <c>use1-az1</c>) in which you prefer
        /// the returned endpoints to be located. The Availability Zone must be in the same Amazon
        /// Web Services Region as the file system. This preference is best effort: if Amazon
        /// EFS can't provide an endpoint in the preferred Availability Zone, it returns endpoints
        /// in another Availability Zone instead of failing the request. If you don't specify
        /// a value, Amazon EFS returns endpoints without an Availability Zone preference.
        /// </para>
        /// </summary>
        public string PreferredAvailabilityZoneId { get; set; }

        /// <summary>
        /// Checks to see if the PreferredAvailabilityZoneId property is set.
        /// </summary>
        internal bool IsSetPreferredAvailabilityZoneId() => this.PreferredAvailabilityZoneId != null;
    }
}
