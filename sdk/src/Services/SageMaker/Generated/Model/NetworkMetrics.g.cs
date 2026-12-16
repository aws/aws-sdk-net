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

namespace Amazon.SageMaker.Model
{
    /// <summary>
    /// The configuration for Elastic Fabric Adapter (EFA) network metrics.
    /// </summary>
    public partial class NetworkMetrics
    {
        /// <summary>
        /// Gets and sets the property MetricLevel. 
        /// <para>
        /// Whether to collect EFA network metrics. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DISABLED</c>: Don't collect EFA network metrics.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ENABLED</c>: Collect EFA network metrics.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public NetworkMetricLevel MetricLevel { get; set; }

        /// <summary>
        /// Checks to see if the MetricLevel property is set.
        /// </summary>
        internal bool IsSetMetricLevel() => this.MetricLevel != null;
    }
}
