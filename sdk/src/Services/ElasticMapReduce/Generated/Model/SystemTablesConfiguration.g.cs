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
    /// The system tables configuration to apply to one Amazon EMR platform.
    /// </summary>
    public partial class SystemTablesConfiguration
    {
        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// The encryption of the system tables. Valid only when <c>Mode</c> is <c>ALL</c>. System
        /// tables are shared across platforms, so a <c>KmsKeyArn</c> that you specify for any
        /// platform applies to every platform that the request enables, and all platforms that
        /// specify a key must use the same <c>KmsKeyArn</c>.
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
        /// The system tables to enable for the platform.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SystemTablesSelection SystemTables { get; set; }

        /// <summary>
        /// Checks to see if the SystemTables property is set.
        /// </summary>
        internal bool IsSetSystemTables() => this.SystemTables != null;
    }
}
