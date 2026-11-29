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

namespace Amazon.Glue.Model
{
    /// <summary>
    /// Configures how a federated catalog is kept in sync with its external data source.
    /// </summary>
    public partial class SyncConfiguration
    {
        /// <summary>
        /// Gets and sets the property AssetsSyncConfiguration. 
        /// <para>
        /// Configuration for synchronizing assets, such as databases and tables.
        /// </para>
        /// </summary>
        public AssetsSyncConfiguration AssetsSyncConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AssetsSyncConfiguration property is set.
        /// </summary>
        internal bool IsSetAssetsSyncConfiguration() => this.AssetsSyncConfiguration != null;

        /// <summary>
        /// Gets and sets the property LineageSyncConfiguration. 
        /// <para>
        /// Configuration for synchronizing lineage.
        /// </para>
        /// </summary>
        public LineageSyncConfiguration LineageSyncConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the LineageSyncConfiguration property is set.
        /// </summary>
        internal bool IsSetLineageSyncConfiguration() => this.LineageSyncConfiguration != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The ARN of the IAM role that Glue assumes to synchronize the federated catalog.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;
    }
}
