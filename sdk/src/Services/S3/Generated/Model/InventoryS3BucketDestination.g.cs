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
    /// Contains the bucket name, file format, bucket owner (optional), and prefix (optional)
    /// where S3 Inventory results are published.
    /// </summary>
    public partial class InventoryS3BucketDestination
    {
        private string _accountId;

        /// <summary>
        /// Gets and sets the property AccountId. 
        /// <para>
        /// The account ID that owns the destination S3 bucket. If no account ID is provided,
        /// the owner is not validated before exporting data. 
        /// </para>
        ///  <note> 
        /// <para>
        ///  Although this value is optional, we strongly recommend that you set it to help prevent
        /// problems if the destination bucket ownership changes. 
        /// </para>
        ///  </note>
        /// </summary>
        public string AccountId { get => this._accountId; set => this._accountId = value; }

        /// <summary>
        /// Checks to see if the AccountId property is set.
        /// </summary>
        internal bool IsSetAccountId()
        {
            return !String.IsNullOrEmpty(this._accountId);
        }

        private string _bucketName;

        /// <summary>
        /// Gets and sets the property BucketName. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the bucket where inventory results will be published.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string BucketName { get => this._bucketName; set => this._bucketName = value; }

        /// <summary>
        /// Checks to see if the BucketName property is set.
        /// </summary>
        internal bool IsSetBucketName()
        {
            return !String.IsNullOrEmpty(this._bucketName);
        }

        /// <summary>
        /// Gets and sets the property InventoryEncryption. 
        /// <para>
        /// Contains the type of server-side encryption used to encrypt the inventory results.
        /// </para>
        /// </summary>
        public InventoryEncryption InventoryEncryption { get; set; }

        /// <summary>
        /// Checks to see if the InventoryEncryption property is set.
        /// </summary>
        internal bool IsSetInventoryEncryption() => this.InventoryEncryption != null;

        /// <summary>
        /// Gets and sets the property InventoryFormat. 
        /// <para>
        /// Specifies the output format of the inventory results.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public InventoryFormat InventoryFormat { get; set; }

        /// <summary>
        /// Checks to see if the InventoryFormat property is set.
        /// </summary>
        internal bool IsSetInventoryFormat() => this.InventoryFormat != null;

        private string _prefix;

        /// <summary>
        /// Gets and sets the property Prefix. 
        /// <para>
        /// The prefix that is prepended to all inventory results.
        /// </para>
        /// </summary>
        public string Prefix { get => this._prefix; set => this._prefix = value; }

        /// <summary>
        /// Checks to see if the Prefix property is set.
        /// </summary>
        internal bool IsSetPrefix()
        {
            return !String.IsNullOrEmpty(this._prefix);
        }
    }
}
