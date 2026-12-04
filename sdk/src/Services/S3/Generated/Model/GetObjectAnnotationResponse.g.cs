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
    /// This is the response object from the GetObjectAnnotation operation.
    /// </summary>
    public partial class GetObjectAnnotationResponse : StreamResponse
    {
        /// <summary>
        /// Gets and sets the property ChecksumCRC32. 
        /// <para>
        /// The CRC32 checksum of the annotation payload.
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
        /// The CRC32C checksum of the annotation payload.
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
        /// The CRC64NVME checksum of the annotation payload.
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
        /// The MD5 checksum of the annotation payload.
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
        /// The SHA1 checksum of the annotation payload.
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
        /// The SHA256 checksum of the annotation payload.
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
        /// The SHA512 checksum of the annotation payload.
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
        /// The type of checksum used.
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
        /// The XXHASH128 checksum of the annotation payload.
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
        /// The XXHASH3 checksum of the annotation payload.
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
        /// The XXHASH64 checksum of the annotation payload.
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
        /// The entity tag of the annotation.
        /// </para>
        /// </summary>
        public string ETag { get; set; }

        /// <summary>
        /// Checks to see if the ETag property is set.
        /// </summary>
        internal bool IsSetETag() => this.ETag != null;

        /// <summary>
        /// Gets and sets the property LastModified. 
        /// <para>
        /// The date and time the annotation was last modified.
        /// </para>
        /// </summary>
        public DateTime? LastModified { get; set; }

        /// <summary>
        /// Checks to see if the LastModified property is set.
        /// </summary>
        internal bool IsSetLastModified() => this.LastModified.HasValue;

        /// <summary>
        /// Gets and sets the property ObjectVersionId. 
        /// <para>
        /// The version ID of the object that the annotation is attached to.
        /// </para>
        /// </summary>
        public string ObjectVersionId { get; set; }

        /// <summary>
        /// Checks to see if the ObjectVersionId property is set.
        /// </summary>
        internal bool IsSetObjectVersionId() => this.ObjectVersionId != null;

        /// <summary>
        /// Gets and sets the property ReplicationStatus. 
        /// <para>
        /// The replication status of the annotation. Possible values include <c>PENDING</c>,
        /// <c>COMPLETED</c>, <c>FAILED</c>, and <c>REPLICA</c>.
        /// </para>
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
        /// Gets and sets the property ServerSideEncryption. 
        /// <para>
        /// The server-side encryption algorithm used.
        /// </para>
        /// </summary>
        public ServerSideEncryptionMethod ServerSideEncryption { get; set; }

        /// <summary>
        /// Checks to see if the ServerSideEncryption property is set.
        /// </summary>
        internal bool IsSetServerSideEncryption() => this.ServerSideEncryption != null;
    }
}
