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
    /// Container for the parameters to the PutObjectAnnotation operation. Attaches an annotation
    /// to an Amazon S3 object. An annotation is a named payload of 1 byte to 1 MiB that you
    /// can associate with a specific object or object version. Each object can have up to
    /// 1,000 annotations. <para> For annotation naming rules and restrictions, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/annotations-overview.html">Annotation
    /// naming guidelines</a> in the <i>Amazon S3 User Guide</i>. </para> <para> Annotations
    /// inherit the encryption of their parent object. For objects without server-side encryption,
    /// annotations are encrypted with SSE-S3 (the default for new objects). Objects encrypted
    /// with SSE-C cannot have annotations. </para> <para> To use this operation, you must
    /// have the <c>s3:PutObjectAnnotation</c> permission. If the bucket has Requester Pays
    /// enabled, you must include the <c>x-amz-request-payer</c> header. </para> <note> <para>
    /// Annotations are not supported by the following features: S3 Inventory Reports, API
    /// Gateway, S3 Storage Lens, Amazon S3 File Gateway, Amazon FSx, S3 on Outposts, and
    /// S3 Express One Zone (directory buckets). </para> </note> <para> The following operations
    /// are related to <c>PutObjectAnnotation</c>: </para> <ul> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_GetObjectAnnotation.html">GetObjectAnnotation</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_ListObjectAnnotations.html">ListObjectAnnotations</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_DeleteObjectAnnotation.html">DeleteObjectAnnotation</a>
    /// </para> </li> </ul>
    /// </summary>
    public partial class PutObjectAnnotationRequest : AmazonWebServiceRequest
    {
        /// <summary>
        /// Gets and sets the property AnnotationName. 
        /// <para>
        /// The name of the annotation.
        /// </para>
        ///  
        /// <para>
        /// Length Constraints: Minimum length of 1. Maximum length of 512 bytes.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string AnnotationName { get; set; }

        /// <summary>
        /// Checks to see if the AnnotationName property is set.
        /// </summary>
        internal bool IsSetAnnotationName() => this.AnnotationName != null;

        /// <summary>
        /// Gets and sets the property AnnotationPayload. 
        /// <para>
        /// The annotation payload. Must be between 1 byte and 1 MiB in size, and must be valid
        /// UTF-8 encoded text. If the payload contains invalid UTF-8 bytes, the request fails
        /// with HTTP 415 (Unsupported Media Type). To store binary data, encode the payload using
        /// Base64 before uploading.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public MemoryStream AnnotationPayload { get; set; }

        /// <summary>
        /// Checks to see if the AnnotationPayload property is set.
        /// </summary>
        internal bool IsSetAnnotationPayload() => this.AnnotationPayload != null;

        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the bucket that contains the object.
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
        /// The checksum algorithm to use. Supported values: <c>CRC32</c>, <c>CRC32C</c>, <c>CRC64NVME</c>,
        /// <c>SHA1</c>, <c>SHA256</c>, <c>SHA512</c>, <c>MD5</c>, <c>XXHASH64</c>, <c>XXHASH3</c>,
        /// <c>XXHASH128</c>.
        /// </para>
        /// </summary>
        public ChecksumAlgorithm ChecksumAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumAlgorithm property is set.
        /// </summary>
        internal bool IsSetChecksumAlgorithm() => this.ChecksumAlgorithm != null;

        /// <summary>
        /// Gets and sets the property ChecksumCRC32. 
        /// <para>
        /// Base64-encoded CRC32 checksum of the annotation payload.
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
        /// Base64-encoded CRC32C checksum of the annotation payload.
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
        /// Base64-encoded CRC64NVME checksum of the annotation payload.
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
        /// Base64-encoded MD5 checksum of the annotation payload.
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
        /// Base64-encoded SHA1 checksum of the annotation payload.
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
        /// Base64-encoded SHA256 checksum of the annotation payload.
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
        /// Base64-encoded SHA512 checksum of the annotation payload.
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
        /// Base64-encoded XXHASH128 checksum of the annotation payload.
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
        /// Base64-encoded XXHASH3 checksum of the annotation payload.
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
        /// Base64-encoded XXHASH64 checksum of the annotation payload.
        /// </para>
        /// </summary>
        public string ChecksumXXHASH64 { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumXXHASH64 property is set.
        /// </summary>
        internal bool IsSetChecksumXXHASH64() => this.ChecksumXXHASH64 != null;

        /// <summary>
        /// Gets and sets the property ContentMD5. 
        /// <para>
        /// Base64-encoded MD5 digest of the message.
        /// </para>
        /// </summary>
        public string ContentMD5 { get; set; }

        /// <summary>
        /// Checks to see if the ContentMD5 property is set.
        /// </summary>
        internal bool IsSetContentMD5() => this.ContentMD5 != null;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner. 
        /// <para>
        /// The account ID of the expected bucket owner. If the bucket is owned by a different
        /// account, the request fails with an HTTP 403 (Access Denied) error.
        /// </para>
        /// </summary>
        public string ExpectedBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner() => this.ExpectedBucketOwner != null;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// The object key.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property ObjectIfMatch. 
        /// <para>
        /// If specified, the operation only succeeds if the object's ETag matches the provided
        /// value.
        /// </para>
        /// </summary>
        public string ObjectIfMatch { get; set; }

        /// <summary>
        /// Checks to see if the ObjectIfMatch property is set.
        /// </summary>
        internal bool IsSetObjectIfMatch() => this.ObjectIfMatch != null;

        /// <summary>
        /// Gets and sets the property RequestPayer.
        /// </summary>
        public RequestPayer RequestPayer { get; set; }

        /// <summary>
        /// Checks to see if the RequestPayer property is set.
        /// </summary>
        internal bool IsSetRequestPayer() => this.RequestPayer != null;

        /// <summary>
        /// Gets and sets the property VersionId. 
        /// <para>
        /// The version ID of the object to attach the annotation to.
        /// </para>
        /// </summary>
        public string VersionId { get; set; }

        /// <summary>
        /// Checks to see if the VersionId property is set.
        /// </summary>
        internal bool IsSetVersionId() => this.VersionId != null;
    }
}
