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

namespace Amazon.S3.Model
{
    /// <summary>
    /// If <c>SSEKMS</c> is specified for <c>ObjectEncryption</c>, this data type specifies
    /// the Amazon Web Services KMS key Amazon Resource Name (ARN) to use and whether to use
    /// an S3 Bucket Key for server-side encryption using Key Management Service (KMS) keys
    /// (SSE-KMS).
    /// </summary>
    public partial class SSEKMSEncryption
    {
        /// <summary>
        /// Gets and sets the property BucketKeyEnabled. 
        /// <para>
        ///  Specifies whether Amazon S3 should use an S3 Bucket Key for object encryption with
        /// server-side encryption using Key Management Service (KMS) keys (SSE-KMS). If this
        /// value isn't specified, it defaults to <c>false</c>. Setting this value to <c>true</c>
        /// causes Amazon S3 to use an S3 Bucket Key for object encryption with SSE-KMS. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/bucket-key.html">
        /// Using Amazon S3 Bucket Keys</a> in the <i>Amazon S3 User Guide</i>. 
        /// </para>
        ///  
        /// <para>
        /// Valid Values: <c>true</c> | <c>false</c> 
        /// </para>
        /// </summary>
        public bool? BucketKeyEnabled { get; set; }

        /// <summary>
        /// Checks to see if the BucketKeyEnabled property is set.
        /// </summary>
        internal bool IsSetBucketKeyEnabled() => this.BucketKeyEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property KMSKeyArn. 
        /// <para>
        ///  Specifies the Amazon Web Services KMS key Amazon Resource Name (ARN) to use for the
        /// updated server-side encryption type. Required if <c>ObjectEncryption</c> specifies
        /// <c>SSEKMS</c>. 
        /// </para>
        ///  <note> 
        /// <para>
        /// You must specify the full Amazon Web Services KMS key ARN. The KMS key ID and KMS
        /// key alias aren't supported.
        /// </para>
        ///  </note> 
        /// <para>
        /// Pattern: (<c>arn:aws[-a-z0-9]*:kms:[-a-z0-9]*:[0-9]{12}:key/.+</c>)
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 20, Max = 2048)]
        public string KMSKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KMSKeyArn property is set.
        /// </summary>
        internal bool IsSetKMSKeyArn() => this.KMSKeyArn != null;
    }
}
