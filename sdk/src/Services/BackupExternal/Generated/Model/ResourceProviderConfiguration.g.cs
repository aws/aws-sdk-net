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
    /// The configuration for a resource provider, according to its type.
    /// </summary>
    public partial class ResourceProviderConfiguration
    {
        /// <summary>
        /// Gets and sets the property MssqlServer. The configuration for a Microsoft SQL Server.
        /// </summary>
        public ResourceProviderConfigurationForMssqlServer MssqlServer { get; set; }

        /// <summary>
        /// Checks to see if the MssqlServer property is set.
        /// </summary>
        internal bool IsSetMssqlServer() => this.MssqlServer != null;

        /// <summary>
        /// Gets and sets the property NasShare. The configuration for a network-attached storage
        /// (NAS) share.
        /// </summary>
        public ResourceProviderConfigurationForNasShare NasShare { get; set; }

        /// <summary>
        /// Checks to see if the NasShare property is set.
        /// </summary>
        internal bool IsSetNasShare() => this.NasShare != null;

        /// <summary>
        /// Gets and sets the property OracledbCluster. The configuration for an Oracle database
        /// cluster.
        /// </summary>
        public ResourceProviderConfigurationForOracledbCluster OracledbCluster { get; set; }

        /// <summary>
        /// Checks to see if the OracledbCluster property is set.
        /// </summary>
        internal bool IsSetOracledbCluster() => this.OracledbCluster != null;

        /// <summary>
        /// Gets and sets the property OracledbServer. The configuration for an Oracle database
        /// server.
        /// </summary>
        public ResourceProviderConfigurationForOracledbServer OracledbServer { get; set; }

        /// <summary>
        /// Checks to see if the OracledbServer property is set.
        /// </summary>
        internal bool IsSetOracledbServer() => this.OracledbServer != null;

        /// <summary>
        /// Gets and sets the property ServerHost. The configuration for a server host.
        /// </summary>
        public ResourceProviderConfigurationForServerHost ServerHost { get; set; }

        /// <summary>
        /// Checks to see if the ServerHost property is set.
        /// </summary>
        internal bool IsSetServerHost() => this.ServerHost != null;

        /// <summary>
        /// Gets and sets the property VmwareEsxi. The configuration for a VMware ESXi host.
        /// </summary>
        public ResourceProviderConfigurationForVmwareEsxi VmwareEsxi { get; set; }

        /// <summary>
        /// Checks to see if the VmwareEsxi property is set.
        /// </summary>
        internal bool IsSetVmwareEsxi() => this.VmwareEsxi != null;

        /// <summary>
        /// Gets and sets the property VmwareVcenter. The configuration for a VMware vCenter Server.
        /// </summary>
        public ResourceProviderConfigurationForVmwareVcenter VmwareVcenter { get; set; }

        /// <summary>
        /// Checks to see if the VmwareVcenter property is set.
        /// </summary>
        internal bool IsSetVmwareVcenter() => this.VmwareVcenter != null;
    }
}
