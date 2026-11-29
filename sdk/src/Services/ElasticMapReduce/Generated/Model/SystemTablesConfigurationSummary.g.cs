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

namespace Amazon.ElasticMapReduce.Model
{
    /// <summary>
    /// The current system tables configuration of one Amazon EMR platform, with the status
    /// of each system table.
    /// </summary>
    public partial class SystemTablesConfigurationSummary
    {
        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// The encryption of the system tables. Present only when the tables are encrypted with
        /// a customer managed KMS key.
        /// </para>
        /// </summary>
        public SystemTablesEncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property Platform. 
        /// <para>
        /// The platform that the configuration applies to.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SystemTablesPlatform Platform { get; set; }

        /// <summary>
        /// Checks to see if the Platform property is set.
        /// </summary>
        internal bool IsSetPlatform() => this.Platform != null;

        /// <summary>
        /// Gets and sets the property SystemTables. 
        /// <para>
        /// The system tables that are enabled for the platform. <c>Mode</c> is <c>ALL</c> when
        /// the platform's tables are enabled and <c>NONE</c> otherwise.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SystemTablesSelection SystemTables { get; set; }

        /// <summary>
        /// Checks to see if the SystemTables property is set.
        /// </summary>
        internal bool IsSetSystemTables() => this.SystemTables != null;

        /// <summary>
        /// Gets and sets the property Tables. 
        /// <para>
        /// The status of each system table type for the platform, including table types that
        /// the platform doesn't enable.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 10)]
        public List<SystemTable> Tables { get; set; } = AWSConfigs.InitializeCollections ? new List<SystemTable>() : null;

        /// <summary>
        /// Checks to see if the Tables property is set.
        /// </summary>
        internal bool IsSetTables() => this.Tables != null && (this.Tables.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
