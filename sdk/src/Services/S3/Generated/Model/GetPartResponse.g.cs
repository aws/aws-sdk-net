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
    /// This is the response object from the GetPart operation.
    /// </summary>
    public partial class GetPartResponse : StreamResponse
    {
        /// <summary>
        /// Gets and sets the property AcceptRanges. 
        /// <para>
        /// Indicates that a range of bytes was specified in the request.
        /// </para>
        /// </summary>
        public string AcceptRanges { get; set; }

        /// <summary>
        /// Checks to see if the AcceptRanges property is set.
        /// </summary>
        internal bool IsSetAcceptRanges() => this.AcceptRanges != null;

        /// <summary>
        /// Gets and sets the property BucketKeyEnabled. 
        /// <para>
        /// Indicates whether the multipart upload uses an S3 Bucket Key for server-side encryption
        /// with Key Management Service (KMS) keys (SSE-KMS).
        /// </para>
        /// </summary>
        public bool? BucketKeyEnabled { get; set; }

        /// <summary>
        /// Checks to see if the BucketKeyEnabled property is set.
        /// </summary>
        internal bool IsSetBucketKeyEnabled() => this.BucketKeyEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property ChecksumCRC32. 
        /// <para>
        /// The Base64 encoded, 32-bit <c>CRC32</c> checksum of the part. This checksum is only
        /// present if the checksum was uploaded with the object. For more information, see <a
        /// href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public string ChecksumCRC32 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumCRC32 property is set.
        /// </summary>
        internal bool IsSetChecksumCRC32() => this.ChecksumCRC32 != null;

        /// <summary>
        /// Gets and sets the property ChecksumCRC32C. 
        /// <para>
        /// The Base64 encoded, 32-bit <c>CRC32C</c> checksum of the part. This checksum is only
        /// present if the checksum was uploaded with the object. For more information, see <a
        /// href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public string ChecksumCRC32C { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumCRC32C property is set.
        /// </summary>
        internal bool IsSetChecksumCRC32C() => this.ChecksumCRC32C != null;

        /// <summary>
        /// Gets and sets the property ChecksumCRC64NVME. 
        /// <para>
        /// The Base64 encoded, 64-bit <c>CRC64NVME</c> checksum of the part. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public string ChecksumCRC64NVME { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumCRC64NVME property is set.
        /// </summary>
        internal bool IsSetChecksumCRC64NVME() => this.ChecksumCRC64NVME != null;

        /// <summary>
        /// Gets and sets the property ChecksumMD5. 
        /// <para>
        /// The Base64 encoded, 128-bit <c>MD5</c> digest of the part. For more information, see
        /// <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public string ChecksumMD5 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumMD5 property is set.
        /// </summary>
        internal bool IsSetChecksumMD5() => this.ChecksumMD5 != null;

        /// <summary>
        /// Gets and sets the property ChecksumSHA1. 
        /// <para>
        /// The Base64 encoded, 160-bit <c>SHA1</c> digest of the part. This checksum is only
        /// present if the checksum was uploaded with the object. For more information, see <a
        /// href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public string ChecksumSHA1 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumSHA1 property is set.
        /// </summary>
        internal bool IsSetChecksumSHA1() => this.ChecksumSHA1 != null;

        /// <summary>
        /// Gets and sets the property ChecksumSHA256. 
        /// <para>
        /// The Base64 encoded, 256-bit <c>SHA256</c> digest of the part. This checksum is only
        /// present if the checksum was uploaded with the object. For more information, see <a
        /// href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public string ChecksumSHA256 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumSHA256 property is set.
        /// </summary>
        internal bool IsSetChecksumSHA256() => this.ChecksumSHA256 != null;

        /// <summary>
        /// Gets and sets the property ChecksumSHA512. 
        /// <para>
        /// The Base64 encoded, 512-bit <c>SHA512</c> digest of the part. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public string ChecksumSHA512 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumSHA512 property is set.
        /// </summary>
        internal bool IsSetChecksumSHA512() => this.ChecksumSHA512 != null;

        /// <summary>
        /// Gets and sets the property ChecksumXXHASH128. 
        /// <para>
        /// The Base64 encoded, 128-bit <c>XXHASH128</c> checksum of the part. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public string ChecksumXXHASH128 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumXXHASH128 property is set.
        /// </summary>
        internal bool IsSetChecksumXXHASH128() => this.ChecksumXXHASH128 != null;

        /// <summary>
        /// Gets and sets the property ChecksumXXHASH3. 
        /// <para>
        /// The Base64 encoded, 64-bit <c>XXHASH3</c> checksum of the part. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public string ChecksumXXHASH3 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumXXHASH3 property is set.
        /// </summary>
        internal bool IsSetChecksumXXHASH3() => this.ChecksumXXHASH3 != null;

        /// <summary>
        /// Gets and sets the property ChecksumXXHASH64. 
        /// <para>
        /// The Base64 encoded, 64-bit <c>XXHASH64</c> checksum of the part. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public string ChecksumXXHASH64 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumXXHASH64 property is set.
        /// </summary>
        internal bool IsSetChecksumXXHASH64() => this.ChecksumXXHASH64 != null;

        /// <summary>
        /// Gets and sets the property ContentRange. 
        /// <para>
        /// The portion of the part that was returned in the response.
        /// </para>
        /// </summary>
        public string ContentRange { get; set; }

        /// <summary>
        /// Checks to see if the ContentRange property is set.
        /// </summary>
        internal bool IsSetContentRange() => this.ContentRange != null;

        /// <summary>
        /// Gets and sets the property ETag. 
        /// <para>
        /// The entity tag of the part.
        /// </para>
        /// </summary>
        public string ETag { get; set; }

        /// <summary>
        /// Checks to see if the ETag property is set.
        /// </summary>
        internal bool IsSetETag() => this.ETag != null;

        /// <summary>
        /// Gets and sets the property MultipartUploadStatus. 
        /// <para>
        /// The status of the multipart upload. Possible values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>IN_PROGRESS</c> - <c>CompleteMultipartUpload</c> has not been called. The part
        /// data exists, and can be overwritten by a subsequent <c>UploadPart</c> call with the
        /// same part number.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>COMPLETED</c> - <c>CompleteMultipartUpload</c> has been called. The part data
        /// is immutable, and the full object exists.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public MultipartUploadStatus MultipartUploadStatus { get; set; }

        /// <summary>
        /// Checks to see if the MultipartUploadStatus property is set.
        /// </summary>
        internal bool IsSetMultipartUploadStatus() => this.MultipartUploadStatus != null;

        /// <summary>
        /// Gets and sets the property RequestCharged.
        /// </summary>
        public RequestCharged RequestCharged { get; set; }

        /// <summary>
        /// Checks to see if the RequestCharged property is set.
        /// </summary>
        internal bool IsSetRequestCharged() => this.RequestCharged != null;

        /// <summary>
        /// Gets and sets the property SSEKMSKeyId. 
        /// <para>
        /// If present, indicates the ID of the KMS key that was used for object encryption.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string SSEKMSKeyId { get; set; }

        /// <summary>
        /// Checks to see if the SSEKMSKeyId property is set.
        /// </summary>
        internal bool IsSetSSEKMSKeyId() => this.SSEKMSKeyId != null;

        /// <summary>
        /// Gets and sets the property ServerSideEncryption. 
        /// <para>
        /// The server-side encryption algorithm used when storing this multipart upload in Amazon
        /// S3.
        /// </para>
        /// </summary>
        public ServerSideEncryptionMethod ServerSideEncryption { get; set; }

        /// <summary>
        /// Checks to see if the ServerSideEncryption property is set.
        /// </summary>
        internal bool IsSetServerSideEncryption() => this.ServerSideEncryption != null;

        /// <summary>
        /// Gets and sets the property StorageClass. 
        /// <para>
        /// Provides storage class information about where this part is stored.
        /// </para>
        ///  
        /// <para>
        /// For in-progress multipart uploads, this header can return any of the valid values
        /// listed for this header.
        /// </para>
        ///  <note> 
        /// <para>
        /// For completed multipart uploads, <c>GetPart</c> doesn't support the <c>GLACIER</c>,
        /// <c>DEEP_ARCHIVE</c>, or objects in the Archive Access tier or Deep Archive Access
        /// tier of the <c>INTELLIGENT_TIERING</c> storage classes.
        /// </para>
        ///  </note>
        /// </summary>
        public S3StorageClass StorageClass { get; set; }

        /// <summary>
        /// Checks to see if the StorageClass property is set.
        /// </summary>
        internal bool IsSetStorageClass() => this.StorageClass != null;

        /// <summary>
        /// Gets and sets the property VersionId. 
        /// <para>
        /// Version ID of the object.
        /// </para>
        /// </summary>
        public string VersionId { get; set; }

        /// <summary>
        /// Checks to see if the VersionId property is set.
        /// </summary>
        internal bool IsSetVersionId() => this.VersionId != null;
    }
}
