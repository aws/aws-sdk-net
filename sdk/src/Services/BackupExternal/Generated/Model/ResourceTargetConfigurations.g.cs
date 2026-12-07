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
    /// The default backup configurations for resource targets associated with a resource
    /// provider, by target type.
    /// </summary>
    public partial class ResourceTargetConfigurations
    {
        /// <summary>
        /// Gets and sets the property MssqlDatabase. The default backup configuration for a Microsoft
        /// SQL Server database.
        /// </summary>
        public ResourceTargetConfigurationForMssqlDatabase MssqlDatabase { get; set; }

        /// <summary>
        /// Checks to see if the MssqlDatabase property is set.
        /// </summary>
        internal bool IsSetMssqlDatabase() => this.MssqlDatabase != null;

        /// <summary>
        /// Gets and sets the property NasFilesystem. The default backup configuration for a network-attached
        /// storage (NAS) filesystem.
        /// </summary>
        public ResourceTargetConfigurationForNasFilesystem NasFilesystem { get; set; }

        /// <summary>
        /// Checks to see if the NasFilesystem property is set.
        /// </summary>
        internal bool IsSetNasFilesystem() => this.NasFilesystem != null;

        /// <summary>
        /// Gets and sets the property OracledbDatabase. The default backup configuration for
        /// an Oracle database.
        /// </summary>
        public ResourceTargetConfigurationForOracledbDatabase OracledbDatabase { get; set; }

        /// <summary>
        /// Checks to see if the OracledbDatabase property is set.
        /// </summary>
        internal bool IsSetOracledbDatabase() => this.OracledbDatabase != null;

        /// <summary>
        /// Gets and sets the property ServerFilesystem. The default backup configuration for
        /// a server filesystem.
        /// </summary>
        public ResourceTargetConfigurationForServerFilesystem ServerFilesystem { get; set; }

        /// <summary>
        /// Checks to see if the ServerFilesystem property is set.
        /// </summary>
        internal bool IsSetServerFilesystem() => this.ServerFilesystem != null;

        /// <summary>
        /// Gets and sets the property VmwareVm. The default backup configuration for a VMware
        /// virtual machine.
        /// </summary>
        public ResourceTargetConfigurationForVmwareVm VmwareVm { get; set; }

        /// <summary>
        /// Checks to see if the VmwareVm property is set.
        /// </summary>
        internal bool IsSetVmwareVm() => this.VmwareVm != null;
    }
}
