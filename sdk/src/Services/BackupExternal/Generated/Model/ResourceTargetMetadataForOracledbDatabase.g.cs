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
    /// Contains metadata about an Oracle database.
    /// </summary>
    public partial class ResourceTargetMetadataForOracledbDatabase
    {
        /// <summary>
        /// Gets and sets the property DatabaseIdentifier. The identifier of the database.
        /// </summary>
        public string DatabaseIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseIdentifier property is set.
        /// </summary>
        internal bool IsSetDatabaseIdentifier() => this.DatabaseIdentifier != null;

        /// <summary>
        /// Gets and sets the property DatabaseName. The name of the database.
        /// </summary>
        public string DatabaseName { get; set; }

        /// <summary>
        /// Checks to see if the DatabaseName property is set.
        /// </summary>
        internal bool IsSetDatabaseName() => this.DatabaseName != null;

        /// <summary>
        /// Gets and sets the property LogicalSizeInBytes. The logical size of the database, in
        /// bytes.
        /// </summary>
        public long? LogicalSizeInBytes { get; set; }

        /// <summary>
        /// Checks to see if the LogicalSizeInBytes property is set.
        /// </summary>
        internal bool IsSetLogicalSizeInBytes() => this.LogicalSizeInBytes.HasValue;

        /// <summary>
        /// Gets and sets the property SoftwareVersion. The software version of the Oracle database.
        /// </summary>
        public string SoftwareVersion { get; set; }

        /// <summary>
        /// Checks to see if the SoftwareVersion property is set.
        /// </summary>
        internal bool IsSetSoftwareVersion() => this.SoftwareVersion != null;

        /// <summary>
        /// Gets and sets the property TransparentDataEncryptionEnabled. Specifies whether transparent
        /// data encryption is enabled for the database.
        /// </summary>
        public bool? TransparentDataEncryptionEnabled { get; set; }

        /// <summary>
        /// Checks to see if the TransparentDataEncryptionEnabled property is set.
        /// </summary>
        internal bool IsSetTransparentDataEncryptionEnabled() => this.TransparentDataEncryptionEnabled.HasValue;
    }
}
