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
    /// This is the response object from the ListParts operation.
    /// </summary>
    public partial class ListPartsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AbortDate. 
        /// <para>
        /// If the bucket has a lifecycle rule configured with an action to abort incomplete multipart
        /// uploads and the prefix in the lifecycle rule matches the object name in the request,
        /// then the response includes this header indicating when the initiated multipart upload
        /// will become eligible for abort operation. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/mpuoverview.html#mpu-abort-incomplete-mpu-lifecycle-config">Aborting
        /// Incomplete Multipart Uploads Using a Bucket Lifecycle Configuration</a>.
        /// </para>
        ///  
        /// <para>
        /// The response will also include the <c>x-amz-abort-rule-id</c> header that will provide
        /// the ID of the lifecycle configuration rule that defines this action.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public DateTime? AbortDate { get; set; }

        /// <summary>
        /// Checks to see if the AbortDate property is set.
        /// </summary>
        internal bool IsSetAbortDate() => this.AbortDate.HasValue;

        /// <summary>
        /// Gets and sets the property AbortRuleId. 
        /// <para>
        /// This header is returned along with the <c>x-amz-abort-date</c> header. It identifies
        /// applicable lifecycle configuration rule that defines the action to abort incomplete
        /// multipart uploads.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string AbortRuleId { get; set; }

        /// <summary>
        /// Checks to see if the AbortRuleId property is set.
        /// </summary>
        internal bool IsSetAbortRuleId() => this.AbortRuleId != null;

        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the bucket to which the multipart upload was initiated. Does not return
        /// the access point ARN or access point alias if used.
        /// </para>
        /// </summary>
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property ChecksumAlgorithm. 
        /// <para>
        /// The algorithm that was used to create a checksum of the object.
        /// </para>
        /// </summary>
        public ChecksumAlgorithm ChecksumAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumAlgorithm property is set.
        /// </summary>
        internal bool IsSetChecksumAlgorithm() => this.ChecksumAlgorithm != null;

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
        /// Gets and sets the property Initiator. 
        /// <para>
        /// Container element that identifies who initiated the multipart upload. If the initiator
        /// is an Amazon Web Services account, this element provides the same information as the
        /// <c>Owner</c> element. If the initiator is an IAM User, this element provides the user
        /// ARN.
        /// </para>
        /// </summary>
        public Initiator Initiator { get; set; }

        /// <summary>
        /// Checks to see if the Initiator property is set.
        /// </summary>
        internal bool IsSetInitiator() => this.Initiator != null;

        /// <summary>
        /// Gets and sets the property IsTruncated. 
        /// <para>
        ///  Indicates whether the returned list of parts is truncated. A true value indicates
        /// that the list was truncated. A list can be truncated if the number of parts exceeds
        /// the limit returned in the MaxParts element.
        /// </para>
        /// </summary>
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// Checks to see if the IsTruncated property is set.
        /// </summary>
        internal bool IsSetIsTruncated() => this.IsTruncated.HasValue;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// Object key for which the multipart upload was initiated.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property MaxParts. 
        /// <para>
        /// Maximum number of parts that were allowed in the response.
        /// </para>
        /// </summary>
        public int? MaxParts { get; set; }

        /// <summary>
        /// Checks to see if the MaxParts property is set.
        /// </summary>
        internal bool IsSetMaxParts() => this.MaxParts.HasValue;

        /// <summary>
        /// Gets and sets the property NextPartNumberMarker. 
        /// <para>
        /// When a list is truncated, this element specifies the last part in the list, as well
        /// as the value to use for the <c>part-number-marker</c> request parameter in a subsequent
        /// request.
        /// </para>
        /// </summary>
        public int? NextPartNumberMarker { get; set; }

        /// <summary>
        /// Checks to see if the NextPartNumberMarker property is set.
        /// </summary>
        internal bool IsSetNextPartNumberMarker() => this.NextPartNumberMarker.HasValue;

        /// <summary>
        /// Gets and sets the property Owner. 
        /// <para>
        /// Container element that identifies the object owner, after the object is created. If
        /// multipart upload is initiated by an IAM user, this element provides the parent account
        /// ID.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets</b> - The bucket owner is returned as the object owner for all
        /// the parts.
        /// </para>
        ///  </note>
        /// </summary>
        public Owner Owner { get; set; }

        /// <summary>
        /// Checks to see if the Owner property is set.
        /// </summary>
        internal bool IsSetOwner() => this.Owner != null;

        /// <summary>
        /// Gets and sets the property PartNumberMarker. 
        /// <para>
        /// Specifies the part after which listing should begin. Only parts with higher part numbers
        /// will be listed.
        /// </para>
        /// </summary>
        public int? PartNumberMarker { get; set; }

        /// <summary>
        /// Checks to see if the PartNumberMarker property is set.
        /// </summary>
        internal bool IsSetPartNumberMarker() => this.PartNumberMarker.HasValue;

        /// <summary>
        /// Gets and sets the property Parts. 
        /// <para>
        /// Container for elements related to a particular part. A response can contain zero or
        /// more <c>Part</c> elements.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<PartDetail> Parts { get; set; } = AWSConfigs.InitializeCollections ? new List<PartDetail>() : null;

        /// <summary>
        /// Checks to see if the Parts property is set.
        /// </summary>
        internal bool IsSetParts() => this.Parts != null && (this.Parts.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// The class of storage used to store the uploaded object.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets</b> - Directory buckets only support <c>EXPRESS_ONEZONE</c>
        /// (the S3 Express One Zone storage class) in Availability Zones and <c>ONEZONE_IA</c>
        /// (the S3 One Zone-Infrequent Access storage class) in Dedicated Local Zones.
        /// </para>
        ///  </note>
        /// </summary>
        public string StorageClass { get; set; }

        /// <summary>
        /// Checks to see if the StorageClass property is set.
        /// </summary>
        internal bool IsSetStorageClass() => this.StorageClass != null;

        /// <summary>
        /// Gets and sets the property UploadId. 
        /// <para>
        /// Upload ID identifying the multipart upload whose parts are being listed.
        /// </para>
        /// </summary>
        public string UploadId { get; set; }

        /// <summary>
        /// Checks to see if the UploadId property is set.
        /// </summary>
        internal bool IsSetUploadId() => this.UploadId != null;

        /// <summary>
        /// Gets and sets the property VersionId. 
        /// <para>
        /// Version ID of the object.
        /// </para>
        ///  
        /// <para>
        /// Returns the Version ID of the object for the listed parts, if bucket versioning is
        /// enabled.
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
