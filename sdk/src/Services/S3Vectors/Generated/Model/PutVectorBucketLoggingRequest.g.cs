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

namespace Amazon.S3Vectors.Model
{
    /// <summary>
    /// Container for the parameters to the PutVectorBucketLogging operation. Sets, updates,
    /// or removes the server access logging configuration for a vector bucket. When logging
    /// is enabled, Amazon S3 delivers a record of the requests made to the vector bucket
    /// and its vector indexes to the target general purpose bucket that you specify. To disable
    /// logging, call this operation with an empty <c>vectorBucketLoggingStatus</c>. For more
    /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-vectors-server-logs.html">Server
    /// access logging for vector buckets</a> in the <i>Amazon Simple Storage Service User
    /// Guide</i>. <para> To specify the vector bucket, use either the vector bucket name
    /// or the vector bucket Amazon Resource Name (ARN). </para> <para> When you enable or
    /// update logging, <c>PutVectorBucketLogging</c> checks that the target bucket is in
    /// the same Amazon Web Services Region and owned by the same Amazon Web Services account
    /// as the vector bucket, doesn't use SSE-KMS or DSSE-KMS default encryption, and doesn't
    /// have S3 Object Lock enabled. If a check fails, the request returns a <c>ValidationException</c>
    /// that identifies the failed requirement. </para> <dl> <dt>Permissions</dt> <dd> <para>
    /// You must have the <c>s3vectors:PutVectorBucketLogging</c> permission to use this operation.
    /// </para> <para> To enable or update logging, you also need the <c>s3:ListBucket</c>,
    /// <c>s3:GetBucketLocation</c>, <c>s3:GetEncryptionConfiguration</c>, and <c>s3:GetBucketObjectLockConfiguration</c>
    /// permissions on the target bucket. S3 Vectors uses your permissions to check the target
    /// bucket requirements. </para> <para> To deliver logs, the target bucket must have a
    /// bucket policy that grants <c>s3:PutObject</c> to the logging service principal (<c>logging.s3.amazonaws.com</c>).
    /// If you enable logging with the Amazon Web Services SDKs, the Amazon Web Services CLI,
    /// or the S3 Vectors API, you must add this bucket policy. For more information, see
    /// <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-vectors-server-logs.html">Server
    /// access logging for vector buckets</a> in the <i>Amazon Simple Storage Service User
    /// Guide</i>. </para> </dd> </dl>
    /// </summary>
    public partial class PutVectorBucketLoggingRequest : AmazonS3VectorsRequest
    {
        /// <summary>
        /// Gets and sets the property VectorBucketArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the vector bucket. Specify either <c>vectorBucketName</c>
        /// or <c>vectorBucketArn</c>.
        /// </para>
        /// </summary>
        public string VectorBucketArn { get; set; }

        /// <summary>
        /// Checks to see if the VectorBucketArn property is set.
        /// </summary>
        internal bool IsSetVectorBucketArn() => this.VectorBucketArn != null;

        /// <summary>
        /// Gets and sets the property VectorBucketLoggingStatus. 
        /// <para>
        /// The logging status to apply to the vector bucket. To disable logging, specify an empty
        /// <c>vectorBucketLoggingStatus</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public VectorBucketLoggingStatus VectorBucketLoggingStatus { get; set; }

        /// <summary>
        /// Checks to see if the VectorBucketLoggingStatus property is set.
        /// </summary>
        internal bool IsSetVectorBucketLoggingStatus() => this.VectorBucketLoggingStatus != null;

        /// <summary>
        /// Gets and sets the property VectorBucketName. 
        /// <para>
        /// The name of the vector bucket. Specify either <c>vectorBucketName</c> or <c>vectorBucketArn</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string VectorBucketName { get; set; }

        /// <summary>
        /// Checks to see if the VectorBucketName property is set.
        /// </summary>
        internal bool IsSetVectorBucketName() => this.VectorBucketName != null;
    }
}
