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

namespace Amazon.S3Tables.Model
{
    /// <summary>
    /// An Amazon S3 Storage Lens for Tables configuration.
    /// </summary>
    public partial class StorageLensConfiguration
    {
        /// <summary>
        /// Gets and sets the property AdvancedMetricsCategories. 
        /// <para>
        /// The metrics categories that S3 Storage Lens collects advanced metrics for. Every configuration
        /// includes the basic storage metrics. Advanced metrics are optional and incur charges.
        /// To collect only the basic storage metrics, specify an empty list. Each category can
        /// appear in the list only once. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>StorageMetrics</c> - How much data your tables store, such as meterable bytes
        /// and file counts by Apache Iceberg file type (data files, delete files, metadata files,
        /// and manifest files), and each table's maintenance settings. Specify this category
        /// to collect the advanced storage metrics in addition to the basic storage metrics.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ActivityMetrics</c> - How your tables are accessed, such as request counts by
        /// request type, bytes uploaded and downloaded, error counts by status code, and request
        /// latency.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>MaintenanceMetrics</c> - What managed table maintenance did, such as the outcomes
        /// of compaction, unreferenced file removal, and snapshot expiration, including the files
        /// that each operation removed and any errors that occurred.
        /// </para>
        ///  </li> </ul>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true)]
        public List<string> AdvancedMetricsCategories { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AdvancedMetricsCategories property is set.
        /// </summary>
        internal bool IsSetAdvancedMetricsCategories() => this.AdvancedMetricsCategories != null && (this.AdvancedMetricsCategories.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AwsOrg. 
        /// <para>
        /// The Amazon Web Services organization for an organization-level configuration. To create
        /// an organization-level configuration, you must send the request from the organization's
        /// management account or from a delegated administrator account for S3 Storage Lens,
        /// and trusted access for S3 Storage Lens must be enabled in Amazon Web Services Organizations.
        /// An organization-level configuration can't include or exclude specific table buckets.
        /// </para>
        /// </summary>
        public StorageLensAwsOrg AwsOrg { get; set; }

        /// <summary>
        /// Checks to see if the AwsOrg property is set.
        /// </summary>
        internal bool IsSetAwsOrg() => this.AwsOrg != null;

        /// <summary>
        /// Gets and sets the property DataExport. 
        /// <para>
        /// The properties of your S3 Storage Lens metrics export, including the destinations,
        /// schema, and format. If you specify <c>dataExport</c>, you must specify at least one
        /// destination.
        /// </para>
        /// </summary>
        public StorageLensDataExport DataExport { get; set; }

        /// <summary>
        /// Checks to see if the DataExport property is set.
        /// </summary>
        internal bool IsSetDataExport() => this.DataExport != null;

        /// <summary>
        /// Gets and sets the property Exclude. 
        /// <para>
        /// The table buckets and Regions to exclude from the configuration. You can specify <c>include</c>
        /// or <c>exclude</c>, but not both. If you specify <c>exclude</c>, it must contain at
        /// least one table bucket or Region.
        /// </para>
        /// </summary>
        public StorageLensScope Exclude { get; set; }

        /// <summary>
        /// Checks to see if the Exclude property is set.
        /// </summary>
        internal bool IsSetExclude() => this.Exclude != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The ID of the S3 Storage Lens configuration. In a <c>PutStorageLensConfiguration</c>
        /// request, it must match <c>storageLensId</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Include. 
        /// <para>
        /// The table buckets and Regions to include in the configuration. You can specify <c>include</c>
        /// or <c>exclude</c>, but not both. If you specify <c>include</c>, it must contain at
        /// least one table bucket or Region.
        /// </para>
        /// </summary>
        public StorageLensScope Include { get; set; }

        /// <summary>
        /// Checks to see if the Include property is set.
        /// </summary>
        internal bool IsSetInclude() => this.Include != null;

        /// <summary>
        /// Gets and sets the property IsEnabled. 
        /// <para>
        /// Specifies whether the S3 Storage Lens configuration is enabled.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Checks to see if the IsEnabled property is set.
        /// </summary>
        internal bool IsSetIsEnabled() => this.IsEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property StorageLensArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the S3 Storage Lens configuration, such as <c>arn:aws:s3tables:us-east-1:111122223333:storage-lens/example-configuration</c>.
        /// This property is read-only. S3 Storage Lens ignores it in a <c>PutStorageLensConfiguration</c>
        /// request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 4, Max = 1024)]
        public string StorageLensArn { get; set; }

        /// <summary>
        /// Checks to see if the StorageLensArn property is set.
        /// </summary>
        internal bool IsSetStorageLensArn() => this.StorageLensArn != null;
    }
}
