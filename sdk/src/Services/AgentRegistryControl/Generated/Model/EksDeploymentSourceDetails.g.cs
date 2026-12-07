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

namespace Amazon.AgentRegistryControl.Model
{
    /// <summary>
    /// The source details for a registry record that was auto-detected from an Amazon Elastic
    /// Kubernetes Service (Amazon EKS) Deployment.
    /// </summary>
    public partial class EksDeploymentSourceDetails
    {
        /// <summary>
        /// Gets and sets the property ClusterArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Amazon Elastic Kubernetes Service (Amazon EKS)
        /// cluster that runs the Deployment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string ClusterArn { get; set; }

        /// <summary>
        /// Checks to see if the ClusterArn property is set.
        /// </summary>
        internal bool IsSetClusterArn() => this.ClusterArn != null;

        /// <summary>
        /// Gets and sets the property DeploymentName. 
        /// <para>
        /// The name of the Kubernetes Deployment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 253)]
        public string DeploymentName { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentName property is set.
        /// </summary>
        internal bool IsSetDeploymentName() => this.DeploymentName != null;

        /// <summary>
        /// Gets and sets the property Namespace. 
        /// <para>
        /// The Kubernetes namespace of the Deployment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string Namespace { get; set; }

        /// <summary>
        /// Checks to see if the Namespace property is set.
        /// </summary>
        internal bool IsSetNamespace() => this.Namespace != null;

        /// <summary>
        /// Gets and sets the property ServiceAccountName. 
        /// <para>
        /// The Kubernetes service account that the Deployment's pods run as. Absent when the
        /// pod template does not set one, in which case the pods run as the namespace's default
        /// service account.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 253)]
        public string ServiceAccountName { get; set; }

        /// <summary>
        /// Checks to see if the ServiceAccountName property is set.
        /// </summary>
        internal bool IsSetServiceAccountName() => this.ServiceAccountName != null;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityTemplateArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM workload identity template of the Amazon
        /// EKS Pod Identity association for the Deployment's service account. Absent when the
        /// service account has no association, the association has no template, or its workload
        /// identity is disabled.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1011)]
        public string WorkloadIdentityTemplateArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityTemplateArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityTemplateArn() => this.WorkloadIdentityTemplateArn != null;

        /// <summary>
        /// Gets and sets the property WorkloadType. 
        /// <para>
        /// The value of the <c>agent-registry.amazonaws.com/workload-type</c> label on the Deployment.
        /// The registry record type is derived from this value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 63)]
        public string WorkloadType { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadType property is set.
        /// </summary>
        internal bool IsSetWorkloadType() => this.WorkloadType != null;
    }
}
