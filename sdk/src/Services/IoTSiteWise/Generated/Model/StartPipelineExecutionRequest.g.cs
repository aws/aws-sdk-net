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

namespace Amazon.IoTSiteWise.Model
{
    /// <summary>
    /// Container for the parameters to the StartPipelineExecution operation. Starts execution
    /// of a pipeline in the specified workspace. Each compute node runs according to the
    /// DAG dependency order defined in the pipeline. Nodes without dependencies start immediately,
    /// while dependent nodes wait for all upstream nodes to complete successfully. <para>
    /// You can provide runtime environment variable overrides that take the highest priority
    /// in the environment variable hierarchy, without modifying the pipeline definition.
    /// </para>
    /// </summary>
    public partial class StartPipelineExecutionRequest : AmazonIoTSiteWiseRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If you retry a request that completed successfully using the same client
        /// token, the server returns the cached result from the original successful request without
        /// performing the operation again.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 36, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property ExecutionArtifactsPersistenceConfigurationOverrides. 
        /// <para>
        /// Overrides the pipeline's artifacts persistence configuration for this execution. When
        /// omitted, the execution uses the configuration defined on the pipeline.
        /// </para>
        /// </summary>
        public ArtifactsPersistenceConfiguration ExecutionArtifactsPersistenceConfigurationOverrides { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionArtifactsPersistenceConfigurationOverrides property is set.
        /// </summary>
        internal bool IsSetExecutionArtifactsPersistenceConfigurationOverrides() => this.ExecutionArtifactsPersistenceConfigurationOverrides != null;

        /// <summary>
        /// Gets and sets the property ExecutionEnvironmentVariableOverrides. 
        /// <para>
        /// Runtime environment variable overrides for the execution. Includes global variables
        /// that apply to all compute nodes and computeNodes for per-node overrides. These take
        /// the highest priority in the environment variable hierarchy.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public ExecutionEnvironmentVariables ExecutionEnvironmentVariableOverrides { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionEnvironmentVariableOverrides property is set.
        /// </summary>
        internal bool IsSetExecutionEnvironmentVariableOverrides() => this.ExecutionEnvironmentVariableOverrides != null;

        /// <summary>
        /// Gets and sets the property ExecutionMountOverrides. 
        /// <para>
        /// Runtime mount overrides for the execution. Overrides are merged by mount name into
        /// each listed compute node's task-defined mounts: a matching name replaces the task-defined
        /// mount, a new name adds a mount, and task-defined mounts not referenced remain unchanged.
        /// Compute nodes not listed use their task-defined mounts as-is.
        /// </para>
        /// </summary>
        public MountOverrides ExecutionMountOverrides { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionMountOverrides property is set.
        /// </summary>
        internal bool IsSetExecutionMountOverrides() => this.ExecutionMountOverrides != null;

        /// <summary>
        /// Gets and sets the property ExecutionPriority. 
        /// <para>
        /// Scheduling priority for the execution. Lower values indicate higher priority. Defaults
        /// to 2 when not specified.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2)]
        public int? ExecutionPriority { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionPriority property is set.
        /// </summary>
        internal bool IsSetExecutionPriority() => this.ExecutionPriority.HasValue;

        /// <summary>
        /// Gets and sets the property PipelineName. 
        /// <para>
        /// The name of the pipeline to execute.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string PipelineName { get; set; }

        /// <summary>
        /// Checks to see if the PipelineName property is set.
        /// </summary>
        internal bool IsSetPipelineName() => this.PipelineName != null;

        /// <summary>
        /// Gets and sets the property WorkspaceName. 
        /// <para>
        /// The name of the workspace containing the pipeline.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string WorkspaceName { get; set; }

        /// <summary>
        /// Checks to see if the WorkspaceName property is set.
        /// </summary>
        internal bool IsSetWorkspaceName() => this.WorkspaceName != null;
    }
}
