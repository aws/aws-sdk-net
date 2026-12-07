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
    /// Specifies the information about the bucket that will be created. For more information
    /// about directory buckets, see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/directory-buckets-overview.html">Directory
    /// buckets</a> in the <i>Amazon S3 User Guide</i>.
    /// 
    ///  <note> 
    /// <para>
    /// This functionality is only supported by directory buckets.
    /// </para>
    ///  </note>
    /// </summary>
    public partial class BucketInfo
    {
        /// <summary>
        /// Gets and sets the property DataRedundancy. 
        /// <para>
        /// The number of Zone (Availability Zone or Local Zone) that's used for redundancy for
        /// the bucket.
        /// </para>
        /// </summary>
        public DataRedundancy DataRedundancy { get; set; }

        /// <summary>
        /// Checks to see if the DataRedundancy property is set.
        /// </summary>
        internal bool IsSetDataRedundancy() => this.DataRedundancy != null;

        /// <summary>
        /// Gets and sets the property Type. 
        /// <para>
        /// The type of bucket.
        /// </para>
        /// </summary>
        public BucketType Type { get; set; }

        /// <summary>
        /// Checks to see if the Type property is set.
        /// </summary>
        internal bool IsSetType() => this.Type != null;
    }
}
