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
    /// The details about the upstream source from which a registry record was detected. Exactly
    /// one member is populated, corresponding to the source type.
    /// </summary>
    public partial class SourceDetails
    {
        /// <summary>
        /// Gets and sets the property AgentcoreGateway. 
        /// <para>
        /// The source details for a registry record that was auto-detected from an Amazon Bedrock
        /// AgentCore Gateway resource. Populated when the source type is <c>AWS::BedrockAgentCore::Gateway</c>.
        /// </para>
        /// </summary>
        public AgentCoreGatewaySourceDetails AgentcoreGateway { get; set; }

        /// <summary>
        /// Checks to see if the AgentcoreGateway property is set.
        /// </summary>
        internal bool IsSetAgentcoreGateway() => this.AgentcoreGateway != null;

        /// <summary>
        /// Gets and sets the property AgentcoreRuntime. 
        /// <para>
        /// The source details for a registry record that was auto-detected from an Amazon Bedrock
        /// AgentCore Runtime resource. Populated when the source type is <c>AWS::BedrockAgentCore::Runtime</c>.
        /// </para>
        /// </summary>
        public AgentCoreRuntimeSourceDetails AgentcoreRuntime { get; set; }

        /// <summary>
        /// Checks to see if the AgentcoreRuntime property is set.
        /// </summary>
        internal bool IsSetAgentcoreRuntime() => this.AgentcoreRuntime != null;

        /// <summary>
        /// Gets and sets the property DevopsAgentAgentSpace. 
        /// <para>
        /// The source details for a registry record that was auto-detected from an Amazon Web
        /// Services DevOps Agent agent space. Populated when the source type is <c>AWS::DevOpsAgent::AgentSpace</c>.
        /// </para>
        /// </summary>
        public DevOpsAgentAgentSpaceSourceDetails DevopsAgentAgentSpace { get; set; }

        /// <summary>
        /// Checks to see if the DevopsAgentAgentSpace property is set.
        /// </summary>
        internal bool IsSetDevopsAgentAgentSpace() => this.DevopsAgentAgentSpace != null;

        /// <summary>
        /// Gets and sets the property EksDeployment. 
        /// <para>
        /// The source details for a registry record that was auto-detected from an Amazon Elastic
        /// Kubernetes Service (Amazon EKS) Deployment. Populated when the source type is <c>AWS::EKS::Deployment</c>.
        /// </para>
        /// </summary>
        public EksDeploymentSourceDetails EksDeployment { get; set; }

        /// <summary>
        /// Checks to see if the EksDeployment property is set.
        /// </summary>
        internal bool IsSetEksDeployment() => this.EksDeployment != null;

        /// <summary>
        /// Gets and sets the property QuickAgent. 
        /// <para>
        /// The source details for a registry record that was auto-detected from an Amazon Quick
        /// agent. Populated when the source type is <c>AWS::QuickSight::Agent</c>.
        /// </para>
        /// </summary>
        public QuickAgentSourceDetails QuickAgent { get; set; }

        /// <summary>
        /// Checks to see if the QuickAgent property is set.
        /// </summary>
        internal bool IsSetQuickAgent() => this.QuickAgent != null;
    }
}
