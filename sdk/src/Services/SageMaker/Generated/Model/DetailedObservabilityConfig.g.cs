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
    /// The configuration for detailed metrics that SageMaker collects from the instances
    /// of a training job and publishes to Amazon CloudWatch in your account. Use these metrics
    /// to find slow or failing GPUs, communication bottlenecks, and network problems in distributed
    /// training. Each metric group is optional, and SageMaker collects only the metric groups
    /// that you specify. Higher metric levels publish more metrics.
    /// 
    ///  
    /// <para>
    /// These are OpenTelemetry metrics, not classic CloudWatch metrics. They have no namespace
    /// or dimensions, and you query them with PromQL.
    /// </para>
    ///  
    /// <para>
    /// To publish the metrics, the training job's execution role must have the <c>cloudwatch:PutMetricData</c>
    /// permission, the same permission that the training job's standard metrics use. If CloudWatch
    /// rejects the metrics, for example because the role lacks this permission, SageMaker
    /// drops the metrics, and the training job continues.
    /// </para>
    ///  
    /// <para>
    /// For the Regions where detailed metrics are available, see <a href="https://docs.aws.amazon.com/sagemaker/latest/dg/training-detailed-observability.html#training-detailed-observability-regions">Supported
    /// Amazon Web Services Regions</a>. Detailed metrics aren't supported for serverless
    /// training jobs, Amazon Nova training jobs, or training jobs that use a built-in algorithm
    /// or an Amazon Web Services Marketplace algorithm. They also aren't supported for training
    /// jobs that another job or platform creates, such as hyperparameter tuning jobs.
    /// </para>
    ///  
    /// <para>
    /// If a training job uses more than one instance type, at least one of them must meet
    /// a metric group's instance type requirement. Only the instances that meet it collect
    /// that metric group.
    /// </para>
    ///  
    /// <para>
    /// For more information, see <a href="https://docs.aws.amazon.com/sagemaker/latest/dg/training-detailed-observability.html">Amazon
    /// SageMaker AI detailed observability for training jobs</a>.
    /// </para>
    /// </summary>
    public partial class DetailedObservabilityConfig
    {
        /// <summary>
        /// Gets and sets the property DcgmMetrics. 
        /// <para>
        /// The configuration for NVIDIA GPU metrics, which SageMaker collects with NVIDIA Data
        /// Center GPU Manager (DCGM). The training job must use an instance type with NVIDIA
        /// GPUs.
        /// </para>
        /// </summary>
        public DcgmMetrics DcgmMetrics { get; set; }

        /// <summary>
        /// Checks to see if the DcgmMetrics property is set.
        /// </summary>
        internal bool IsSetDcgmMetrics() => this.DcgmMetrics != null;

        /// <summary>
        /// Gets and sets the property HostMetrics. 
        /// <para>
        /// The configuration for host metrics, such as CPU, memory, and disk I/O. Available on
        /// any instance type.
        /// </para>
        /// </summary>
        public HostMetrics HostMetrics { get; set; }

        /// <summary>
        /// Checks to see if the HostMetrics property is set.
        /// </summary>
        internal bool IsSetHostMetrics() => this.HostMetrics != null;

        /// <summary>
        /// Gets and sets the property NcclMetrics. 
        /// <para>
        /// The configuration for NVIDIA Collective Communications Library (NCCL) metrics. The
        /// training job must use an instance type with NVIDIA GPUs.
        /// </para>
        /// </summary>
        public NcclMetrics NcclMetrics { get; set; }

        /// <summary>
        /// Checks to see if the NcclMetrics property is set.
        /// </summary>
        internal bool IsSetNcclMetrics() => this.NcclMetrics != null;

        /// <summary>
        /// Gets and sets the property NetworkMetrics. 
        /// <para>
        /// The configuration for Elastic Fabric Adapter (EFA) network metrics. The training job
        /// must use an instance type that supports EFA.
        /// </para>
        /// </summary>
        public NetworkMetrics NetworkMetrics { get; set; }

        /// <summary>
        /// Checks to see if the NetworkMetrics property is set.
        /// </summary>
        internal bool IsSetNetworkMetrics() => this.NetworkMetrics != null;
    }
}
