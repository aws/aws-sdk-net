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
    /// Container for the parameters to the PutBucketDefaultStorageClass operation. <note>
    /// <para> This operation is not supported for directory buckets. </para> </note> <para>
    /// Sets the default storage class of the general purpose bucket. Amazon S3 uses the default
    /// storage class for new objects that you write to the bucket without the <c>x-amz-storage-class</c>
    /// request header. A storage class that you specify on the write request takes precedence
    /// over the bucket default. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/bucket-default-storage-class.html">Setting
    /// the default storage class for a bucket</a> in the <i>Amazon S3 User Guide</i>. </para>
    /// <para> Changing the default storage class applies only to objects that you write after
    /// you change it. Amazon S3 doesn't change the storage class of objects that are already
    /// in the bucket. There is no operation to delete the default storage class. To revert
    /// the bucket to its original default, set the storage class to <c>STANDARD</c>. </para>
    /// <para> To use this operation, you must have the <c>s3:PutBucketDefaultStorageClass</c>
    /// permission. </para> <para> The following operations are related to <c>PutBucketDefaultStorageClass</c>:
    /// </para> <ul> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_GetBucketDefaultStorageClass.html">GetBucketDefaultStorageClass</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_PutObject.html">PutObject</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CopyObject.html">CopyObject</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateMultipartUpload.html">CreateMultipartUpload</a>
    /// </para> </li> </ul>
    /// </summary>
    public partial class PutBucketDefaultStorageClassRequest : AmazonWebServiceRequest
    {
        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the general purpose bucket.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property ChecksumAlgorithm. 
        /// <para>
        /// Indicates the algorithm that you want Amazon S3 to use to create the checksum. For
        /// more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">
        /// Checking object integrity</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public ChecksumAlgorithm ChecksumAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumAlgorithm property is set.
        /// </summary>
        internal bool IsSetChecksumAlgorithm() => this.ChecksumAlgorithm != null;

        /// <summary>
        /// Gets and sets the property ContentMD5. 
        /// <para>
        /// The MD5 hash of the <c>PutBucketDefaultStorageClass</c> request body.
        /// </para>
        ///  
        /// <para>
        /// For requests made using the Amazon Web Services Command Line Interface (CLI) or Amazon
        /// Web Services SDKs, this field is calculated automatically.
        /// </para>
        /// </summary>
        public string ContentMD5 { get; set; }

        /// <summary>
        /// Checks to see if the ContentMD5 property is set.
        /// </summary>
        internal bool IsSetContentMD5() => this.ContentMD5 != null;

        /// <summary>
        /// Gets and sets the property DefaultStorageClassConfiguration. 
        /// <para>
        /// The configuration that specifies the default storage class of the general purpose
        /// bucket.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DefaultStorageClassConfiguration DefaultStorageClassConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the DefaultStorageClassConfiguration property is set.
        /// </summary>
        internal bool IsSetDefaultStorageClassConfiguration() => this.DefaultStorageClassConfiguration != null;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner. 
        /// <para>
        /// The Amazon Web Services account ID of the general purpose bucket's owner.
        /// </para>
        /// </summary>
        public string ExpectedBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner() => this.ExpectedBucketOwner != null;
    }
}
