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

namespace Amazon.S3Tables.Model
{
    /// <summary>
    /// Specifies a destination table bucket for replication.
    /// </summary>
    public partial class ReplicationDestination
    {
        /// <summary>
        /// Gets and sets the property DestinationTableBucketARN. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the destination table bucket where tables will be
        /// replicated.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string DestinationTableBucketARN { get; set; }

        /// <summary>
        /// Checks to see if the DestinationTableBucketARN property is set.
        /// </summary>
        internal bool IsSetDestinationTableBucketARN() => this.DestinationTableBucketARN != null;

        /// <summary>
        /// Gets and sets the property Metrics. 
        /// <para>
        /// The replication metrics configuration for a destination. If you don't specify <c>metrics</c>,
        /// Amazon S3 Tables doesn't publish replication metrics for the destination.
        /// </para>
        /// </summary>
        public ReplicationMetrics Metrics { get; set; }

        /// <summary>
        /// Checks to see if the Metrics property is set.
        /// </summary>
        internal bool IsSetMetrics() => this.Metrics != null;
    }
}
