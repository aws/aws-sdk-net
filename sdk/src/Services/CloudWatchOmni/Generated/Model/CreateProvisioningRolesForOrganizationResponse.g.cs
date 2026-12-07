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

namespace Amazon.CloudWatchOmni.Model
{
    /// <summary>
    /// This is the response object from the CreateProvisioningRolesForOrganization operation.
    /// </summary>
    public partial class CreateProvisioningRolesForOrganizationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AgentCoreEvaluationRole. The AgentCore evaluation role
        /// in the target account, for the service's Region. Present only when `agentCoreEvaluationRoleConfiguration`
        /// is set.
        /// </summary>
        public AgentCoreEvaluationRole AgentCoreEvaluationRole { get; set; }

        /// <summary>
        /// Checks to see if the AgentCoreEvaluationRole property is set.
        /// </summary>
        internal bool IsSetAgentCoreEvaluationRole() => this.AgentCoreEvaluationRole != null;

        /// <summary>
        /// Gets and sets the property DatasetIntegrationRole. The dataset integration role in
        /// the target account.
        /// </summary>
        [AWSProperty(Required = true)]
        public DatasetIntegrationRole DatasetIntegrationRole { get; set; }

        /// <summary>
        /// Checks to see if the DatasetIntegrationRole property is set.
        /// </summary>
        internal bool IsSetDatasetIntegrationRole() => this.DatasetIntegrationRole != null;

        /// <summary>
        /// Gets and sets the property ProvisioningRole. The provisioning role in the target account.
        /// </summary>
        [AWSProperty(Required = true)]
        public ProvisioningRole ProvisioningRole { get; set; }

        /// <summary>
        /// Checks to see if the ProvisioningRole property is set.
        /// </summary>
        internal bool IsSetProvisioningRole() => this.ProvisioningRole != null;

        /// <summary>
        /// Gets and sets the property SpaceDataAccessRole. The space data access role in the
        /// target account.
        /// </summary>
        [AWSProperty(Required = true)]
        public SpaceDataAccessRole SpaceDataAccessRole { get; set; }

        /// <summary>
        /// Checks to see if the SpaceDataAccessRole property is set.
        /// </summary>
        internal bool IsSetSpaceDataAccessRole() => this.SpaceDataAccessRole != null;
    }
}
