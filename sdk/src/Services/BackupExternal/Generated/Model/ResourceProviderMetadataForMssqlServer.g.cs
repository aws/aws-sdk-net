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
    /// Contains metadata about a Microsoft SQL Server.
    /// </summary>
    public partial class ResourceProviderMetadataForMssqlServer
    {
        /// <summary>
        /// Gets and sets the property DatabaseCount. The number of databases on the resource
        /// provider.
        /// </summary>
        public int? DatabaseCount { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseCount property is set.
        /// </summary>
        internal bool IsSetDatabaseCount() => this.DatabaseCount.HasValue;

        /// <summary>
        /// Gets and sets the property InstanceCount. The number of Microsoft SQL Server instances
        /// on the resource provider.
        /// </summary>
        [AWSProperty(Min = 0)]
        public int? InstanceCount { get; set; }

        /// <summary>
        /// Checks to see if the InstanceCount property is set.
        /// </summary>
        internal bool IsSetInstanceCount() => this.InstanceCount.HasValue;

        /// <summary>
        /// Gets and sets the property OsName. The name of the operating system on the resource
        /// provider.
        /// </summary>
        public string OsName { get; set; }

        /// <summary>
        /// Checks to see if the OsName property is set.
        /// </summary>
        internal bool IsSetOsName() => this.OsName != null;

        /// <summary>
        /// Gets and sets the property OsType. The type of operating system on the resource provider.
        /// </summary>
        public string OsType { get; set; }

        /// <summary>
        /// Checks to see if the OsType property is set.
        /// </summary>
        internal bool IsSetOsType() => this.OsType != null;
    }
}
