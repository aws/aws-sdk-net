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
    /// This is the response object from the ListObjects operation.
    /// </summary>
    public partial class ListObjectsResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property CommonPrefixes. 
        /// <para>
        /// All of the keys (up to 1,000) rolled up in a common prefix count as a single return
        /// when calculating the number of returns. 
        /// </para>
        ///  
        /// <para>
        /// A response can contain <c>CommonPrefixes</c> only if you specify a delimiter.
        /// </para>
        ///  
        /// <para>
        ///  <c>CommonPrefixes</c> contains all (if there are any) keys between <c>Prefix</c>
        /// and the next occurrence of the string specified by the delimiter.
        /// </para>
        ///  
        /// <para>
        ///  <c>CommonPrefixes</c> lists keys that act like subdirectories in the directory specified
        /// by <c>Prefix</c>.
        /// </para>
        ///  
        /// <para>
        /// For example, if the prefix is <c>notes/</c> and the delimiter is a slash (<c>/</c>),
        /// as in <c>notes/summer/july</c>, the common prefix is <c>notes/summer/</c>. All of
        /// the keys that roll up into a common prefix count as a single return when calculating
        /// the number of returns.
        /// </para>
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
        /// Causes keys that contain the same string between the prefix and the first occurrence
        /// of the delimiter to be rolled up into a single result element in the <c>CommonPrefixes</c>
        /// collection. These rolled-up keys are not returned elsewhere in the response. Each
        /// rolled-up result counts as only one return against the <c>MaxKeys</c> value.
        /// </para>
        /// </summary>
        public string Delimiter { get; set; }

        /// <summary>
        /// Checks to see if the Delimiter property is set.
        /// </summary>
        internal bool IsSetDelimiter() => this.Delimiter != null;

        /// <summary>
        /// Gets and sets the property Encoding. 
        /// <para>
        /// Encoding type used by Amazon S3 to encode the <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-keys.html">object
        /// keys</a> in the response. Responses are encoded only in UTF-8. An object key can contain
        /// any Unicode character. However, the XML 1.0 parser can't parse certain characters,
        /// such as characters with an ASCII value from 0 to 10. For characters that aren't supported
        /// in XML 1.0, you can add this parameter to request that Amazon S3 encode the keys in
        /// the response. For more information about characters to avoid in object key names,
        /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/object-keys.html#object-key-guidelines">Object
        /// key naming guidelines</a>.
        /// </para>
        ///  <note> 
        /// <para>
        /// When using the URL encoding type, non-ASCII characters that are used in an object's
        /// key name will be percent-encoded according to UTF-8 code values. For example, the
        /// object <c>test_file(3).png</c> will appear as <c>test_file%283%29.png</c>.
        /// </para>
        ///  </note>
        /// </summary>
        public EncodingType Encoding { get; set; }

        /// <summary>
        /// Checks to see if the Encoding property is set.
        /// </summary>
        internal bool IsSetEncoding() => this.Encoding != null;

        /// <summary>
        /// Gets and sets the property IsTruncated. 
        /// <para>
        /// A flag that indicates whether Amazon S3 returned all of the results that satisfied
        /// the search criteria.
        /// </para>
        /// </summary>
        public bool? IsTruncated { get; set; }

        /// <summary>
        /// Checks to see if the IsTruncated property is set.
        /// </summary>
        internal bool IsSetIsTruncated() => this.IsTruncated.HasValue;

        /// <summary>
        /// Gets and sets the property Marker. 
        /// <para>
        /// Indicates where in the bucket listing begins. Marker is included in the response if
        /// it was sent with the request.
        /// </para>
        /// </summary>
        public string Marker { get; set; }

        /// <summary>
        /// Checks to see if the Marker property is set.
        /// </summary>
        internal bool IsSetMarker() => this.Marker != null;

        /// <summary>
        /// Gets and sets the property MaxKeys. 
        /// <para>
        /// The maximum number of keys returned in the response body.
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

        private string _nextMarker;

        /// <summary>
        /// Gets and sets the property NextMarker. 
        /// <para>
        /// When the response is truncated (the <c>IsTruncated</c> element value in the response
        /// is <c>true</c>), you can use the key name in this field as the <c>marker</c> parameter
        /// in the subsequent request to get the next set of objects. Amazon S3 lists objects
        /// in alphabetical order. 
        /// </para>
        ///  <note> 
        /// <para>
        /// This element is returned only if you have the <c>delimiter</c> request parameter specified.
        /// If the response does not include the <c>NextMarker</c> element and it is truncated,
        /// you can use the value of the last <c>Key</c> element in the response as the <c>marker</c>
        /// parameter in the subsequent request to get the next set of object keys.
        /// </para>
        ///  </note>
        /// </summary>
        public string NextMarker
        {
            get { return NextMarkerCustomGetter(); }
            set { this._nextMarker = value; }
        }

        /// <summary>
        /// Checks to see if the NextMarker property is set.
        /// </summary>
        internal bool IsSetNextMarker() => this._nextMarker != null;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// Keys that begin with the indicated prefix.
        /// </para>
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
    }
}
