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
    /// Configuration for synchronizing lineage from the external data source.
    /// </summary>
    public partial class LineageSyncConfiguration
    {
        /// <summary>
        /// Gets and sets the property ManagedCrawlerDetails. 
        /// <para>
        /// Details of the managed crawler that performs lineage synchronization.
        /// </para>
        /// </summary>
        public ManagedCrawlerDetails ManagedCrawlerDetails { get; set; }

        /// <summary>
        /// Checks to see if the ManagedCrawlerDetails property is set.
        /// </summary>
        internal bool IsSetManagedCrawlerDetails() => this.ManagedCrawlerDetails != null;

        /// <summary>
        /// Gets and sets the property RefreshIntervalMinutes. 
        /// <para>
        /// How often lineage is synchronized, in minutes. The minimum is 1440 (one day) and the
        /// maximum is 10080 (seven days).
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1440, Max = 10080)]
        public int? RefreshIntervalMinutes { get; set; }

        /// <summary>
        /// Checks to see if the RefreshIntervalMinutes property is set.
        /// </summary>
        internal bool IsSetRefreshIntervalMinutes() => this.RefreshIntervalMinutes.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Whether lineage synchronization is <c>ENABLED</c> or <c>DISABLED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SyncStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
