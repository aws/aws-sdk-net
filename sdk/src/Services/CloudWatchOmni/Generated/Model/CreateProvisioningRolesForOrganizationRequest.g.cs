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
    /// Container for the parameters to the CreateProvisioningRolesForOrganization operation.
    /// Creates the IAM roles that an organization member account needs before a space can
    /// be set up in it: the provisioning role, the space data access role, and the dataset
    /// integration role. It also creates an AgentCore evaluation role when `agentCoreEvaluationRoleConfiguration`
    /// is set. The provisioning role is reused when it already exists in the target account.
    /// The other roles are created once per `clientToken`: retrying with the same token and
    /// input returns the same roles. The caller must be the organization's management account
    /// or a delegated administrator with an access grant on the organization domain. The
    /// target account must be an active member of the same organization as the domain, and
    /// must not be the management account. Fails with ServiceQuotaExceededException when
    /// the target member account already has the maximum number of roles of a type the call
    /// creates, or has reached an IAM quota.
    /// </summary>
    public partial class CreateProvisioningRolesForOrganizationRequest : AmazonCloudWatchOmniRequest
    {
        /// <summary>
        /// Gets and sets the property AgentCoreEvaluationRoleConfiguration. Settings for the
        /// AgentCore evaluation role. Omit this to create none.
        /// </summary>
        public AgentCoreEvaluationRoleConfiguration AgentCoreEvaluationRoleConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AgentCoreEvaluationRoleConfiguration property is set.
        /// </summary>
        internal bool IsSetAgentCoreEvaluationRoleConfiguration() => this.AgentCoreEvaluationRoleConfiguration != null;

        /// <summary>
        /// Gets and sets the property ClientToken. A unique token that makes retries create a
        /// single set of roles. Reusing a token with different input is an error. A concurrent
        /// request with the same token returns a ConflictException and can be retried.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DomainId. The ID of the organization domain.
        /// </summary>
        [AWSProperty(Required = true)]
        public string DomainId { get; set; }

        /// <summary>
        /// Checks to see if the DomainId property is set.
        /// </summary>
        internal bool IsSetDomainId() => this.DomainId != null;

        /// <summary>
        /// Gets and sets the property SpaceDataAccessRoleConfiguration. Settings for the space
        /// data access role, which is always created. Omit for the default: only CloudWatchOmniSpaceAccessPolicy
        /// is attached.
        /// </summary>
        public SpaceDataAccessRoleConfiguration SpaceDataAccessRoleConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SpaceDataAccessRoleConfiguration property is set.
        /// </summary>
        internal bool IsSetSpaceDataAccessRoleConfiguration() => this.SpaceDataAccessRoleConfiguration != null;

        /// <summary>
        /// Gets and sets the property TargetAccountId. The ID of the member account to create
        /// the roles in.
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string TargetAccountId { get; set; }

        /// <summary>
        /// Checks to see if the TargetAccountId property is set.
        /// </summary>
        internal bool IsSetTargetAccountId() => this.TargetAccountId != null;
    }
}
