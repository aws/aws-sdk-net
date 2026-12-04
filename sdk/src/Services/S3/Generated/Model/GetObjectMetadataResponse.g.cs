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
    /// This is the response object from the GetObjectMetadata operation.
    /// </summary>
    public partial class GetObjectMetadataResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AcceptRanges. 
        /// <para>
        /// Indicates that a range of bytes was specified.
        /// </para>
        /// </summary>
        public string AcceptRanges { get; set; }

        /// <summary>
        /// Checks to see if the AcceptRanges property is set.
        /// </summary>
        internal bool IsSetAcceptRanges() => this.AcceptRanges != null;

        /// <summary>
        /// Gets and sets the property ArchiveStatus. 
        /// <para>
        /// The archive state of the head object.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public ArchiveStatus ArchiveStatus { get; set; }

        /// <summary>
        /// Checks to see if the ArchiveStatus property is set.
        /// </summary>
        internal bool IsSetArchiveStatus() => this.ArchiveStatus != null;

        /// <summary>
        /// Gets and sets the property BucketKeyEnabled. 
        /// <para>
        /// Indicates whether the object uses an S3 Bucket Key for server-side encryption with
        /// Key Management Service (KMS) keys (SSE-KMS).
        /// </para>
        /// </summary>
        public bool? BucketKeyEnabled { get; set; }

        /// <summary>
        /// Checks to see if the BucketKeyEnabled property is set.
        /// </summary>
        internal bool IsSetBucketKeyEnabled() => this.BucketKeyEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property CacheControl. 
        /// <para>
        /// Specifies caching behavior along the request/reply chain.
        /// </para>
        /// </summary>
        public string CacheControl { get; set; }

        /// <summary>
        /// Checks to see if the CacheControl property is set.
        /// </summary>
        internal bool IsSetCacheControl() => this.CacheControl != null;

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
        /// The Base64 encoded, 64-bit <c>CRC64NVME</c> checksum of the object. For more information,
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
        /// an object-level checksum for multipart objects. You can use this header response to
        /// verify that the checksum type that is received is the same checksum type that was
        /// specified in <c>CreateMultipartUpload</c> request. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/checking-object-integrity.html">Checking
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
        /// Gets and sets the property ContentDisposition. 
        /// <para>
        /// Specifies presentational information for the object.
        /// </para>
        /// </summary>
        public string ContentDisposition { get; set; }

        /// <summary>
        /// Checks to see if the ContentDisposition property is set.
        /// </summary>
        internal bool IsSetContentDisposition() => this.ContentDisposition != null;

        /// <summary>
        /// Gets and sets the property ContentEncoding. 
        /// <para>
        /// Indicates what content encodings have been applied to the object and thus what decoding
        /// mechanisms must be applied to obtain the media-type referenced by the Content-Type
        /// header field.
        /// </para>
        /// </summary>
        public string ContentEncoding { get; set; }

        /// <summary>
        /// Checks to see if the ContentEncoding property is set.
        /// </summary>
        internal bool IsSetContentEncoding() => this.ContentEncoding != null;

        /// <summary>
        /// Gets and sets the property ContentRange. 
        /// <para>
        /// The portion of the object returned in the response for a <c>GET</c> request.
        /// </para>
        /// </summary>
        public string ContentRange { get; set; }

        /// <summary>
        /// Checks to see if the ContentRange property is set.
        /// </summary>
        internal bool IsSetContentRange() => this.ContentRange != null;

        /// <summary>
        /// Gets and sets the property ContentType. 
        /// <para>
        /// A standard MIME type describing the format of the object data.
        /// </para>
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// Checks to see if the ContentType property is set.
        /// </summary>
        internal bool IsSetContentType() => this.ContentType != null;

        /// <summary>
        /// Gets and sets the property ETag. 
        /// <para>
        /// An entity tag (ETag) is an opaque identifier assigned by a web server to a specific
        /// version of a resource found at a URL.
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
        /// If the object expiration is configured (see <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_PutBucketLifecycleConfiguration.html">
        /// <c>PutBucketLifecycleConfiguration</c> </a>), the response includes this header. It
        /// includes the <c>expiry-date</c> and <c>rule-id</c> key-value pairs providing object
        /// expiration information. The value of the <c>rule-id</c> is URL-encoded.
        /// </para>
        ///  <note> 
        /// <para>
        /// Object expiration information is not returned in directory buckets and this header
        /// returns the value "<c>NotImplemented</c>" in all responses for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public Expiration Expiration { get; set; }

        /// <summary>
        /// Checks to see if the Expiration property is set.
        /// </summary>
        internal bool IsSetExpiration() => this.Expiration != null;

        /// <summary>
        /// Gets and sets the property LastModified. 
        /// <para>
        /// Date and time when the object was last modified.
        /// </para>
        /// </summary>
        public DateTime? LastModified { get; set; }

        /// <summary>
        /// Checks to see if the LastModified property is set.
        /// </summary>
        internal bool IsSetLastModified() => this.LastModified.HasValue;

        /// <summary>
        /// Gets and sets the property MissingMeta. 
        /// <para>
        /// This is set to the number of metadata entries not returned in <c>x-amz-meta</c> headers.
        /// This can happen if you create metadata using an API like SOAP that supports more flexible
        /// metadata than the REST API. For example, using SOAP, you can create metadata whose
        /// values are not legal HTTP headers.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public int? MissingMeta { get; set; }

        /// <summary>
        /// Checks to see if the MissingMeta property is set.
        /// </summary>
        internal bool IsSetMissingMeta() => this.MissingMeta.HasValue;

        /// <summary>
        /// Gets and sets the property ObjectLockEventHold. 
        /// <para>
        /// The event hold status for this object. This header is only returned if the requester
        /// has the <c>s3:GetObjectRetention</c> permission.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public ObjectLockEventHold ObjectLockEventHold { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockEventHold property is set.
        /// </summary>
        internal bool IsSetObjectLockEventHold() => this.ObjectLockEventHold != null;

        /// <summary>
        /// Gets and sets the property ObjectLockEventHoldDurationDays. 
        /// <para>
        /// The event hold duration in days for this object. Only returned when the event hold
        /// is enabled.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public int? ObjectLockEventHoldDurationDays { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockEventHoldDurationDays property is set.
        /// </summary>
        internal bool IsSetObjectLockEventHoldDurationDays() => this.ObjectLockEventHoldDurationDays.HasValue;

        /// <summary>
        /// Gets and sets the property ObjectLockEventHoldDurationYears. 
        /// <para>
        /// The event hold duration in years for this object. Only returned when the event hold
        /// is enabled.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public int? ObjectLockEventHoldDurationYears { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockEventHoldDurationYears property is set.
        /// </summary>
        internal bool IsSetObjectLockEventHoldDurationYears() => this.ObjectLockEventHoldDurationYears.HasValue;

        /// <summary>
        /// Gets and sets the property ObjectLockLegalHoldStatus. 
        /// <para>
        /// Specifies whether a legal hold is in effect for this object. This header is only returned
        /// if the requester has the <c>s3:GetObjectLegalHold</c> permission. This header is not
        /// returned if the specified version of this object has never had a legal hold applied.
        /// For more information about S3 Object Lock, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/object-lock.html">Object
        /// Lock</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public ObjectLockLegalHoldStatus ObjectLockLegalHoldStatus { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockLegalHoldStatus property is set.
        /// </summary>
        internal bool IsSetObjectLockLegalHoldStatus() => this.ObjectLockLegalHoldStatus != null;

        /// <summary>
        /// Gets and sets the property ObjectLockMode. 
        /// <para>
        /// The Object Lock mode, if any, that's in effect for this object. This header is only
        /// returned if the requester has the <c>s3:GetObjectRetention</c> permission. For more
        /// information about S3 Object Lock, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/object-lock.html">Object
        /// Lock</a>. 
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public ObjectLockMode ObjectLockMode { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockMode property is set.
        /// </summary>
        internal bool IsSetObjectLockMode() => this.ObjectLockMode != null;

        /// <summary>
        /// Gets and sets the property ObjectLockRetainUntilDate. 
        /// <para>
        /// The date and time when the Object Lock retention period expires. This header is only
        /// returned if the requester has the <c>s3:GetObjectRetention</c> permission.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public DateTime? ObjectLockRetainUntilDate { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockRetainUntilDate property is set.
        /// </summary>
        internal bool IsSetObjectLockRetainUntilDate() => this.ObjectLockRetainUntilDate.HasValue;

        /// <summary>
        /// Gets and sets the property PartsCount. 
        /// <para>
        /// The count of parts this object has. This value is only returned if you specify <c>partNumber</c>
        /// in your request and the object was uploaded as a multipart upload.
        /// </para>
        /// </summary>
        public int? PartsCount { get; set; }

        /// <summary>
        /// Checks to see if the PartsCount property is set.
        /// </summary>
        internal bool IsSetPartsCount() => this.PartsCount.HasValue;

        /// <summary>
        /// Gets and sets the property ReplicationStatus. 
        /// <para>
        /// Amazon S3 can return this header if your request involves a bucket that is either
        /// a source or a destination in a replication rule.
        /// </para>
        ///  
        /// <para>
        /// In replication, you have a source bucket on which you configure replication and destination
        /// bucket or buckets where Amazon S3 stores object replicas. When you request an object
        /// (<c>GetObject</c>) or object metadata (<c>HeadObject</c>) from these buckets, Amazon
        /// S3 will return the <c>x-amz-replication-status</c> header in the response as follows:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <b>If requesting an object from the source bucket</b>, Amazon S3 will return the
        /// <c>x-amz-replication-status</c> header if the object in your request is eligible for
        /// replication.
        /// </para>
        ///  
        /// <para>
        ///  For example, suppose that in your replication configuration, you specify object prefix
        /// <c>TaxDocs</c> requesting Amazon S3 to replicate objects with key prefix <c>TaxDocs</c>.
        /// Any objects you upload with this key name prefix, for example <c>TaxDocs/document1.pdf</c>,
        /// are eligible for replication. For any object request with this key name prefix, Amazon
        /// S3 will return the <c>x-amz-replication-status</c> header with value PENDING, COMPLETED
        /// or FAILED indicating object replication status.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <b>If requesting an object from a destination bucket</b>, Amazon S3 will return the
        /// <c>x-amz-replication-status</c> header with value REPLICA if the object in your request
        /// is a replica that Amazon S3 created and there is no replica modification replication
        /// in progress.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <b>When replicating objects to multiple destination buckets</b>, the <c>x-amz-replication-status</c>
        /// header acts differently. The header of the source object will only return a value
        /// of COMPLETED when replication is successful to all destinations. The header will remain
        /// at value PENDING until replication has completed for all destinations. If one or more
        /// destinations fails replication the header will return FAILED. 
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/NotificationHowTo.html">Replication</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public ReplicationStatus ReplicationStatus { get; set; }

        /// <summary>
        /// Checks to see if the ReplicationStatus property is set.
        /// </summary>
        internal bool IsSetReplicationStatus() => this.ReplicationStatus != null;

        /// <summary>
        /// Gets and sets the property RequestCharged.
        /// </summary>
        public RequestCharged RequestCharged { get; set; }

        /// <summary>
        /// Checks to see if the RequestCharged property is set.
        /// </summary>
        internal bool IsSetRequestCharged() => this.RequestCharged != null;

        /// <summary>
        /// Gets and sets the property ServerSideEncryptionCustomerProvidedKeyMD5. 
        /// <para>
        /// If server-side encryption with a customer-provided encryption key was requested, the
        /// response will include this header to provide the round-trip message integrity verification
        /// of the customer-provided encryption key.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string ServerSideEncryptionCustomerProvidedKeyMD5 { get; set; }

        /// <summary>
        /// Checks to see if the ServerSideEncryptionCustomerProvidedKeyMD5 property is set.
        /// </summary>
        internal bool IsSetServerSideEncryptionCustomerProvidedKeyMD5() => this.ServerSideEncryptionCustomerProvidedKeyMD5 != null;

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
        /// Gets and sets the property StorageClass. 
        /// <para>
        /// Provides storage class information of the object. Amazon S3 returns this header for
        /// all objects except for S3 Standard storage class objects.
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/storage-class-intro.html">Storage
        /// Classes</a>.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets </b> - Directory buckets only support <c>EXPRESS_ONEZONE</c>
        /// (the S3 Express One Zone storage class) in Availability Zones and <c>ONEZONE_IA</c>
        /// (the S3 One Zone-Infrequent Access storage class) in Dedicated Local Zones.
        /// </para>
        ///  </note>
        /// </summary>
        public S3StorageClass StorageClass { get; set; }

        /// <summary>
        /// Checks to see if the StorageClass property is set.
        /// </summary>
        internal bool IsSetStorageClass() => this.StorageClass != null;

        /// <summary>
        /// Gets and sets the property TagsCount. 
        /// <para>
        /// The number of tags, if any, on the object, when you have the relevant permission to
        /// read object tags.
        /// </para>
        ///  
        /// <para>
        /// You can use <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_GetObjectTagging.html">GetObjectTagging</a>
        /// to retrieve the tag set associated with an object.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public int? TagsCount { get; set; }

        /// <summary>
        /// Checks to see if the TagsCount property is set.
        /// </summary>
        internal bool IsSetTagsCount() => this.TagsCount.HasValue;

        /// <summary>
        /// Gets and sets the property VersionId. 
        /// <para>
        /// Version ID of the object.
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

        /// <summary>
        /// Gets and sets the property WebsiteRedirectLocation. 
        /// <para>
        /// If the bucket is configured as a website, redirects requests for this object to another
        /// object in the same bucket or to an external URL. Amazon S3 stores the value of this
        /// header in the object metadata.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string WebsiteRedirectLocation { get; set; }

        /// <summary>
        /// Checks to see if the WebsiteRedirectLocation property is set.
        /// </summary>
        internal bool IsSetWebsiteRedirectLocation() => this.WebsiteRedirectLocation != null;
    }
}
