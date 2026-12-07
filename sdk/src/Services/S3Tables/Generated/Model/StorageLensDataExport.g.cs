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
    /// The properties of your S3 Storage Lens metrics export, including the destinations,
    /// schema, and format. You must specify at least one destination.
    /// </summary>
    public partial class StorageLensDataExport
    {
        /// <summary>
        /// Gets and sets the property CloudWatchMetrics. 
        /// <para>
        /// Specifies whether S3 Storage Lens publishes metrics to Amazon CloudWatch.
        /// </para>
        /// </summary>
        public StorageLensConfigurationItem CloudWatchMetrics { get; set; }

        /// <summary>
        /// Checks to see if the CloudWatchMetrics property is set.
        /// </summary>
        internal bool IsSetCloudWatchMetrics() => this.CloudWatchMetrics != null;

        /// <summary>
        /// Gets and sets the property S3BucketDestination. 
        /// <para>
        /// The general purpose bucket that S3 Storage Lens exports metrics files to.
        /// </para>
        /// </summary>
        public S3BucketDestination S3BucketDestination { get; set; }

        /// <summary>
        /// Checks to see if the S3BucketDestination property is set.
        /// </summary>
        internal bool IsSetS3BucketDestination() => this.S3BucketDestination != null;

        /// <summary>
        /// Gets and sets the property StorageLensTableDestination. 
        /// <para>
        /// Specifies whether S3 Storage Lens exports metrics to read-only tables in the Amazon
        /// Web Services managed table bucket <c>aws-s3</c>.
        /// </para>
        /// </summary>
        public StorageLensTableDestination StorageLensTableDestination { get; set; }

        /// <summary>
        /// Checks to see if the StorageLensTableDestination property is set.
        /// </summary>
        internal bool IsSetStorageLensTableDestination() => this.StorageLensTableDestination != null;
    }
}
