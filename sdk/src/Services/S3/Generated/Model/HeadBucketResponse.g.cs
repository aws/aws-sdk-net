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
    /// This is the response object from the HeadBucket operation.
    /// </summary>
    public partial class HeadBucketResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AccessPointAlias. 
        /// <para>
        /// Indicates whether the bucket name used in the request is an access point alias.
        /// </para>
        ///  <note> 
        /// <para>
        /// For directory buckets, the value of this field is <c>false</c>.
        /// </para>
        ///  </note>
        /// </summary>
        public bool? AccessPointAlias { get; set; }

        /// <summary>
        /// Checks to see if the AccessPointAlias property is set.
        /// </summary>
        internal bool IsSetAccessPointAlias() => this.AccessPointAlias.HasValue;

        /// <summary>
        /// Gets and sets the property BucketArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the S3 bucket. ARNs uniquely identify Amazon Web
        /// Services resources across all of Amazon Web Services.
        /// </para>
        ///  <note> 
        /// <para>
        /// This parameter is only supported for S3 directory buckets. For more information, see
        /// <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/directory-buckets-tagging.html">Using
        /// tags with directory buckets</a>.
        /// </para>
        ///  </note>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string BucketArn { get; set; }

        /// <summary>
        /// Checks to see if the BucketArn property is set.
        /// </summary>
        internal bool IsSetBucketArn() => this.BucketArn != null;

        /// <summary>
        /// Gets and sets the property BucketLocationName. 
        /// <para>
        /// The name of the location where the bucket will be created.
        /// </para>
        ///  
        /// <para>
        /// For directory buckets, the Zone ID of the Availability Zone or the Local Zone where
        /// the bucket is created. An example Zone ID value for an Availability Zone is <c>usw2-az1</c>.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is only supported by directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public string BucketLocationName { get; set; }

        /// <summary>
        /// Checks to see if the BucketLocationName property is set.
        /// </summary>
        internal bool IsSetBucketLocationName() => this.BucketLocationName != null;

        /// <summary>
        /// Gets and sets the property BucketLocationType. 
        /// <para>
        /// The type of location where the bucket is created.
        /// </para>
        ///  <note> 
        /// <para>
        /// This functionality is only supported by directory buckets.
        /// </para>
        ///  </note>
        /// </summary>
        public LocationType BucketLocationType { get; set; }

        /// <summary>
        /// Checks to see if the BucketLocationType property is set.
        /// </summary>
        internal bool IsSetBucketLocationType() => this.BucketLocationType != null;

        /// <summary>
        /// Gets and sets the property BucketRegion. 
        /// <para>
        /// The Region that the bucket is located.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public string BucketRegion { get; set; }

        /// <summary>
        /// Checks to see if the BucketRegion property is set.
        /// </summary>
        internal bool IsSetBucketRegion() => this.BucketRegion != null;
    }
}
