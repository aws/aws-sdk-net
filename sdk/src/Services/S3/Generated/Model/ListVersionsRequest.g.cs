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
    /// Container for the parameters to the ListVersions operation. <note> <para> This operation
    /// is not supported for directory buckets. </para> </note> <para> Returns metadata about
    /// all versions of the objects in a bucket. You can also use request parameters as selection
    /// criteria to return metadata about a subset of all the object versions. </para> <important>
    /// <para> To use this operation, you must have permission to perform the <c>s3:ListBucketVersions</c>
    /// action. Be aware of the name difference. </para> </important> <note> <para> A <c>200
    /// OK</c> response can contain valid or invalid XML. Make sure to design your application
    /// to parse the contents of the response and handle it appropriately. </para> </note>
    /// <para> To use this operation, you must have READ access to the bucket. </para> <para>
    /// The following operations are related to <c>ListObjectVersions</c>: </para> <ul> <li>
    /// <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_ListObjectsV2.html">ListObjectsV2</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_GetObject.html">GetObject</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_PutObject.html">PutObject</a>
    /// </para> </li> <li> <para> <a href="https://docs.aws.amazon.com/AmazonS3/latest/API/API_DeleteObject.html">DeleteObject</a>
    /// </para> </li> </ul> <important> <para> You must URL encode any signed header values
    /// that contain spaces. For example, if your header value is <c>my file.txt</c>, containing
    /// two spaces after <c>my</c>, you must URL encode this value to <c>my%20%20file.txt</c>.
    /// </para> </important>
    /// </summary>
    public partial class ListVersionsRequest : AmazonWebServiceRequest
    {
        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The bucket name that contains the objects. 
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property Delimiter. 
        /// <para>
        /// A delimiter is a character that you specify to group keys. All keys that contain the
        /// same string between the <c>prefix</c> and the first occurrence of the delimiter are
        /// grouped under a single result element in <c>CommonPrefixes</c>. These groups are counted
        /// as one result against the <c>max-keys</c> limitation. These keys are not returned
        /// elsewhere in the response.
        /// </para>
        ///  
        /// <para>
        ///  <c>CommonPrefixes</c> is filtered out from results if it is not lexicographically
        /// greater than the key-marker.
        /// </para>
        /// </summary>
        public string Delimiter { get; set; }

        /// <summary>
        /// Checks to see if the Delimiter property is set.
        /// </summary>
        internal bool IsSetDelimiter() => this.Delimiter != null;

        /// <summary>
        /// Gets and sets the property Encoding.
        /// </summary>
        public EncodingType Encoding { get; set; }

        /// <summary>
        /// Checks to see if the Encoding property is set.
        /// </summary>
        internal bool IsSetEncoding() => this.Encoding != null;

        /// <summary>
        /// Gets and sets the property ExpectedBucketOwner. 
        /// <para>
        /// The account ID of the expected bucket owner. If the account ID that you provide does
        /// not match the actual owner of the bucket, the request fails with the HTTP status code
        /// <c>403 Forbidden</c> (access denied).
        /// </para>
        /// </summary>
        public string ExpectedBucketOwner { get; set; }

        /// <summary>
        /// Checks to see if the ExpectedBucketOwner property is set.
        /// </summary>
        internal bool IsSetExpectedBucketOwner() => this.ExpectedBucketOwner != null;

        /// <summary>
        /// Gets and sets the property KeyMarker. 
        /// <para>
        /// Specifies the key to start with when listing objects in a bucket.
        /// </para>
        /// </summary>
        public string KeyMarker { get; set; }

        /// <summary>
        /// Checks to see if the KeyMarker property is set.
        /// </summary>
        internal bool IsSetKeyMarker() => this.KeyMarker != null;

        /// <summary>
        /// Gets and sets the property MaxKeys. 
        /// <para>
        /// Sets the maximum number of keys returned in the response. By default, the action returns
        /// up to 1,000 key names. The response might contain fewer keys but will never contain
        /// more. If additional keys satisfy the search criteria, but were not returned because
        /// <c>max-keys</c> was exceeded, the response contains <c><isTruncated>true</isTruncated></c>.
        /// To return the additional keys, see <c>key-marker</c> and <c>version-id-marker</c>.
        /// </para>
        /// </summary>
        public int? MaxKeys { get; set; }

        /// <summary>
        /// Checks to see if the MaxKeys property is set.
        /// </summary>
        internal bool IsSetMaxKeys() => this.MaxKeys.HasValue;

        /// <summary>
        /// Gets and sets the property OptionalObjectAttributes. 
        /// <para>
        /// Specifies the optional fields that you want returned in the response. Fields that
        /// you do not specify are not returned.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> OptionalObjectAttributes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the OptionalObjectAttributes property is set.
        /// </summary>
        internal bool IsSetOptionalObjectAttributes() => this.OptionalObjectAttributes != null && (this.OptionalObjectAttributes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// Use this parameter to select only those keys that begin with the specified prefix.
        /// You can use prefixes to separate a bucket into different groupings of keys. (You can
        /// think of using <c>prefix</c> to make groups in the same way that you'd use a folder
        /// in a file system.) You can use <c>prefix</c> with <c>delimiter</c> to roll up numerous
        /// objects into a single result under <c>CommonPrefixes</c>. 
        /// </para>
        /// </summary>
        public string Prefix { get; set; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix() => this.Prefix != null;

        /// <summary>
        /// Gets and sets the property RequestPayer.
        /// </summary>
        public RequestPayer RequestPayer { get; set; }

        /// <summary>
        /// Checks to see if the RequestPayer property is set.
        /// </summary>
        internal bool IsSetRequestPayer() => this.RequestPayer != null;

        /// <summary>
        /// Gets and sets the property VersionIdMarker. 
        /// <para>
        /// Specifies the object version you want to start listing from.
        /// </para>
        /// </summary>
        public string VersionIdMarker { get; set; }

        /// <summary>
        /// Checks to see if the VersionIdMarker property is set.
        /// </summary>
        internal bool IsSetVersionIdMarker() => this.VersionIdMarker != null;
    }
}
