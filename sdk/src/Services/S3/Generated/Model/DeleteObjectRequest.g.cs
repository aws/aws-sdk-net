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
    /// Container for the parameters to the DeleteObject operation. Removes an object from
    /// a bucket. The behavior depends on the bucket's versioning state: <ul> <li> <para>
    /// If bucket versioning is not enabled, the operation permanently deletes the object.
    /// </para> </li> <li> <para> If bucket versioning is enabled, the operation inserts a
    /// delete marker, which becomes the current version of the object. To permanently delete
    /// an object in a versioned bucket, you must include the object’s <c>versionId</c> in
    /// the request. For more information about versioning-enabled buckets, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/DeletingObjectVersions.html">Deleting
    /// object versions from a versioning-enabled bucket</a>. </para> </li> <li> <para> If
    /// bucket versioning is suspended, the operation removes the object that has a null <c>versionId</c>,
    /// if there is one, and inserts a delete marker that becomes the current version of the
    /// object. If there isn't an object with a null <c>versionId</c>, and all versions of
    /// the object have a <c>versionId</c>, Amazon S3 does not remove the object and only
    /// inserts a delete marker. To permanently delete an object that has a <c>versionId</c>,
    /// you must include the object’s <c>versionId</c> in the request. For more information
    /// about versioning-suspended buckets, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/DeletingObjectsfromVersioningSuspendedBuckets.html">Deleting
    /// objects from versioning-suspended buckets</a>. </para> </li> </ul> <note> <ul> <li>
    /// <para> <b>Directory buckets</b> - S3 Versioning isn't enabled and supported for directory
    /// buckets. For this API operation, only the <c>null</c> value of the version ID is supported
    /// by directory buckets. You can only specify <c>null</c> to the <c>versionId</c> query
    /// parameter in the request. </para> </li> <li> <para> <b>Directory buckets</b> - For
    /// directory buckets, you must make requests for this API operation to the Zonal endpoint.
    /// These endpoints support virtual-hosted-style requests in the format <c>https://<i>amzn-s3-demo-bucket</i>.s3express-<i>zone-id</i>.<i>region-code</i>.amazonaws.com/<i>key-name</i>
    /// </c>. Path-style requests are not supported. For more information about endpoints
    /// in Availability Zones, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/endpoint-directory-buckets-AZ.html">Regional
    /// and Zonal endpoints for directory buckets in Availability Zones</a> in the <i>Amazon
    /// S3 User Guide</i>. For more information about endpoints in Local Zones, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-lzs-for-directory-buckets.html">Concepts
    /// for directory buckets in Local Zones</a> in the <i>Amazon S3 User Guide</i>. </para>
    /// </li> </ul> </note> <para> To remove a specific version, you must use the <c>versionId</c>
    /// query parameter. Using this query parameter permanently deletes the version. If the
    /// object deleted is a delete marker, Amazon S3 sets the response header <c>x-amz-delete-marker</c>
    /// to true. </para> <para> If the object you want to delete is in a bucket where the
    /// bucket versioning configuration is MFA Delete enabled, you must include the <c>x-amz-mfa</c>
    /// request header in the DELETE <c>versionId</c> request. Requests that include <c>x-amz-mfa</c>
    /// must use HTTPS. For more information about MFA Delete, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/UsingMFADelete.html">Using
    /// MFA Delete</a> in the <i>Amazon S3 User Guide</i>. To see sample requests that use
    /// versioning, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/RESTObjectDELETE.html#ExampleVersionObjectDelete">Sample
    /// Request</a>. </para> <note> <para> <b>Directory buckets</b> - MFA delete is not supported
    /// by directory buckets. </para> </note> <para> You can delete objects by explicitly
    /// calling DELETE Object or calling (<a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_PutBucketLifecycle.html">PutBucketLifecycle</a>)
    /// to enable Amazon S3 to remove them for you. If you want to block users or accounts
    /// from removing or deleting objects from your bucket, you must deny them the <c>s3:DeleteObject</c>,
    /// <c>s3:DeleteObjectVersion</c>, and <c>s3:PutLifeCycleConfiguration</c> actions. </para>
    /// <note> <para> <b>Directory buckets</b> - S3 Lifecycle is not supported by directory
    /// buckets. </para> </note> <dl> <dt>Permissions</dt> <dd> <ul> <li> <para> <b>General
    /// purpose bucket permissions</b> - The following permissions are required in your policies
    /// when your <c>DeleteObjects</c> request includes specific headers. </para> <ul> <li>
    /// <para> <b> <c>s3:DeleteObject</c> </b> - To delete an object from a bucket, you must
    /// always have the <c>s3:DeleteObject</c> permission. </para> </li> <li> <para> <b> <c>s3:DeleteObjectVersion</c>
    /// </b> - To delete a specific version of an object from a versioning-enabled bucket,
    /// you must have the <c>s3:DeleteObjectVersion</c> permission. </para> <note> <para>
    /// If the <c>s3:DeleteObject</c> or <c>s3:DeleteObjectVersion</c> permissions are explicitly
    /// denied in your bucket policy, attempts to delete any unversioned objects result in
    /// a <c>403 Access Denied</c> error. </para> </note> </li> </ul> </li> <li> <para> <b>Directory
    /// bucket permissions</b> - To grant access to this API operation on a directory bucket,
    /// we recommend that you use the <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateSession.html">
    /// <c>CreateSession</c> </a> API operation for session-based authorization. Specifically,
    /// you grant the <c>s3express:CreateSession</c> permission to the directory bucket in
    /// a bucket policy or an IAM identity-based policy. Then, you make the <c>CreateSession</c>
    /// API call on the bucket to obtain a session token. With the session token in your request
    /// header, you can make API requests to this operation. After the session token expires,
    /// you make another <c>CreateSession</c> API call to generate a new session token for
    /// use. Amazon Web Services CLI or SDKs create session and refresh the session token
    /// automatically to avoid service interruptions when a session expires. For more information
    /// about authorization, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_CreateSession.html">
    /// <c>CreateSession</c> </a>. </para> </li> </ul> </dd> <dt>HTTP Host header syntax</dt>
    /// <dd> <para> <b>Directory buckets </b> - The HTTP Host header syntax is <c> <i>Bucket-name</i>.s3express-<i>zone-id</i>.<i>region-code</i>.amazonaws.com</c>.
    /// </para> </dd> </dl> <para> The following action is related to <c>DeleteObject</c>:
    /// </para> <ul> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_PutObject.html">PutObject</a>
    /// </para> </li> </ul> <important> <para> You must URL encode any signed header values
    /// that contain spaces. For example, if your header value is <c>my file.txt</c>, containing
    /// two spaces after <c>my</c>, you must URL encode this value to <c>my%20%20file.txt</c>.
    /// </para> </important> <note> <para> The <c>If-Match</c> header is supported for both
    /// general purpose and directory buckets. <c>IfMatchLastModifiedTime</c> and <c>IfMatchSize</c>
    /// is only supported for directory buckets. </para> </note>
    /// </summary>
    public partial class DeleteObjectRequest : AmazonWebServiceRequest
    {
        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The bucket name of the bucket containing the object. 
        /// </para>
        ///  
        /// <para>
        ///  <b>Directory buckets</b> - When you use this operation with a directory bucket, you
        /// must use virtual-hosted-style requests in the format <c> <i>Bucket-name</i>.s3express-<i>zone-id</i>.<i>region-code</i>.amazonaws.com</c>.
        /// Path-style requests are not supported. Directory bucket names must be unique in the
        /// chosen Zone (Availability Zone or Local Zone). Bucket names must follow the format
        /// <c> <i>bucket-base-name</i>--<i>zone-id</i>--x-s3</c> (for example, <c> <i>amzn-s3-demo-bucket</i>--<i>usw2-az1</i>--x-s3</c>).
        /// For information about bucket naming restrictions, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/directory-bucket-naming-rules.html">Directory
        /// bucket naming rules</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        ///  
        /// <para>
        ///  <b>Access points</b> - When you use this action with an access point for general
        /// purpose buckets, you must provide the alias of the access point in place of the bucket
        /// name or specify the access point ARN. When you use this action with an access point
        /// for directory buckets, you must provide the access point name in place of the bucket
        /// name. When using the access point ARN, you must direct requests to the access point
        /// hostname. The access point hostname takes the form <i>AccessPointName</i>-<i>AccountId</i>.s3-accesspoint.<i>Region</i>.amazonaws.com.
        /// When using this action with an access point through the Amazon Web Services SDKs,
        /// you provide the access point ARN in place of the bucket name. For more information
        /// about access point ARNs, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/using-access-points.html">Using
        /// access points</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        ///  <note> 
        /// <para>
        /// Object Lambda access points are not supported by directory buckets.
        /// </para>
        ///  </note> 
        /// <para>
        ///  <b>S3 on Outposts</b> - When you use this action with S3 on Outposts, you must direct
        /// requests to the S3 on Outposts hostname. The S3 on Outposts hostname takes the form
        /// <c> <i>AccessPointName</i>-<i>AccountId</i>.<i>outpostID</i>.s3-outposts.<i>Region</i>.amazonaws.com</c>.
        /// When you use this action with S3 on Outposts, the destination bucket must be the Outposts
        /// access point ARN or the access point alias. For more information about S3 on Outposts,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/S3onOutposts.html">What
        /// is S3 on Outposts?</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property BypassGovernanceRetention. 
        /// <para>
        /// Indicates whether S3 Object Lock should bypass Governance-mode restrictions to process
        /// this operation. To use this header, you must have the <c>s3:BypassGovernanceRetention</c>
        /// permission.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public bool? BypassGovernanceRetention { get; set; }

        /// <summary>
        /// Checks to see if the BypassGovernanceRetention property is set.
        /// </summary>
        internal bool IsSetBypassGovernanceRetention() => this.BypassGovernanceRetention.HasValue;

        private string _expectedBucketOwner;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner. 
        /// <para>
        /// The account ID of the expected bucket owner. If the account ID that you provide does
        /// not match the actual owner of the bucket, the request fails with the HTTP status code
        /// <c>403 Forbidden</c> (access denied).
        /// </para>
        /// </summary>
        public string ExpectedBucketOwner { get => this._expectedBucketOwner; set => this._expectedBucketOwner = value; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner()
        {
            return !String.IsNullOrEmpty(this._expectedBucketOwner);
        }

        private string _ifMatch;

        /// <summary>
        /// Gets and sets the property IfMatch. 
        /// <para>
        /// Deletes the object if the ETag (entity tag) value provided during the delete operation
        /// matches the ETag of the object in S3. If the ETag values do not match, the operation
        /// returns a <c>412 Precondition Failed</c> error.
        /// </para>
        ///  
        /// <para>
        /// Expects the ETag value as a string. <c>If-Match</c> does accept a string value of
        /// an '*' (asterisk) character to denote a match of any ETag.
        /// </para>
        ///  
        /// <para>
        /// For more information about conditional requests, see <a href="https://tools.ietf.org/html/rfc7232">RFC
        /// 7232</a>.
        /// </para>
        /// </summary>
        public string IfMatch { get => this._ifMatch; set => this._ifMatch = value; }

        /// <summary>
        /// Checks to see if the IfMatch property is set.
        /// </summary>
        internal bool IsSetIfMatch()
        {
            return !string.IsNullOrEmpty(this._ifMatch);
        }

        /// <summary>
        /// Gets and sets the property IfMatchLastModifiedTime. 
        /// <para>
        /// If present, the object is deleted only if its modification times matches the provided
        /// <c>Timestamp</c>. If the <c>Timestamp</c> values do not match, the operation returns
        /// a <c>412 Precondition Failed</c> error. If the <c>Timestamp</c> matches or if the
        /// object doesn’t exist, the operation returns a <c>204 Success (No Content)</c> response.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is only supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public DateTime? IfMatchLastModifiedTime { get; set; }

        /// <summary>
        /// Checks to see if the IfMatchLastModifiedTime property is set.
        /// </summary>
        internal bool IsSetIfMatchLastModifiedTime() => this.IfMatchLastModifiedTime.HasValue;

        /// <summary>
        /// Gets and sets the property IfMatchSize. 
        /// <para>
        /// If present, the object is deleted only if its size matches the provided size in bytes.
        /// If the <c>Size</c> value does not match, the operation returns a <c>412 Precondition
        /// Failed</c> error. If the <c>Size</c> matches or if the object doesn’t exist, the operation
        /// returns a <c>204 Success (No Content)</c> response.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is only supported for directory buckets.
        /// </para>
        ///  </note> <important> 
        /// <para>
        /// You can use the <c>If-Match</c>, <c>x-amz-if-match-last-modified-time</c> and <c>x-amz-if-match-size</c>
        /// conditional headers in conjunction with each-other or individually.
        /// </para>
        ///  </important>
        /// </summary>
        public long? IfMatchSize { get; set; }

        /// <summary>
        /// Checks to see if the IfMatchSize property is set.
        /// </summary>
        internal bool IsSetIfMatchSize() => this.IfMatchSize.HasValue;

        /// <summary>
        /// Gets and sets the property Key. 
        /// <para>
        /// Key name of the object to delete.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        private MfaCodes _mfaCodes;

        /// <summary>
        /// Gets and sets the property MfaCodes. 
        /// <para>
        /// The concatenation of the authentication device's serial number, a space, and the value
        /// that is displayed on your authentication device. Required to permanently delete a
        /// versioned object if versioning is configured with MFA delete enabled.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public MfaCodes MfaCodes { get => this._mfaCodes; set => this._mfaCodes = value; }

        /// <summary>
        /// Checks to see if the MfaCodes property is set.
        /// </summary>
        internal bool IsSetMfaCodes()
        {
            return CustomMfaCodesIsSet();
        }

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
        /// Version ID used to reference a specific version of the object.
        /// </para>
        ///  <note> 
        /// <para>
        /// For directory buckets in this API operation, only the <c>null</c> value of the version
        /// ID is supported.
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
