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
    /// The SageMaker HyperPod cluster that an AI recommendation job benchmarks candidate
    /// deployments on.
    /// </summary>
    public partial class AIRecommendationClusterConfig
    {
        /// <summary>
        /// Gets and sets the property ClusterArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the HyperPod cluster. The cluster must be in the
        /// same Amazon Web Services Region as the job.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 256)]
        public string ClusterArn { get; set; }

        /// <summary>
        /// Checks to see if the ClusterArn property is set.
        /// </summary>
        internal bool IsSetClusterArn() => this.ClusterArn != null;

        /// <summary>
        /// Gets and sets the property ComputeAllowance. 
        /// <para>
        /// The cluster capacity that the job can use for its benchmarks while it runs. It limits
        /// the job within the team's HyperPod compute quota without changing the quota.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AIRecommendationComputeAllowance ComputeAllowance { get; set; }

        /// <summary>
        /// Checks to see if the ComputeAllowance property is set.
        /// </summary>
        internal bool IsSetComputeAllowance() => this.ComputeAllowance != null;

        /// <summary>
        /// Gets and sets the property Namespace. 
        /// <para>
        /// The Kubernetes namespace that candidate deployments are created in. If the cluster
        /// uses HyperPod task governance, specify the team's namespace. System namespaces, such
        /// as <c>default</c> and any namespace that starts with <c>kube-</c>, aren't allowed.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string Namespace { get; set; }

        /// <summary>
        /// Checks to see if the Namespace property is set.
        /// </summary>
        internal bool IsSetNamespace() => this.Namespace != null;

        /// <summary>
        /// Gets and sets the property PriorityClassName. 
        /// <para>
        /// The name of the Kueue workload priority class that candidate deployments are admitted
        /// at under HyperPod task governance. If the job runs without task governance, SageMaker
        /// AI refuses a job that specifies it. The class must exist on the cluster and have a
        /// value of 0 or less. Otherwise, SageMaker AI refuses the job. If you omit it, candidates
        /// are admitted at priority 0. Kueue can preempt other workloads to admit a candidate,
        /// as the team's queue allows.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string PriorityClassName { get; set; }

        /// <summary>
        /// Checks to see if the PriorityClassName property is set.
        /// </summary>
        internal bool IsSetPriorityClassName() => this.PriorityClassName != null;

        /// <summary>
        /// Gets and sets the property QueueName. 
        /// <para>
        /// The name of the Kueue local queue that candidate deployments are admitted through
        /// under HyperPod task governance. If you omit it and the namespace is a team's namespace,
        /// SageMaker AI uses that team's local queue. If you omit it and the namespace isn't
        /// a team's namespace, the job runs without task governance.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string QueueName { get; set; }

        /// <summary>
        /// Checks to see if the QueueName property is set.
        /// </summary>
        internal bool IsSetQueueName() => this.QueueName != null;
    }
}
