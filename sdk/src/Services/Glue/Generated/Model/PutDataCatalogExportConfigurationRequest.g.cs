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
    /// Container for the parameters to the PutDataCatalogExportConfiguration operation. Creates
    /// or updates the export configuration for the Glue Data Catalog. Use this operation
    /// to enable or disable the export of catalog metadata to S3 Tables.
    /// </summary>
    public partial class PutDataCatalogExportConfigurationRequest : AmazonGlueRequest
    {
        /// <summary>
        /// Gets and sets the property Assets. 
        /// <para>
        /// The export setting for asset metadata. Set <c>S3TablesExport</c> to <c>ENABLED</c>
        /// to start exporting asset metadata to S3 Tables, or to <c>DISABLED</c> to stop exporting.
        /// </para>
        /// </summary>
        public AssetsExport Assets { get; set; }

        /// <summary>
        /// Checks to see if the Assets property is set.
        /// </summary>
        internal bool IsSetAssets() => this.Assets != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DataQuality. 
        /// <para>
        /// The export setting for data quality results. Set <c>S3TablesExport</c> to <c>ENABLED</c>
        /// to start exporting Glue Data Quality results to tables in the same <c>aws-catalog</c>
        /// table bucket and with the same encryption configuration as the catalog metadata export,
        /// or to <c>DISABLED</c> to stop exporting. Results produced before the export is enabled
        /// are not exported.
        /// </para>
        /// </summary>
        public DataQualityExport DataQuality { get; set; }

        /// <summary>
        /// Checks to see if the DataQuality property is set.
        /// </summary>
        internal bool IsSetDataQuality() => this.DataQuality != null;

        /// <summary>
        /// Gets and sets the property Lineage. 
        /// <para>
        /// The export setting for lineage events. Set <c>S3TablesExport</c> to <c>ENABLED</c>
        /// to start exporting lineage events to the <c>lineage.events</c> table in the same <c>aws-catalog</c>
        /// table bucket and with the same encryption configuration as the catalog metadata export,
        /// or to <c>DISABLED</c> to stop exporting.
        /// </para>
        /// </summary>
        public LineageExport Lineage { get; set; }

        /// <summary>
        /// Checks to see if the Lineage property is set.
        /// </summary>
        internal bool IsSetLineage() => this.Lineage != null;

        /// <summary>
        /// Gets and sets the property S3TablesConfiguration. 
        /// <para>
        /// The S3 Tables configuration for the export. The encryption configuration applies only
        /// when Glue creates the table bucket that holds the exported catalog metadata. If not
        /// specified, the default encryption settings are used.
        /// </para>
        /// </summary>
        public S3TablesConfiguration S3TablesConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the S3TablesConfiguration property is set.
        /// </summary>
        internal bool IsSetS3TablesConfiguration() => this.S3TablesConfiguration != null;
    }
}
