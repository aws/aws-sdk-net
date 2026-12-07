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
    /// Describes an Amazon S3 location that will receive the results of the restore request.
    /// </summary>
    public partial class S3Location
    {
        private S3AccessControlList _accessControlList;

        /// <summary>
        /// Gets and sets the property AccessControlList. 
        /// <para>
        /// A list of grants that control access to the staged results.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public S3AccessControlList AccessControlList { get => this._accessControlList; set => this._accessControlList = value; }

        /// <summary>
        /// Checks to see if the AccessControlList property is set.
        /// </summary>
        internal bool IsSetAccessControlList()
        {
            return this._accessControlList != null;
        }

        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The name of the bucket where the restore results will be placed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BucketName { get; set; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName() => this.BucketName != null;

        /// <summary>
        /// Gets and sets the property CannedACL. 
        /// <para>
        /// The canned ACL to apply to the restore results.
        /// </para>
        /// </summary>
        public S3CannedACL CannedACL { get; set; }

        /// <summary>
        /// Checks to see if the CannedACL property is set.
        /// </summary>
        internal bool IsSetCannedACL() => this.CannedACL != null;

        /// <summary>
        /// Gets and sets the property Encryption.
        /// </summary>
        public S3Encryption Encryption { get; set; }

        /// <summary>
        /// Checks to see if the Encryption property is set.
        /// </summary>
        internal bool IsSetEncryption() => this.Encryption != null;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// The prefix that is prepended to the restore results for this request.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Prefix { get; set; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix() => this.Prefix != null;

        /// <summary>
        /// Gets and sets the property StorageClass. 
        /// <para>
        /// The class of storage used to store the restore results.
        /// </para>
        /// </summary>
        public S3StorageClass StorageClass { get; set; }

        /// <summary>
        /// Checks to see if the StorageClass property is set.
        /// </summary>
        internal bool IsSetStorageClass() => this.StorageClass != null;

        /// <summary>
        /// Gets and sets the property Tagging. 
        /// <para>
        /// The tag-set that is applied to the restore results.
        /// </para>
        /// </summary>
        public Tagging Tagging { get; set; }

        /// <summary>
        /// Checks to see if the Tagging property is set.
        /// </summary>
        internal bool IsSetTagging() => this.Tagging != null;

        private MetadataCollection _userMetadata;

        /// <summary>
        /// Gets and sets the property UserMetadata. 
        /// <para>
        /// A list of metadata to store with the restore results in S3.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public MetadataCollection UserMetadata { get => this._userMetadata; set => this._userMetadata = value; }

        /// <summary>
        /// Checks to see if the UserMetadata property is set.
        /// </summary>
        internal bool IsSetUserMetadata()
        {
            return this._userMetadata != null;
        }
    }
}
