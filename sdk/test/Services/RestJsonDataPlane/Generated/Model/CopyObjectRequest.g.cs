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

namespace Amazon.RestJsonDataPlane.Model
{
    /// <summary>
    /// Container for the parameters to the CopyObject operation. From Amazon S3. CopyObject
    /// serializes a large set of headers.
    /// </summary>
    public partial class CopyObjectRequest : AmazonRestJsonDataPlaneRequest
    {
        /// <summary>
        /// Gets and sets the property ACL.
        /// </summary>
        public string ACL { get; set; }

        /// <summary>
        /// Checks to see if the ACL property is set.
        /// </summary>
        internal bool IsSetACL() => this.ACL != null;

        /// <summary>
        /// Gets and sets the property Bucket.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Bucket { get; set; }

        /// <summary>
        /// Checks to see if the Bucket property is set.
        /// </summary>
        internal bool IsSetBucket() => this.Bucket != null;

        /// <summary>
        /// Gets and sets the property BucketKeyEnabled.
        /// </summary>
        public bool? BucketKeyEnabled { get; set; }

        /// <summary>
        /// Checks to see if the BucketKeyEnabled property is set.
        /// </summary>
        internal bool IsSetBucketKeyEnabled() => this.BucketKeyEnabled.HasValue;

        /// <summary>
        /// Gets and sets the property CacheControl.
        /// </summary>
        public string CacheControl { get; set; }

        /// <summary>
        /// Checks to see if the CacheControl property is set.
        /// </summary>
        internal bool IsSetCacheControl() => this.CacheControl != null;

        /// <summary>
        /// Gets and sets the property ChecksumAlgorithm.
        /// </summary>
        public string ChecksumAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumAlgorithm property is set.
        /// </summary>
        internal bool IsSetChecksumAlgorithm() => this.ChecksumAlgorithm != null;

        /// <summary>
        /// Gets and sets the property ContentDisposition.
        /// </summary>
        public string ContentDisposition { get; set; }

        /// <summary>
        /// Checks to see if the ContentDisposition property is set.
        /// </summary>
        internal bool IsSetContentDisposition() => this.ContentDisposition != null;

        /// <summary>
        /// Gets and sets the property ContentEncoding.
        /// </summary>
        public string ContentEncoding { get; set; }

        /// <summary>
        /// Checks to see if the ContentEncoding property is set.
        /// </summary>
        internal bool IsSetContentEncoding() => this.ContentEncoding != null;

        /// <summary>
        /// Gets and sets the property ContentLanguage.
        /// </summary>
        public string ContentLanguage { get; set; }

        /// <summary>
        /// Checks to see if the ContentLanguage property is set.
        /// </summary>
        internal bool IsSetContentLanguage() => this.ContentLanguage != null;

        /// <summary>
        /// Gets and sets the property ContentType.
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        /// Checks to see if the ContentType property is set.
        /// </summary>
        internal bool IsSetContentType() => this.ContentType != null;

        /// <summary>
        /// Gets and sets the property CopySource.
        /// </summary>
        [AWSProperty(Required = true)]
        public string CopySource { get; set; }

        /// <summary>
        /// Checks to see if the CopySource property is set.
        /// </summary>
        internal bool IsSetCopySource() => this.CopySource != null;

