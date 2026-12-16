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
    /// The configuration for NVIDIA Collective Communications Library (NCCL) metrics, such
    /// as the duration and bus bandwidth of NCCL operations.
    /// 
    ///  
    /// <para>
    /// For NCCL metrics, the training container must have NCCL 2.28 or later and glibc 2.34
    /// or later. The training code must not set <c>NCCL_PROFILER_PLUGIN</c>. SageMaker can't
    /// check these requirements before the training job starts. If the container doesn't
    /// meet them, the training job runs without NCCL metrics.
    /// </para>
    ///  
    /// <para>
    /// SageMaker rejects the configuration if the job's <c>Environment</c> sets any of the
    /// following variables, because only one NCCL profiler plugin can be active per process:
    /// </para>
    ///  <ul> <li> 
    /// <para>
    ///  <c>NCCL_PROFILER_PLUGIN</c> 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>NCCL_INSPECTOR_ENABLE</c> 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>NCCL_INSPECTOR_PROM_DUMP</c> 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>NCCL_INSPECTOR_DUMP_THREAD_INTERVAL_MICROSECONDS</c> 
    /// </para>
    ///  </li> <li> 
    /// <para>
    ///  <c>NCCL_INSPECTOR_DUMP_DIR</c> 
    /// </para>
    ///  </li> </ul>
    /// </summary>
    public partial class NcclMetrics
    {
        /// <summary>
        /// Gets and sets the property MetricLevel. 
        /// <para>
        /// Whether to collect NCCL metrics. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DISABLED</c>: Don't collect NCCL metrics.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ENABLED</c>: Collect NCCL metrics.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public NcclMetricLevel MetricLevel { get; set; }

        /// <summary>
        /// Checks to see if the MetricLevel property is set.
        /// </summary>
        internal bool IsSetMetricLevel() => this.MetricLevel != null;
    }
}
