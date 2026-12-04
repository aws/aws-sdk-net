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
    /// This is the response object from the GetObjectAttributes operation.
    /// </summary>
    public partial class GetObjectAttributesResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Checksum. 
        /// <para>
        /// The checksum or digest of the object.
        /// </para>
        /// </summary>
        public Checksum Checksum { get; set; }

        /// <summary>
        /// Checks to see if the Checksum property is set.
        /// </summary>
        internal bool IsSetChecksum() => this.Checksum != null;

        /// <summary>
        /// Gets and sets the property DeleteMarker. 
        /// <para>
        /// Specifies whether the object retrieved was (<c>true</c>) or was not (<c>false</c>)
        /// a delete marker. If <c>false</c>, this response header does not appear in the response.
        /// To learn more about delete markers, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/DeleteMarker.html">Working
        /// with delete markers</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public bool? DeleteMarker { get; set; }

        /// <summary>
        /// Checks to see if the DeleteMarker property is set.
        /// </summary>
        internal bool IsSetDeleteMarker() => this.DeleteMarker.HasValue;

        /// <summary>
        /// Gets and sets the property ETag. 
        /// <para>
        /// An ETag is an opaque identifier assigned by a web server to a specific version of
        /// a resource found at a URL.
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
        /// Date and time when the object was last modified.
        /// </para>
        /// </summary>
        public DateTime? LastModified { get; set; }

        /// <summary>
        /// Checks to see if the LastModified property is set.
        /// </summary>
        internal bool IsSetLastModified() => this.LastModified.HasValue;

        /// <summary>
        /// Gets and sets the property ObjectParts. 
        /// <para>
        /// A collection of parts associated with a multipart upload.
        /// </para>
        /// </summary>
        public GetObjectAttributesParts ObjectParts { get; set; }

        /// <summary>
        /// Checks to see if the ObjectParts property is set.
        /// </summary>
        internal bool IsSetObjectParts() => this.ObjectParts != null;

        /// <summary>
        /// Gets and sets the property ObjectSize. 
        /// <para>
        /// The size of the object in bytes.
        /// </para>
        /// </summary>
        public long? ObjectSize { get; set; }

        /// <summary>
        /// Checks to see if the ObjectSize property is set.
        /// </summary>
        internal bool IsSetObjectSize() => this.ObjectSize.HasValue;

        /// <summary>
        /// Gets and sets the property RequestCharged.
        /// </summary>
        public RequestCharged RequestCharged { get; set; }

        /// <summary>
        /// Checks to see if the RequestCharged property is set.
        /// </summary>
        internal bool IsSetRequestCharged() => this.RequestCharged != null;

        /// <summary>
        /// Gets and sets the property StorageClass. 
        /// <para>
        /// Provides the storage class information of the object. Amazon S3 returns this header
        /// for all objects except for S3 Standard storage class objects.
        /// </para>
        ///  
        /// <para>
        /// For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/storage-class-intro.html">Storage
        /// Classes</a>.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets</b> - Directory buckets only support <c>EXPRESS_ONEZONE</c>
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
        /// Gets and sets the property VersionId. 
        /// <para>
        /// The version ID of the object.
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
