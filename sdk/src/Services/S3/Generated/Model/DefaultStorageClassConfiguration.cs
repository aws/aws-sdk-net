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
    /// The configuration that specifies the default storage class of the general purpose
    /// bucket. Amazon S3 applies the default storage class to new objects that you write
    /// to the bucket without the <c>x-amz-storage-class</c> request header. For more information,
    /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/bucket-default-storage-class.html">Setting
    /// the default storage class for a bucket</a> in the <i>Amazon S3 User Guide</i>.
    /// </summary>
    public partial class DefaultStorageClassConfiguration
    {
        private BucketDefaultStorageClass _defaultStorageClass;

        /// <summary>
        /// Gets and sets the property DefaultStorageClass. 
        /// <para>
        /// The default storage class of the general purpose bucket. Valid values are <c>STANDARD</c>
        /// and <c>INTELLIGENT_TIERING</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required=true)]
        public BucketDefaultStorageClass DefaultStorageClass
        {
            get { return this._defaultStorageClass; }
            set { this._defaultStorageClass = value; }
        }

        // Check to see if DefaultStorageClass property is set
        internal bool IsSetDefaultStorageClass()
        {
            return this._defaultStorageClass != null;
        }

    }
}