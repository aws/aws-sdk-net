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
    /// Contains information about a disk attached to an appliance node.
    /// </summary>
    public partial class ListDisksDiskSummary
    {
        /// <summary>
        /// Gets and sets the property AssociatedAt. The date and time that the disk was associated
        /// with the appliance node.
        /// </summary>
        public DateTime? AssociatedAt { get; set; }

        /// <summary>
        /// Checks to see if the AssociatedAt property is set.
        /// </summary>
        internal bool IsSetAssociatedAt() => this.AssociatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property DevicePath. The device path of the disk on the appliance
        /// node.
        /// </summary>
        [AWSProperty(Required = true)]
        public string DevicePath { get; set; }

        /// <summary>
        /// Checks to see if the DevicePath property is set.
        /// </summary>
        internal bool IsSetDevicePath() => this.DevicePath != null;

        /// <summary>
        /// Gets and sets the property DiskIdentifier. The identifier of the disk attached to
        /// the appliance node.
        /// </summary>
        [AWSProperty(Required = true)]
        public string DiskIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DiskIdentifier property is set.
        /// </summary>
        internal bool IsSetDiskIdentifier() => this.DiskIdentifier != null;

        /// <summary>
        /// Gets and sets the property DiskType. The type of storage provided by the disk.
        /// </summary>
        public DiskType DiskType { get; set; }

        /// <summary>
        /// Checks to see if the DiskType property is set.
        /// </summary>
        internal bool IsSetDiskType() => this.DiskType != null;

        /// <summary>
        /// Gets and sets the property SizeInBytes. The size of the disk, in bytes.
        /// </summary>
        [AWSProperty(Required = true)]
        public long? SizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the SizeInBytes property is set.
        /// </summary>
        internal bool IsSetSizeInBytes() => this.SizeInBytes.HasValue;

        /// <summary>
        /// Gets and sets the property Status. The association status of the disk.
        /// </summary>
        [AWSProperty(Required = true)]
        public DiskStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
