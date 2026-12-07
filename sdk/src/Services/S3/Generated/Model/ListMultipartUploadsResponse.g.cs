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
    /// This is the response object from the ListMultipartUploads operation.
    /// </summary>
    public partial class ListMultipartUploadsResponse : AmazonWebServiceResponse
    {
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
        /// Gets and sets the property CommonPrefixes. 
        /// <para>
        /// If you specify a delimiter in the request, then the result returns each distinct key
        /// prefix containing the delimiter in a <c>CommonPrefixes</c> element. The distinct key
        /// prefixes are returned in the <c>Prefix</c> child element.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets</b> - For directory buckets, only prefixes that end in a delimiter
        /// (<c>/</c>) are supported.
        /// </para>
        ///  </note>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> CommonPrefixes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the CommonPrefixes property is set.
        /// </summary>
        internal bool IsSetCommonPrefixes() => this.CommonPrefixes != null && (this.CommonPrefixes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Delimiter. 
        /// <para>
        /// Contains the delimiter you specified in the request. If you don't specify a delimiter
        /// in your request, this element is absent from the response.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets</b> - For directory buckets, <c>/</c> is the only supported
        /// delimiter.
        /// </para>
        ///  </note>
        /// </summary>
        public string Delimiter { get; set; }

        /// <summary>
        /// Checks to see if the Delimiter property is set.
        /// </summary>
        internal bool IsSetDelimiter() => this.Delimiter != null;

        /// <summary>
        /// Gets and sets the property EncodingType. 
        /// <para>
        /// Encoding type used by Amazon S3 to encode object keys in the response.
        /// </para>
        ///  
        /// <para>
        /// If you specify the <c>encoding-type</c> request parameter, Amazon S3 includes this
        /// element in the response, and returns encoded key name values in the following response
        /// elements:
        /// </para>
        ///  
        /// <para>
        ///  <c>Delimiter</c>, <c>KeyMarker</c>, <c>Prefix</c>, <c>NextKeyMarker</c>, <c>Key</c>.
        /// </para>
        /// </summary>
        public EncodingType EncodingType { get; set; }

        /// <summary>
        /// Checks to see if the EncodingType property is set.
        /// </summary>
        internal bool IsSetEncodingType() => this.EncodingType != null;

        /// <summary>
        /// Gets and sets the property IsTruncated. 
        /// <para>
        /// Indicates whether the returned list of multipart uploads is truncated. A value of
        /// true indicates that the list was truncated. The list can be truncated if the number
        /// of multipart uploads exceeds the limit allowed or specified by max uploads.
        /// </para>
        /// </summary>
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// Checks to see if the IsTruncated property is set.
        /// </summary>
        internal bool IsSetIsTruncated() => this.IsTruncated.HasValue;

        /// <summary>
        /// Gets and sets the property KeyMarker. 
        /// <para>
        /// The key at or after which the listing began.
        /// </para>
        /// </summary>
        public string KeyMarker { get; set; }

        /// <summary>
        /// Checks to see if the KeyMarker property is set.
        /// </summary>
        internal bool IsSetKeyMarker() => this.KeyMarker != null;

        /// <summary>
        /// Gets and sets the property MaxUploads. 
        /// <para>
        /// Maximum number of multipart uploads that could have been included in the response.
        /// </para>
        /// </summary>
        public int? MaxUploads { get; set; }

        /// <summary>
        /// Checks to see if the MaxUploads property is set.
        /// </summary>
        internal bool IsSetMaxUploads() => this.MaxUploads.HasValue;

        /// <summary>
        /// Gets and sets the property MultipartUploads. 
        /// <para>
        /// Container for elements related to a particular multipart upload. A response can contain
        /// zero or more <c>Upload</c> elements.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<MultipartUpload> MultipartUploads { get; set; } = AWSConfigs.InitializeCollections ? new List<MultipartUpload>() : null;

        /// <summary>
        /// Checks to see if the MultipartUploads property is set.
        /// </summary>
        internal bool IsSetMultipartUploads() => this.MultipartUploads != null && (this.MultipartUploads.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property NextKeyMarker. 
        /// <para>
        /// When a list is truncated, this element specifies the value that should be used for
        /// the key-marker request parameter in a subsequent request.
        /// </para>
        /// </summary>
        public string NextKeyMarker { get; set; }

        /// <summary>
        /// Checks to see if the NextKeyMarker property is set.
        /// </summary>
        internal bool IsSetNextKeyMarker() => this.NextKeyMarker != null;

        /// <summary>
        /// Gets and sets the property NextUploadIdMarker. 
        /// <para>
        /// When a list is truncated, this element specifies the value that should be used for
        /// the <c>upload-id-marker</c> request parameter in a subsequent request.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string NextUploadIdMarker { get; set; }

        /// <summary>
        /// Checks to see if the NextUploadIdMarker property is set.
        /// </summary>
        internal bool IsSetNextUploadIdMarker() => this.NextUploadIdMarker != null;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// When a prefix is provided in the request, this field contains the specified prefix.
        /// The result contains only keys starting with the specified prefix.
        /// </para>
        ///  <note> 
        /// <para>
        ///  <b>Directory buckets</b> - For directory buckets, only prefixes that end in a delimiter
        /// (<c>/</c>) are supported.
        /// </para>
        ///  </note>
        /// </summary>
        public string Prefix { get; set; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix() => this.Prefix != null;

        /// <summary>
        /// Gets and sets the property RequestCharged.
        /// </summary>
        public RequestCharged RequestCharged { get; set; }

        /// <summary>
        /// Checks to see if the RequestCharged property is set.
        /// </summary>
        internal bool IsSetRequestCharged() => this.RequestCharged != null;

        /// <summary>
        /// Gets and sets the property UploadIdMarker. 
        /// <para>
        /// Together with key-marker, specifies the multipart upload after which listing should
        /// begin. If key-marker is not specified, the upload-id-marker parameter is ignored.
        /// Otherwise, any multipart uploads for a key equal to the key-marker might be included
        /// in the list only if they have an upload ID lexicographically greater than the specified
        /// <c>upload-id-marker</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string UploadIdMarker { get; set; }

        /// <summary>
        /// Checks to see if the UploadIdMarker property is set.
        /// </summary>
        internal bool IsSetUploadIdMarker() => this.UploadIdMarker != null;
    }
}
