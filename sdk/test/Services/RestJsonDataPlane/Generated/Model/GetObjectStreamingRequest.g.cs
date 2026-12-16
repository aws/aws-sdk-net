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
    /// Container for the parameters to the GetObjectStreaming operation. As seen in Amazon
    /// S3. Object I/O is HTTP payload I/O, and is more of a function of network and checksum
    /// performance than serde. It is here because it's an important operation, for completeness.
    /// </summary>
    public partial class GetObjectStreamingRequest : AmazonRestJsonDataPlaneRequest
    {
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
        /// Gets and sets the property ChecksumMode.
        /// </summary>
        public ChecksumMode ChecksumMode { get; set; }

        /// <summary>
        /// Checks to see if the ChecksumMode property is set.
        /// </summary>
        internal bool IsSetChecksumMode() => this.ChecksumMode != null;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner.
        /// </summary>
        public string ExpectedBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner() => this.ExpectedBucketOwner != null;

        /// <summary>
        /// Gets and sets the property IfMatch.
        /// </summary>
        public string IfMatch { get; set; }

        /// <summary>
        /// Checks to see if the IfMatch property is set.
        /// </summary>
        internal bool IsSetIfMatch() => this.IfMatch != null;

        /// <summary>
        /// Gets and sets the property IfModifiedSince.
        /// </summary>
        public DateTime? IfModifiedSince { get; set; }

        /// <summary>
        /// Checks to see if the IfModifiedSince property is set.
        /// </summary>
        internal bool IsSetIfModifiedSince() => this.IfModifiedSince.HasValue;

        /// <summary>
        /// Gets and sets the property IfNoneMatch.
        /// </summary>
        public string IfNoneMatch { get; set; }

        /// <summary>
        /// Checks to see if the IfNoneMatch property is set.
        /// </summary>
        internal bool IsSetIfNoneMatch() => this.IfNoneMatch != null;

        /// <summary>
        /// Gets and sets the property IfUnmodifiedSince.
        /// </summary>
        public DateTime? IfUnmodifiedSince { get; set; }

        /// <summary>
        /// Checks to see if the IfUnmodifiedSince property is set.
        /// </summary>
        internal bool IsSetIfUnmodifiedSince() => this.IfUnmodifiedSince.HasValue;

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
        /// Gets and sets the property PartNumber.
        /// </summary>
        public int? PartNumber { get; set; }

        /// <summary>
        /// Checks to see if the PartNumber property is set.
        /// </summary>
        internal bool IsSetPartNumber() => this.PartNumber.HasValue;

        /// <summary>
        /// Gets and sets the property Range.
        /// </summary>
        public string Range { get; set; }

        /// <summary>
        /// Checks to see if the Range property is set.
        /// </summary>
        internal bool IsSetRange() => this.Range != null;

        /// <summary>
        /// Gets and sets the property RequestPayer.
        /// </summary>
        public string RequestPayer { get; set; }

        /// <summary>
        /// Checks to see if the RequestPayer property is set.
        /// </summary>
        internal bool IsSetRequestPayer() => this.RequestPayer != null;

        /// <summary>
        /// Gets and sets the property ResponseCacheControl.
        /// </summary>
        public string ResponseCacheControl { get; set; }

        /// <summary>
        /// Checks to see if the ResponseCacheControl property is set.
        /// </summary>
        internal bool IsSetResponseCacheControl() => this.ResponseCacheControl != null;

        /// <summary>
        /// Gets and sets the property ResponseContentDisposition.
        /// </summary>
        public string ResponseContentDisposition { get; set; }

        /// <summary>
        /// Checks to see if the ResponseContentDisposition property is set.
        /// </summary>
        internal bool IsSetResponseContentDisposition() => this.ResponseContentDisposition != null;

        /// <summary>
        /// Gets and sets the property ResponseContentEncoding.
        /// </summary>
        public string ResponseContentEncoding { get; set; }

        /// <summary>
        /// Checks to see if the ResponseContentEncoding property is set.
        /// </summary>
        internal bool IsSetResponseContentEncoding() => this.ResponseContentEncoding != null;

        /// <summary>
        /// Gets and sets the property ResponseContentLanguage.
        /// </summary>
        public string ResponseContentLanguage { get; set; }

        /// <summary>
        /// Checks to see if the ResponseContentLanguage property is set.
        /// </summary>
        internal bool IsSetResponseContentLanguage() => this.ResponseContentLanguage != null;

        /// <summary>
        /// Gets and sets the property ResponseContentType.
        /// </summary>
        public string ResponseContentType { get; set; }

        /// <summary>
        /// Checks to see if the ResponseContentType property is set.
        /// </summary>
        internal bool IsSetResponseContentType() => this.ResponseContentType != null;

        /// <summary>
        /// Gets and sets the property ResponseExpires.
        /// </summary>
        public DateTime? ResponseExpires { get; set; }

        /// <summary>
        /// Checks to see if the ResponseExpires property is set.
        /// </summary>
        internal bool IsSetResponseExpires() => this.ResponseExpires.HasValue;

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
        /// Gets and sets the property VersionId.
        /// </summary>
        public string VersionId { get; set; }

        /// <summary>
        /// Checks to see if the VersionId property is set.
        /// </summary>
        internal bool IsSetVersionId() => this.VersionId != null;

        #region Flexible checksum properties

        /// <inheritdoc/>
        protected override CoreChecksumResponseBehavior CoreChecksumMode
        {
            get => IsSetChecksumMode() ? (CoreChecksumResponseBehavior)Enum.Parse(typeof(CoreChecksumResponseBehavior), this.ChecksumMode) : CoreChecksumResponseBehavior.DISABLED;
            set => this.ChecksumMode = value.ToString();
        }

        private static readonly System.Collections.ObjectModel.ReadOnlyCollection<CoreChecksumAlgorithm> _checksumResponseAlgorithms =
            new List<CoreChecksumAlgorithm> { CoreChecksumAlgorithm.CRC64NVME, CoreChecksumAlgorithm.CRC32, CoreChecksumAlgorithm.CRC32C, CoreChecksumAlgorithm.SHA256, CoreChecksumAlgorithm.SHA1 }.AsReadOnly();

        /// <inheritdoc/>
        protected override System.Collections.ObjectModel.ReadOnlyCollection<CoreChecksumAlgorithm> ChecksumResponseAlgorithms => _checksumResponseAlgorithms;

        #endregion
    }
}
