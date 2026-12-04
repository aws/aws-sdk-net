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
    /// This is the response object from the ListObjectsV2 operation.
    /// </summary>
    public partial class ListObjectsV2Response : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CommonPrefixes. 
        /// <para>
        /// All of the keys (up to 1,000) that share the same prefix are grouped together. When
        /// counting the total numbers of returns by this API operation, this group of keys is
        /// considered as one item.
        /// </para>
        ///  
        /// <para>
        /// A response can contain <c>CommonPrefixes</c> only if you specify a delimiter.
        /// </para>
        ///  
        /// <para>
        ///  <c>CommonPrefixes</c> contains all (if there are any) keys between <c>Prefix</c>
        /// and the next occurrence of the string specified by a delimiter.
        /// </para>
        ///  
        /// <para>
        ///  <c>CommonPrefixes</c> lists keys that act like subdirectories in the directory specified
        /// by <c>Prefix</c>.
        /// </para>
        ///  
        /// <para>
        /// For example, if the prefix is <c>notes/</c> and the delimiter is a slash (<c>/</c>)
        /// as in <c>notes/summer/july</c>, the common prefix is <c>notes/summer/</c>. All of
        /// the keys that roll up into a common prefix count as a single return when calculating
        /// the number of returns. 
        /// </para>
        ///  <note> <ul> <li> 
        /// <para>
        ///  <b>Directory buckets</b> - For directory buckets, only prefixes that end in a delimiter
        /// (<c>/</c>) are supported.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <b>Directory buckets </b> - When you query <c>ListObjectsV2</c> with a delimiter
        /// during in-progress multipart uploads, the <c>CommonPrefixes</c> response parameter
        /// contains the prefixes that are associated with the in-progress multipart uploads.
        /// For more information about multipart uploads, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/dev/mpuoverview.html">Multipart
        /// Upload Overview</a> in the <i>Amazon S3 User Guide</i>.
        /// </para>
        ///  </li> </ul> </note>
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
        /// Gets and sets the property ContinuationToken. 
        /// <para>
        ///  If <c>ContinuationToken</c> was sent with the request, it is included in the response.
        /// You can use the returned <c>ContinuationToken</c> for pagination of the list response.
        /// </para>
        /// </summary>
        public string ContinuationToken { get; set; }

        /// <summary>
        /// Checks to see if the ContinuationToken property is set.
        /// </summary>
        internal bool IsSetContinuationToken() => this.ContinuationToken != null;

        /// <summary>
        /// Gets and sets the property Delimiter. 
        /// <para>
        /// Causes keys that contain the same string between the <c>prefix</c> and the first occurrence
        /// of the delimiter to be rolled up into a single result element in the <c>CommonPrefixes</c>
        /// collection. These rolled-up keys are not returned elsewhere in the response. Each
        /// rolled-up result counts as only one return against the <c>MaxKeys</c> value.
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
        /// Gets and sets the property Encoding. 
        /// <para>
        /// Encoding type used by Amazon S3 to encode object key names in the XML response.
        /// </para>
        ///  
        /// <para>
        /// If you specify the <c>encoding-type</c> request parameter, Amazon S3 includes this
        /// element in the response, and returns encoded key name values in the following response
        /// elements:
        /// </para>
        ///  
        /// <para>
        ///  <c>Delimiter, Prefix, Key,</c> and <c>StartAfter</c>.
        /// </para>
        /// </summary>
        public EncodingType Encoding { get; set; }

        /// <summary>
        /// Checks to see if the Encoding property is set.
        /// </summary>
        internal bool IsSetEncoding() => this.Encoding != null;

        /// <summary>
        /// Gets and sets the property IsTruncated. 
        /// <para>
        /// Set to <c>false</c> if all of the results were returned. Set to <c>true</c> if more
        /// keys are available to return. If the number of results exceeds that specified by <c>MaxKeys</c>,
        /// all of the results might not be returned.
        /// </para>
        /// </summary>
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// Checks to see if the IsTruncated property is set.
        /// </summary>
        internal bool IsSetIsTruncated() => this.IsTruncated.HasValue;

        /// <summary>
        /// Gets and sets the property KeyCount. 
        /// <para>
        ///  <c>KeyCount</c> is the number of keys returned with this request. <c>KeyCount</c>
        /// will always be less than or equal to the <c>MaxKeys</c> field. For example, if you
        /// ask for 50 keys, your result will include 50 keys or fewer.
        /// </para>
        /// </summary>
        public int? KeyCount { get; set; }

        /// <summary>
        /// Checks to see if the KeyCount property is set.
        /// </summary>
        internal bool IsSetKeyCount() => this.KeyCount.HasValue;

        /// <summary>
        /// Gets and sets the property MaxKeys. 
        /// <para>
        /// Sets the maximum number of keys returned in the response. By default, the action returns
        /// up to 1,000 key names. The response might contain fewer keys but will never contain
        /// more.
        /// </para>
        /// </summary>
        public int? MaxKeys { get; set; }

        /// <summary>
        /// Checks to see if the MaxKeys property is set.
        /// </summary>
        internal bool IsSetMaxKeys() => this.MaxKeys.HasValue;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The bucket name.
        /// </para>
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NextContinuationToken. 
        /// <para>
        ///  <c>NextContinuationToken</c> is sent when <c>isTruncated</c> is true, which means
        /// there are more keys in the bucket that can be listed. The next list requests to Amazon
        /// S3 can be continued with this <c>NextContinuationToken</c>. <c>NextContinuationToken</c>
        /// is obfuscated and is not a real key
        /// </para>
        /// </summary>
        public string NextContinuationToken { get; set; }

        /// <summary>
        /// Checks to see if the NextContinuationToken property is set.
        /// </summary>
        internal bool IsSetNextContinuationToken() => this.NextContinuationToken != null;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// Keys that begin with the indicated prefix.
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
        /// Gets and sets the property S3Objects. 
        /// <para>
        /// Metadata about each object returned.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<S3Object> S3Objects { get; set; } = AWSConfigs.InitializeCollections ? new List<S3Object>() : null;

        /// <summary>
        /// Checks to see if the S3Objects property is set.
        /// </summary>
        internal bool IsSetS3Objects() => this.S3Objects != null && (this.S3Objects.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StartAfter. 
        /// <para>
        /// If StartAfter was sent with the request, it is included in the response.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is not supported for directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string StartAfter { get; set; }

        /// <summary>
        /// Checks to see if the StartAfter property is set.
        /// </summary>
        internal bool IsSetStartAfter() => this.StartAfter != null;
    }
}
