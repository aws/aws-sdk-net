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
    /// The compute resource specification for an AI recommendation job.
    /// </summary>
    public partial class AIRecommendationComputeSpec
    {
        /// <summary>
        /// Gets and sets the property CapacityReservationConfig. 
        /// <para>
        /// The capacity reservation configuration.
        /// </para>
        /// </summary>
        public AICapacityReservationConfig CapacityReservationConfig { get; set; }

        /// <summary>
        /// Checks to see if the CapacityReservationConfig property is set.
        /// </summary>
        internal bool IsSetCapacityReservationConfig() => this.CapacityReservationConfig != null;

        /// <summary>
        /// Gets and sets the property ClusterConfig. 
        /// <para>
        /// The SageMaker HyperPod cluster to benchmark candidate deployments on. While the job
        /// runs, SageMaker AI creates an instance group in the cluster, adds nodes of the instance
        /// type in <c>ComputeAllowance</c> to it, up to <c>MaxNodes</c>, and removes them when
        /// the job ends. These nodes are billed as part of your cluster. If <c>OptimizeModel</c>
        /// is true, model optimization runs as SageMaker AI optimization jobs in your account,
        /// not on the cluster. You can't specify <c>ClusterConfig</c> together with <c>InstanceTypes</c>
        /// or <c>CapacityReservationConfig</c>.
        /// </para>
        /// </summary>
        public AIRecommendationClusterConfig ClusterConfig { get; set; }

        /// <summary>
        /// Checks to see if the ClusterConfig property is set.
        /// </summary>
        internal bool IsSetClusterConfig() => this.ClusterConfig != null;

        /// <summary>
        /// Gets and sets the property InstanceTypes. 
        /// <para>
        /// The list of instance types to consider for recommendations. You can specify up to
        /// 3 instance types, each at most once.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 3)]
        public List<string> InstanceTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the InstanceTypes property is set.
        /// </summary>
        internal bool IsSetInstanceTypes() => this.InstanceTypes != null && (this.InstanceTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ResourceLimits. 
        /// <para>
        /// Limits on the resources a recommended deployment may use. The service chooses each
        /// candidate's layout within them. Available where numeric performance targets are enabled.
        /// Absent means no limit. These limits cap the recommended deployment; on a job with
        /// <c>ComputeSpec.ClusterConfig</c>, <c>ClusterConfig.ComputeAllowance</c> caps the job's
        /// own use of the cluster.
        /// </para>
        /// </summary>
        public AIRecommendationResourceLimits ResourceLimits { get; set; }

        /// <summary>
        /// Checks to see if the ResourceLimits property is set.
        /// </summary>
        internal bool IsSetResourceLimits() => this.ResourceLimits != null;
    }
}
