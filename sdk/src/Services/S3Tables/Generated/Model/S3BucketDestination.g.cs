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
    /// A general purpose bucket that S3 Storage Lens exports daily metrics files to. The
    /// bucket policy must allow S3 Storage Lens for Tables to write the export files to the
    /// bucket.
    /// </summary>
    public partial class S3BucketDestination
    {
        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// The ID of the account that owns the bucket.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string AccountId { get; set; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId() => this.AccountId != null;

        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the bucket, such as <c>arn:aws:s3:::amzn-s3-demo-bucket</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 1024)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property Encryption. 
        /// <para>
        /// The server-side encryption for the export files. To use SSE-KMS, set <c>sseAlgorithm</c>
        /// to <c>aws:kms</c> and specify <c>kmsKeyArn</c>. The KMS key must be in the same Region
        /// as the configuration.
        /// </para>
        /// </summary>
        public EncryptionConfiguration Encryption { get; set; }

        /// <summary>
        /// Checks to see if the Encryption property is set.
        /// </summary>
        internal bool IsSetEncryption() => this.Encryption != null;

        /// <summary>
        /// Gets and sets the property Format. 
        /// <para>
        /// The format of the export files.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public StorageLensOutputFormat Format { get; set; }

        /// <summary>
        /// Checks to see if the Format property is set.
        /// </summary>
        internal bool IsSetFormat() => this.Format != null;

        /// <summary>
        /// Gets and sets the property OutputSchemaVersion. 
        /// <para>
        /// The schema version of the export files.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public StorageLensOutputSchemaVersion OutputSchemaVersion { get; set; }

        /// <summary>
        /// Checks to see if the OutputSchemaVersion property is set.
        /// </summary>
        internal bool IsSetOutputSchemaVersion() => this.OutputSchemaVersion != null;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// The prefix in the bucket where S3 Storage Lens delivers the export files.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string Prefix { get; set; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix() => this.Prefix != null;
    }
}
