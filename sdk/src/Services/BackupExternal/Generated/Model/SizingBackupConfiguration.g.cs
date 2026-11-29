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
    /// The backup configuration for a workload used to calculate appliance sizing recommendations.
    /// </summary>
    public partial class SizingBackupConfiguration
    {
        /// <summary>
        /// Gets and sets the property MssqlDatabase. The backup configuration for a Microsoft
        /// SQL Server database workload.
        /// </summary>
        public SizingDatabaseBackupConfiguration MssqlDatabase { get; set; }

        /// <summary>
        /// Checks to see if the MssqlDatabase property is set.
        /// </summary>
        internal bool IsSetMssqlDatabase() => this.MssqlDatabase != null;

        /// <summary>
        /// Gets and sets the property Nas. The backup configuration for a network-attached storage
        /// (NAS) workload.
        /// </summary>
        public SizingNasBackupConfiguration Nas { get; set; }

        /// <summary>
        /// Checks to see if the Nas property is set.
        /// </summary>
        internal bool IsSetNas() => this.Nas != null;

        /// <summary>
        /// Gets and sets the property OracleDatabase. The backup configuration for an Oracle
        /// database workload.
        /// </summary>
        public SizingDatabaseBackupConfiguration OracleDatabase { get; set; }

        /// <summary>
        /// Checks to see if the OracleDatabase property is set.
        /// </summary>
        internal bool IsSetOracleDatabase() => this.OracleDatabase != null;

        /// <summary>
        /// Gets and sets the property PhysicalServer. The backup configuration for a physical
        /// server workload.
        /// </summary>
        public SizingStandardBackupConfiguration PhysicalServer { get; set; }

        /// <summary>
        /// Checks to see if the PhysicalServer property is set.
        /// </summary>
        internal bool IsSetPhysicalServer() => this.PhysicalServer != null;

        /// <summary>
        /// Gets and sets the property VmwareVm. The backup configuration for a VMware virtual
        /// machine workload.
        /// </summary>
        public SizingStandardBackupConfiguration VmwareVm { get; set; }

        /// <summary>
        /// Checks to see if the VmwareVm property is set.
        /// </summary>
        internal bool IsSetVmwareVm() => this.VmwareVm != null;
    }
}