        /// <summary>
        /// Gets and sets the property CopySourceIfMatch.
        /// </summary>
        public string CopySourceIfMatch { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceIfMatch property is set.
        /// </summary>
        internal bool IsSetCopySourceIfMatch() => this.CopySourceIfMatch != null;

        /// <summary>
        /// Gets and sets the property CopySourceIfModifiedSince.
        /// </summary>
        public DateTime? CopySourceIfModifiedSince { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceIfModifiedSince property is set.
        /// </summary>
        internal bool IsSetCopySourceIfModifiedSince() => this.CopySourceIfModifiedSince.HasValue;

        /// <summary>
        /// Gets and sets the property CopySourceIfNoneMatch.
        /// </summary>
        public string CopySourceIfNoneMatch { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceIfNoneMatch property is set.
        /// </summary>
        internal bool IsSetCopySourceIfNoneMatch() => this.CopySourceIfNoneMatch != null;

        /// <summary>
        /// Gets and sets the property CopySourceIfUnmodifiedSince.
        /// </summary>
        public DateTime? CopySourceIfUnmodifiedSince { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceIfUnmodifiedSince property is set.
        /// </summary>
        internal bool IsSetCopySourceIfUnmodifiedSince() => this.CopySourceIfUnmodifiedSince.HasValue;

        /// <summary>
        /// Gets and sets the property CopySourceSSECustomerAlgorithm.
        /// </summary>
        public string CopySourceSSECustomerAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceSSECustomerAlgorithm property is set.
        /// </summary>
        internal bool IsSetCopySourceSSECustomerAlgorithm() => this.CopySourceSSECustomerAlgorithm != null;

        /// <summary>
        /// Gets and sets the property CopySourceSSECustomerKey.
        /// </summary>
        public string CopySourceSSECustomerKey { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceSSECustomerKey property is set.
        /// </summary>
        internal bool IsSetCopySourceSSECustomerKey() => this.CopySourceSSECustomerKey != null;

        /// <summary>
        /// Gets and sets the property CopySourceSSECustomerKeyMD5.
        /// </summary>
        public string CopySourceSSECustomerKeyMD5 { get; set; }

        /// <summary>
        /// Checks to see if the CopySourceSSECustomerKeyMD5 property is set.
        /// </summary>
        internal bool IsSetCopySourceSSECustomerKeyMD5() => this.CopySourceSSECustomerKeyMD5 != null;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner.
        /// </summary>
        public string ExpectedBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner() => this.ExpectedBucketOwner != null;

        /// <summary>
        /// Gets and sets the property ExpectedSourceBucketOwner.
        /// </summary>
        public string ExpectedSourceBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedSourceBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedSourceBucketOwner() => this.ExpectedSourceBucketOwner != null;

        /// <summary>
        /// Gets and sets the property Expires.
        /// </summary>
        public DateTime? Expires { get; set; }

        /// <summary>
        /// Checks to see if the Expires property is set.
        /// </summary>
        internal bool IsSetExpires() => this.Expires.HasValue;

        /// <summary>
        /// Gets and sets the property GrantFullControl.
        /// </summary>
        public string GrantFullControl { get; set; }

        /// <summary>
        /// Checks to see if the GrantFullControl property is set.
        /// </summary>
        internal bool IsSetGrantFullControl() => this.GrantFullControl != null;

        /// <summary>
        /// Gets and sets the property GrantRead.
        /// </summary>
        public string GrantRead { get; set; }

        /// <summary>
        /// Checks to see if the GrantRead property is set.
        /// </summary>
        internal bool IsSetGrantRead() => this.GrantRead != null;

        /// <summary>
        /// Gets and sets the property GrantReadACP.
        /// </summary>
        public string GrantReadACP { get; set; }

        /// <summary>
        /// Checks to see if the GrantReadACP property is set.
        /// </summary>
        internal bool IsSetGrantReadACP() => this.GrantReadACP != null;

        /// <summary>
        /// Gets and sets the property GrantWriteACP.
        /// </summary>
        public string GrantWriteACP { get; set; }

        /// <summary>
        /// Checks to see if the GrantWriteACP property is set.
        /// </summary>
        internal bool IsSetGrantWriteACP() => this.GrantWriteACP != null;

        /// <summary>
        /// Gets and sets the property IfMatch.
        /// </summary>
        public string IfMatch { get; set; }

        /// <summary>
        /// Checks to see if the IfMatch property is set.
        /// </summary>
        internal bool IsSetIfMatch() => this.IfMatch != null;

        /// <summary>
        /// Gets and sets the property IfNoneMatch.
        /// </summary>
        public string IfNoneMatch { get; set; }

        /// <summary>
        /// Checks to see if the IfNoneMatch property is set.
        /// </summary>
        internal bool IsSetIfNoneMatch() => this.IfNoneMatch != null;

        /// <summary>
        /// Gets and sets the property Key.
        /// </summary>
        [AWSProperty(Required = true)]
        public string Key { get; set; }

        /// <summary>
        /// Checks to see if the Key property is set.
        /// </summary>
        internal bool IsSetKey() => this.Key != null;

        /// <summary>
        /// Gets and sets the property MetadataDirective.
        /// </summary>
        public string MetadataDirective { get; set; }

        /// <summary>
        /// Checks to see if the MetadataDirective property is set.
        /// </summary>
        internal bool IsSetMetadataDirective() => this.MetadataDirective != null;

        /// <summary>
        /// Gets and sets the property ObjectLockLegalHoldStatus.
        /// </summary>
        public string ObjectLockLegalHoldStatus { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockLegalHoldStatus property is set.
        /// </summary>
        internal bool IsSetObjectLockLegalHoldStatus() => this.ObjectLockLegalHoldStatus != null;

        /// <summary>
        /// Gets and sets the property ObjectLockMode.
        /// </summary>
        public string ObjectLockMode { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockMode property is set.
        /// </summary>
        internal bool IsSetObjectLockMode() => this.ObjectLockMode != null;

        /// <summary>
        /// Gets and sets the property ObjectLockRetainUntilDate.
        /// </summary>
        public DateTime? ObjectLockRetainUntilDate { get; set; }

        /// <summary>
        /// Checks to see if the ObjectLockRetainUntilDate property is set.
        /// </summary>
        internal bool IsSetObjectLockRetainUntilDate() => this.ObjectLockRetainUntilDate.HasValue;

        /// <summary>
        /// Gets and sets the property RequestPayer.
        /// </summary>
        public string RequestPayer { get; set; }

        /// <summary>
        /// Checks to see if the RequestPayer property is set.
        /// </summary>
        internal bool IsSetRequestPayer() => this.RequestPayer != null;

        /// <summary>
        /// Gets and sets the property SSECustomerAlgorithm.
        /// </summary>
        public string SSECustomerAlgorithm { get; set; }

        /// <summary>
        /// Checks to see if the SSECustomerAlgorithm property is set.
        /// </summary>
        internal bool IsSetSSECustomerAlgorithm() => this.SSECustomerAlgorithm != null;

        /// <summary>
        /// Gets and sets the property SSECustomerKey.
        /// </summary>
        public string SSECustomerKey { get; set; }

        /// <summary>
        /// Checks to see if the SSECustomerKey property is set.
        /// </summary>
        internal bool IsSetSSECustomerKey() => this.SSECustomerKey != null;

        /// <summary>
        /// Gets and sets the property SSECustomerKeyMD5.
        /// </summary>
        public string SSECustomerKeyMD5 { get; set; }

        /// <summary>
        /// Checks to see if the SSECustomerKeyMD5 property is set.
        /// </summary>
        internal bool IsSetSSECustomerKeyMD5() => this.SSECustomerKeyMD5 != null;

        /// <summary>
        /// Gets and sets the property SSEKMSEncryptionContext.
        /// </summary>
        public string SSEKMSEncryptionContext { get; set; }

        /// <summary>
        /// Checks to see if the SSEKMSEncryptionContext property is set.
        /// </summary>
        internal bool IsSetSSEKMSEncryptionContext() => this.SSEKMSEncryptionContext != null;

        /// <summary>
        /// Gets and sets the property SSEKMSKeyId.
        /// </summary>
        public string SSEKMSKeyId { get; set; }

        /// <summary>
        /// Checks to see if the SSEKMSKeyId property is set.
        /// </summary>
        internal bool IsSetSSEKMSKeyId() => this.SSEKMSKeyId != null;

        /// <summary>
        /// Gets and sets the property ServerSideEncryption.
        /// </summary>
        public string ServerSideEncryption { get; set; }

        /// <summary>
        /// Checks to see if the ServerSideEncryption property is set.
        /// </summary>
        internal bool IsSetServerSideEncryption() => this.ServerSideEncryption != null;

        /// <summary>
        /// Gets and sets the property StorageClass.
        /// </summary>
        public string StorageClass { get; set; }

        /// <summary>
        /// Checks to see if the StorageClass property is set.
        /// </summary>
        internal bool IsSetStorageClass() => this.StorageClass != null;

        /// <summary>
        /// Gets and sets the property Tagging.
        /// </summary>
        public string Tagging { get; set; }

        /// <summary>
        /// Checks to see if the Tagging property is set.
        /// </summary>
        internal bool IsSetTagging() => this.Tagging != null;

        /// <summary>
        /// Gets and sets the property TaggingDirective.
        /// </summary>
        public string TaggingDirective { get; set; }

        /// <summary>
        /// Checks to see if the TaggingDirective property is set.
        /// </summary>
        internal bool IsSetTaggingDirective() => this.TaggingDirective != null;

        /// <summary>
        /// Gets and sets the property WebsiteRedirectLocation.
        /// </summary>
        public string WebsiteRedirectLocation { get; set; }

        /// <summary>
        /// Checks to see if the WebsiteRedirectLocation property is set.
        /// </summary>
        internal bool IsSetWebsiteRedirectLocation() => this.WebsiteRedirectLocation != null;
    }
}
