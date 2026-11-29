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
    /// Configures S3 Storage Lens to export metrics to read-only Apache Iceberg tables in
    /// the Amazon Web Services managed table bucket <c>aws-s3</c> in your account. This stores
    /// your metrics in a structured, queryable table format.
    /// </summary>
    public partial class StorageLensTableDestination
    {
        /// <summary>
        /// Gets and sets the property Encryption. 
        /// <para>
        /// The server-side encryption for the tables that S3 Storage Lens exports metrics to.
        /// To use SSE-KMS, set <c>sseAlgorithm</c> to <c>aws:kms</c> and specify <c>kmsKeyArn</c>.
        /// The KMS key must be in the same Region as the configuration. After S3 Storage Lens
        /// creates the tables, you can't change their encryption.
        /// </para>
        /// </summary>
        public EncryptionConfiguration Encryption { get; set; }

        /// <summary>
        /// Checks to see if the Encryption property is set.
        /// </summary>
        internal bool IsSetEncryption() => this.Encryption != null;

        /// <summary>
        /// Gets and sets the property IsEnabled. 
        /// <para>
        /// Specifies whether the export to tables is enabled. When set to <c>true</c>, S3 Storage
        /// Lens exports metrics to tables in addition to any other destinations that you configure.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public bool? IsEnabled { get; set; }

        /// <summary>
        /// Checks to see if the IsEnabled property is set.
        /// </summary>
        internal bool IsSetIsEnabled() => this.IsEnabled.HasValue;
    }
}
