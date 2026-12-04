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
    /// This is the response object from the CompleteMultipartUpload operation.
    /// </summary>
    public partial class CompleteMultipartUploadResponse : AmazonWebServiceResponse
    {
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
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the bucket that contains the newly created object. Does not return the
        /// access point ARN or access point alias if used.
        /// </para>
        ///  <note> 
        /// <para>
        /// Access points are not supported by directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property ChecksumCRC32. 
        /// <para>
        /// The Base64 encoded, 32-bit <c>CRC32 checksum</c> of the object. This checksum is only
        /// present if the checksum was uploaded with the object. When you use an API operation
        /// on an object that was uploaded using multipart uploads, this value may not be a direct
        /// checksum value of the full object. Instead, it's a calculation based on the checksum
        /// values of each individual part. For more information about how checksums are calculated
        /// with multipart uploads, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html#large-object-checksums">
        /// Checking object integrity</a> in the <i>Amazon S3 User Guide</i>.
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
        /// The Base64 encoded, 32-bit <c>CRC32C</c> checksum of the object. This checksum is
        /// only present if the checksum was uploaded with the object. When you use an API operation
        /// on an object that was uploaded using multipart uploads, this value may not be a direct
        /// checksum value of the full object. Instead, it's a calculation based on the checksum
        /// values of each individual part. For more information about how checksums are calculated
        /// with multipart uploads, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html#large-object-checksums">
        /// Checking object integrity</a> in the <i>Amazon S3 User Guide</i>.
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
        /// This header can be used as a data integrity check to verify that the data received
        /// is the same data that was originally sent. This header specifies the Base64 encoded,
        /// 64-bit <c>CRC64NVME</c> checksum of the object. The <c>CRC64NVME</c> checksum is always
        /// a full object checksum. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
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
        /// The Base64 encoded, 128-bit <c>MD5</c> digest of the object. For more information,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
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
        /// The Base64 encoded, 160-bit <c>SHA1</c> digest of the object. This checksum is only
        /// present if the checksum was uploaded with the object. When you use the API operation
        /// on an object that was uploaded using multipart uploads, this value may not be a direct
        /// checksum value of the full object. Instead, it's a calculation based on the checksum
        /// values of each individual part. For more information about how checksums are calculated
        /// with multipart uploads, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html#large-object-checksums">
        /// Checking object integrity</a> in the <i>Amazon S3 User Guide</i>.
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
        /// The Base64 encoded, 256-bit <c>SHA256</c> digest of the object. This checksum is only
        /// present if the checksum was uploaded with the object. When you use an API operation
        /// on an object that was uploaded using multipart uploads, this value may not be a direct
        /// checksum value of the full object. Instead, it's a calculation based on the checksum
        /// values of each individual part. For more information about how checksums are calculated
        /// with multipart uploads, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html#large-object-checksums">
        /// Checking object integrity</a> in the <i>Amazon S3 User Guide</i>.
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
        /// The Base64 encoded, 512-bit <c>SHA512</c> digest of the object. For more information,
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
        /// Gets and sets the property ChecksumType. 
        /// <para>
        /// The checksum type, which determines how part-level checksums are combined to create
        /// an object-level checksum for multipart objects. You can use this header as a data
        /// integrity check to verify that the checksum type that is received is the same checksum
        /// type that was specified during the <c>CreateMultipartUpload</c> request. For more
        /// information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity in the Amazon S3 User Guide</a>.
        /// </para>
        /// </summary>
        public ChecksumType ChecksumType { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumType property is set.
        /// </summary>
        internal bool IsSetChecksumType() => this.ChecksumType != null;

        /// <summary>
        /// Gets and sets the property ChecksumXXHASH128. 
        /// <para>
        /// The Base64 encoded, 128-bit <c>XXHASH128</c> checksum of the object. For more information,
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
        /// The Base64 encoded, 64-bit <c>XXHASH3</c> checksum of the object. For more information,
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
        /// The Base64 encoded, 64-bit <c>XXHASH64</c> checksum of the object. For more information,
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
        /// Gets and sets the property ETag. 
        /// <para>
        /// Entity tag that identifies the newly created object's data. Objects with different
        /// object data will have different entity tags. The entity tag is an opaque string. The
        /// entity tag may or may not be an MD5 digest of the object data. If the entity tag is
        /// not an MD5 digest of the object data, it will contain one or more nonhexadecimal characters
        /// and/or will consist of less than 32 or more than 32 hexadecimal digits. For more information
        /// about how the entity tag is calculated, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
        /// object integrity</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        public string ETag { get; set; }

        /// <summary>
        /// Checks to see if the ETag property is set.
        /// </summary>
        internal bool IsSetETag() => this.ETag != null;

        /// <summary>
        /// Gets and sets the property Expiration. 
        /// <para>
        /// If the object expiration is configured, this will contain the expiration date (<c>expiry-date</c>)
        /// and rule ID (<c>rule-id</c>). The value of <c>rule-id</c> is URL-encoded.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public Expiration Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration != null;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// The object key of the newly created object.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property Location. 
        /// <para>
        /// The URI that identifies the newly created object.
        /// </para>
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Checks to see if the Location property is set.
        /// </summary>
        internal bool IsSetLocation() => this.Location != null;

        /// <summary>
        /// Gets and sets the property RequestCharged.
        /// </summary>
        public RequestCharged RequestCharged { get; set; }

        /// <summary>
        /// Checks to see if the RequestCharged property is set.
        /// </summary>
        internal bool IsSetRequestCharged() => this.RequestCharged != null;

        /// <summary>
        /// Gets and sets the property ServerSideEncryptionKeyManagementServiceKeyId. 
        /// <para>
        /// If present, indicates the ID of the KMS key that was used for object encryption.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public string ServerSideEncryptionKeyManagementServiceKeyId { get; set; }

        /// <summary>
        /// Checks to see if the ServerSideEncryptionKeyManagementServiceKeyId property is set.
        /// </summary>
        internal bool IsSetServerSideEncryptionKeyManagementServiceKeyId() => this.ServerSideEncryptionKeyManagementServiceKeyId != null;

        /// <summary>
        /// Gets and sets the property ServerSideEncryptionMethod. 
        /// <para>
        /// The server-side encryption algorithm used when storing this object in Amazon S3.
        /// </para>
        ///  <note> 
        /// <para>
        /// When accessing data stored in Amazon FSx file systems using S3 access points, the
        /// only valid server side encryption option is <c>aws:fsx</c>.
        /// </para>
        ///  </note> 
        /// <para>
        /// 
        /// </para>
        /// </summary>
        public ServerSideEncryptionMethod ServerSideEncryptionMethod { get; set; }

        /// <summary>
        /// Checks to see if the ServerSideEncryptionMethod property is set.
        /// </summary>
        internal bool IsSetServerSideEncryptionMethod() => this.ServerSideEncryptionMethod != null;

        /// <summary>
        /// Gets and sets the property VersionId. 
        /// <para>
        /// Version ID of the newly created object, in case the bucket has versioning turned on.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string VersionId { get; set; }

        /// <summary>
        /// Checks to see if the VersionId property is set.
        /// </summary>
        internal bool IsSetVersionId() => this.VersionId != null;
    }
}
