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
    /// Specifies the replication metrics configuration for a destination. For more information,
    /// see <a href="https://docs.aws.amazon.com/AmazonS3/latest/userguide/s3-tables-replication-metrics.html">Using
    /// S3 Tables replication metrics</a> in the <i>Amazon Simple Storage Service User Guide</i>.
    /// </summary>
    public partial class ReplicationMetrics
    {
        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the replication metrics configuration. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>enabled</c> – S3 Tables publishes replication metrics for the destination.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>disabled</c> – S3 Tables doesn't publish replication metrics for the destination.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ReplicationMetricsStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
