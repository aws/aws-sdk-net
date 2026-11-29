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
 * Do not modify this file. This file is generated from the s3-2006-03-01.normal.json service model.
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
    /// Container for the parameters to the GetPart operation.
    /// Retrieves a single part of an in-progress or completed multipart upload.
    /// 
    ///  
    /// <para>
    /// Before retrieving any part corresponding to an upload ID, a multipart upload must
    /// be initiated (see <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateMultipartUpload.html">CreateMultipartUpload</a>).
    /// In response to the initiate request, S3 returns an upload ID, a unique identifier
    /// that must be included in the <c>GetPart</c> request.
    /// </para>
    ///  
    /// <para>
    /// Part numbers can be any number from 1 to 10,000, inclusive. A part number uniquely
    /// identifies a part and also defines its position within the object being created.
    /// </para>
    ///  
    /// <para>
    /// The <c>GetPart</c> request must specify the full key name for the object. To retrieve
    /// a specific range of bytes from a part, use the <c>Range</c> header to specify the
    /// byte range (for example, <c>bytes=0-9</c>).
    /// </para>
    ///  
    /// <para>
    /// Both the virtual-hosted-style requests and the path-style requests are supported.
    /// For a virtual hosted-style request example, the object <c>photos/2006/February/sample.jpg</c>
    /// is specified as <c>/photos/2006/February/sample.jpg</c>. For a path-style request
    /// example, the object <c>photos/2006/February/sample.jpg</c> in the bucket named <c>examplebucket</c>
    /// is specified as <c>/examplebucket/photos/2006/February/sample.jpg</c>. For more information
    /// about request types, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/VirtualHosting.html#VirtualHostingSpecifyBucket">HTTP
    /// Host Header Bucket Specification</a> in the <i>Amazon S3 User Guide</i>.
    /// </para>
    ///  <dl> <dt>Permissions</dt> <dd> 
    /// <para>
    ///  <b>General purpose bucket permissions</b> - The <c>s3:GetObject</c> permission is
    /// required to use <c>GetPart</c> for unversioned objects or uploads. For versioned objects
    /// or uploads, the <c>s3:GetObjectVersion</c> permission is required instead. For all
    /// requests to in-progress multipart uploads, the <c>s3:GetIncompleteUpload</c> permission
    /// is also required. For more information, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/using-with-s3-actions.html">Specifying
    /// permissions in a policy</a> in the <i>Amazon S3 User Guide</i>.
    /// </para>
    ///  </dd> <dt>Storage classes</dt> <dd> 
    /// <para>
    /// For completed multipart uploads, <c>GetPart</c> does not support retrieving a part
    /// from an object that is stored in the S3 Glacier Flexible Retrieval storage class,
    /// the S3 Glacier Deep Archive storage class, or the S3 Intelligent-Tiering storage class.
    /// Such requests will return an <c>InvalidObjectState</c> error. Restoring is not supported
    /// for <c>GetPart</c>. For more information about storage classes, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/storage-class-intro.html">Using
    /// Amazon S3 storage classes</a> in the <i>Amazon S3 User Guide</i>. 
    /// </para>
    ///  </dd> <dt>Encryption</dt> <dd> 
    /// <para>
    /// Encryption request headers, like <c>x-amz-server-side-encryption</c>, should not be
    /// sent for the <c>GetPart</c> requests, if your object uses server-side encryption with
    /// Amazon S3 managed encryption keys (SSE-S3), server-side encryption with Key Management
    /// Service (KMS) keys (SSE-KMS), or dual-layer server-side encryption with Amazon Web
    /// Services KMS keys (DSSE-KMS). If you include the header in your <c>GetPart</c> requests
    /// for the object that uses these types of keys, you’ll get an HTTP <c>400 Bad Request</c>
    /// error.
    /// </para>
    ///  
    /// <para>
    /// Server-side encryption with customer-provided keys (SSE-C) is not supported for <c>GetPart</c>.
    /// </para>
    ///  </dd> </dl> <note> 
    /// <para>
    ///  <c>GetPart</c> is only supported for Amazon S3 general purpose buckets. It is not
    /// supported for <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/S3onOutposts.html">Amazon
    /// S3 on Outposts</a>, <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/directory-buckets-overview.html">S3
    /// directory buckets</a>, and <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/access-points.html">S3
    /// Access Points</a>.
    /// </para>
    ///  
    /// <para>
    ///  <c>GetPart</c> is only supported for multipart uploads that were initiated after
    /// November 29, 2026, 00:00 UTC. <c>GetPart</c> is also not supported for multipart uploads
    /// completed with non-consecutive part numbers. Use <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_GetObject.html">GetObject</a>
    /// instead.
    /// </para>
    ///  </note> 
    /// <para>
    /// The following operations are related to <c>GetPart</c>:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    ///  <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateMultipartUpload.html">CreateMultipartUpload</a>
    /// 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_UploadPart.html">UploadPart</a>
    /// 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CompleteMultipartUpload.html">CompleteMultipartUpload</a>
    /// 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_AbortMultipartUpload.html">AbortMultipartUpload</a>
    /// 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_ListParts.html">ListParts</a>
    /// 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_ListMultipartUploads.html">ListMultipartUploads</a>
    /// 
    /// </para>
    ///  </li> </ul> <important> 
    /// <para>
    /// You must URL encode any signed header values that contain spaces. For example, if
    /// your header value is <c>my file.txt</c>, containing two spaces after <c>my</c>, you
    /// must URL encode this value to <c>my%20%20file.txt</c>.
    /// </para>
    ///  </important>
    /// </summary>
    public partial class GetPartRequest : AmazonWebServiceRequest
    {
        private string _bucketName;
        private ChecksumMode _checksumMode;
        private string _expectedBucketOwner;
        private string _key;
        private int? _partNumber;
        private string _range;
        private RequestPayer _requestPayer;
        private string _uploadId;

        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the bucket containing the part to retrieve.
        /// </para>
        /// </summary>
        [AWSProperty(Required=true)]
        public string BucketName
        {
            get { return this._bucketName; }
            set { this._bucketName = value; }
        }

        // Check to see if BucketName property is set
        internal bool IsSetBucketName()
        {
            return this._bucketName != null;
        }

        /// <summary>
        /// Gets and sets the property ChecksumMode. 
        /// <para>
        /// To retrieve the checksum, this mode must be enabled.
        /// </para>
        /// </summary>
        public ChecksumMode ChecksumMode
        {
            get { return this._checksumMode; }
            set { this._checksumMode = value; }
        }

        // Check to see if ChecksumMode property is set
        internal bool IsSetChecksumMode()
        {
            return this._checksumMode != null;
        }

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner. 
        /// <para>
        /// The account ID of the expected bucket owner. If the account ID that you provide does
        /// not match the actual owner of the bucket, the request fails with the HTTP status code
        /// <c>403 Forbidden</c> (access denied).
        /// </para>
        /// </summary>
        public string ExpectedBucketOwner
        {
            get { return this._expectedBucketOwner; }
            set { this._expectedBucketOwner = value; }
        }

        // Check to see if ExpectedBucketOwner property is set
        internal bool IsSetExpectedBucketOwner()
        {
            return this._expectedBucketOwner != null;
        }

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// Object key for which the multipart upload was initiated.
        /// </para>
        /// </summary>
        [AWSProperty(Required=true, Min=1)]
        public string Key
        {
            get { return this._key; }
            set { this._key = value; }
        }

        // Check to see if Key property is set
        internal bool IsSetKey()
        {
            return this._key != null;
        }

        /// <summary>
        /// Gets and sets the property PartNumber. 
        /// <para>
        /// Part number of the part to retrieve. This is a positive integer between 1 and 10,000.
        /// </para>
        /// </summary>
        [AWSProperty(Required=true)]
        public int? PartNumber
        {
            get { return this._partNumber; }
            set { this._partNumber = value; }
        }

        // Check to see if PartNumber property is set
        internal bool IsSetPartNumber()
        {
            return this._partNumber.HasValue; 
        }

        /// <summary>
        /// Gets and sets the property Range. 
        /// <para>
        /// Downloads the specified byte range of a part. For more information about the HTTP
        /// Range header, see <a href="https://www.rfc-editor.org/rfc/rfc9110.html#name-range">https://www.rfc-editor.org/rfc/rfc9110.html#name-range</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Amazon S3 doesn't support retrieving multiple ranges of data per <c>GetPart</c> request.
        /// </para>
        ///  </note>
        /// </summary>
        public string Range
        {
            get { return this._range; }
            set { this._range = value; }
        }

        // Check to see if Range property is set
        internal bool IsSetRange()
        {
            return this._range != null;
        }

        /// <summary>
        /// Gets and sets the property RequestPayer.
        /// </summary>
        public RequestPayer RequestPayer
        {
            get { return this._requestPayer; }
            set { this._requestPayer = value; }
        }

        // Check to see if RequestPayer property is set
        internal bool IsSetRequestPayer()
        {
            return this._requestPayer != null;
        }

        /// <summary>
        /// Gets and sets the property UploadId. 
        /// <para>
        /// Upload ID identifying the multipart upload to retrieve the specified part from.
        /// </para>
        /// </summary>
        [AWSProperty(Required=true)]
        public string UploadId
        {
            get { return this._uploadId; }
            set { this._uploadId = value; }
        }

        // Check to see if UploadId property is set
        internal bool IsSetUploadId()
        {
            return this._uploadId != null;
        }

        #region Flexible checksum properties
        
        /// <inheritdoc/>
        protected override CoreChecksumResponseBehavior CoreChecksumMode
        {
            get
            {
                if (IsSetChecksumMode())
                {
                    return (CoreChecksumResponseBehavior)Enum.Parse(typeof(CoreChecksumResponseBehavior), this.ChecksumMode);
                }

                return CoreChecksumResponseBehavior.DISABLED;
            }
            set { this.ChecksumMode = value.ToString(); }
        }

        private static readonly List<CoreChecksumAlgorithm> _supportedChecksumAlgorithms = new List<CoreChecksumAlgorithm>
        {
            CoreChecksumAlgorithm.CRC64NVME, CoreChecksumAlgorithm.CRC32, CoreChecksumAlgorithm.CRC32C, CoreChecksumAlgorithm.SHA256, CoreChecksumAlgorithm.SHA1, CoreChecksumAlgorithm.SHA512
        };

        /// <inheritdoc/>
        protected override System.Collections.ObjectModel.ReadOnlyCollection<CoreChecksumAlgorithm> ChecksumResponseAlgorithms => _supportedChecksumAlgorithms.AsReadOnly();

        #endregion
    }
}