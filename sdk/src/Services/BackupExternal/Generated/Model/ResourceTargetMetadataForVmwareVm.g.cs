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
    /// Contains metadata about a VMware virtual machine.
    /// </summary>
    public partial class ResourceTargetMetadataForVmwareVm
    {
        /// <summary>
        /// Gets and sets the property GuestOsType. The type of guest operating system on the
        /// virtual machine.
        /// </summary>
        public string GuestOsType { get; set; }

        /// <summary>
        /// Checks to see if the GuestOsType property is set.
        /// </summary>
        internal bool IsSetGuestOsType() => this.GuestOsType != null;

        /// <summary>
        /// Gets and sets the property IpAddress. The IP address of the virtual machine.
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Checks to see if the IpAddress property is set.
        /// </summary>
        internal bool IsSetIpAddress() => this.IpAddress != null;

        /// <summary>
        /// Gets and sets the property LogicalSizeInBytes. The logical size of the virtual machine,
        /// in bytes.
        /// </summary>
        public long? LogicalSizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the LogicalSizeInBytes property is set.
        /// </summary>
        internal bool IsSetLogicalSizeInBytes() => this.LogicalSizeInBytes.HasValue;

        /// <summary>
        /// Gets and sets the property ResourcePoolPath. The path of the resource pool that contains
        /// the virtual machine.
        /// </summary>
        public string ResourcePoolPath { get; set; }

        /// <summary>
        /// Checks to see if the ResourcePoolPath property is set.
        /// </summary>
        internal bool IsSetResourcePoolPath() => this.ResourcePoolPath != null;

        /// <summary>
        /// Gets and sets the property VirtualHardwareVersion. The virtual hardware version of
        /// the virtual machine.
        /// </summary>
        public string VirtualHardwareVersion { get; set; }

        /// <summary>
        /// Checks to see if the VirtualHardwareVersion property is set.
        /// </summary>
        internal bool IsSetVirtualHardwareVersion() => this.VirtualHardwareVersion != null;

        /// <summary>
        /// Gets and sets the property VmFolderPath. The path of the folder that contains the
        /// virtual machine.
        /// </summary>
        public string VmFolderPath { get; set; }

        /// <summary>
        /// Checks to see if the VmFolderPath property is set.
        /// </summary>
        internal bool IsSetVmFolderPath() => this.VmFolderPath != null;

        /// <summary>
        /// Gets and sets the property VmMoId.
        /// </summary>
        [AWSProperty(Min = 1, Max = 32)]
        public string VmMoId { get; set; }

        /// <summary>
        /// Checks to see if the VmMoId property is set.
        /// </summary>
        internal bool IsSetVmMoId() => this.VmMoId != null;

        /// <summary>
        /// Gets and sets the property VmName. The name of the virtual machine.
        /// </summary>
        public string VmName { get; set; }

        /// <summary>
        /// Checks to see if the VmName property is set.
        /// </summary>
        internal bool IsSetVmName() => this.VmName != null;

        /// <summary>
        /// Gets and sets the property VmwareToolsStatus. The status of VMware Tools on the virtual
        /// machine.
        /// </summary>
        public string VmwareToolsStatus { get; set; }

        /// <summary>
        /// Checks to see if the VmwareToolsStatus property is set.
        /// </summary>
        internal bool IsSetVmwareToolsStatus() => this.VmwareToolsStatus != null;
    }
}
