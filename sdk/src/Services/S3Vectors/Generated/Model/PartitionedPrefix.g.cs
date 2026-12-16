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

namespace Amazon.S3Vectors.Model
{
    /// <summary>
    /// Amazon S3 keys for log objects are partitioned in the following format: <c>[DestinationPrefix][SourceAccountId]/[SourceRegion]/[SourceBucket]/[YYYY]/[MM]/[DD]/[YYYY]-[MM]-[DD]-[hh]-[mm]-[ss]-[UniqueString]</c>
    /// 
    /// 
    ///  
    /// <para>
    ///  <c>DestinationPrefix</c> is the value of <c>targetPrefix</c>, and <c>SourceBucket</c>
    /// is the name of the source vector bucket.
    /// </para>
    /// </summary>
    public partial class PartitionedPrefix
    {
        /// <summary>
        /// Gets and sets the property PartitionDateSource. 
        /// <para>
        /// The date to use for the log object key partitions. Valid values are <c>EventTime</c>,
        /// the time that the requests in the log were made, and <c>DeliveryTime</c>, the time
        /// that the log was delivered.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PartitionDateSource PartitionDateSource { get; set; }

        /// <summary>
        /// Checks to see if the PartitionDateSource property is set.
        /// </summary>
        internal bool IsSetPartitionDateSource() => this.PartitionDateSource != null;
    }
}
