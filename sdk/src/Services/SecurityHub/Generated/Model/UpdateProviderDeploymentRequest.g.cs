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

namespace Amazon.SecurityHub.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateProviderDeployment operation. Updates a
    /// provider deployment. Specify only the parameters that you want to change. The update
    /// doesn't change the resources in your accounts. The changes apply the next time the
    /// deployment starts, when you call <c>StartProviderDeployment</c> or when Security Hub
    /// starts it automatically. <para> Only the Security Hub delegated administrator account
    /// can call this operation. You can't update a deployment if its status is <c>CAPABILITY_PROVISIONING_IN_PROGRESS</c>,
    /// <c>DEPLOYING</c>, <c>DELETING</c>, or <c>DELETE_FAILED</c>. For more information,
    /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-update.html#securityhub-v2-extended-plan-deployment-setup-update">Updating
    /// a deployment</a> in the <i>Security Hub User Guide</i>. </para>
    /// </summary>
    public partial class UpdateProviderDeploymentRequest : AmazonSecurityHubRequest
    {
        /// <summary>
        /// Gets and sets the property AutoDeploymentMode. 
        /// <para>
        /// Specifies whether Security Hub starts the deployment automatically after the provider
        /// completes the provisioning. If you don't specify this parameter, the current mode
        /// doesn't change.
        /// </para>
        /// </summary>
        public AutoDeploymentMode AutoDeploymentMode { get; set; }

        /// <summary>
        /// Checks to see if the AutoDeploymentMode property is set.
        /// </summary>
        internal bool IsSetAutoDeploymentMode() => this.AutoDeploymentMode != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to make sure that the operation
        /// completes no more than one time. If this token matches a previous request, Security
        /// Hub returns the result of the first request and doesn't perform the operation again.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 63)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property CrossAccountRoleArns. 
        /// <para>
        /// The ARN of a role in the management account of your organization. Security Hub assumes
        /// this role by chaining from the deployment invoker role. If you don't specify this
        /// parameter, the current role doesn't change. If you specify it and the capability deploys
        /// from the management account, the list must contain one ARN in the management account
        /// of your organization. If the capability doesn't deploy from the management account,
        /// don't specify an ARN. For the account that each capability deploys from, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment.html#securityhub-v2-extended-plan-deployment-supported-products">Supported
        /// products</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 1)]
        public List<string> CrossAccountRoleArns { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the CrossAccountRoleArns property is set.
        /// </summary>
        internal bool IsSetCrossAccountRoleArns() => this.CrossAccountRoleArns != null && (this.CrossAccountRoleArns.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DeploymentId. 
        /// <para>
        /// The identifier of the provider deployment to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string DeploymentId { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentId property is set.
        /// </summary>
        internal bool IsSetDeploymentId() => this.DeploymentId != null;

        /// <summary>
        /// Gets and sets the property DeploymentParameters. 
        /// <para>
        /// Values for the parameters of the capability template, as key-value pairs. You can
        /// specify up to 100 parameters. Security Hub validates the parameters against the capability
        /// template version of the deployment. This list replaces all current deployment parameters.
        /// Include each parameter that you want to keep. If you don't specify this parameter,
        /// the current deployment parameters don't change. For the parameters of each capability,
        /// see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-setup.html#securityhub-v2-extended-plan-deployment-prereqs-provider-keys">Tenant
        /// data and deployment parameters</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<DeploymentParameter> DeploymentParameters { get; set; } = AWSConfigs.InitializeCollections ? new List<DeploymentParameter>() : null;

        /// <summary>
        /// Checks to see if the DeploymentParameters property is set.
        /// </summary>
        internal bool IsSetDeploymentParameters() => this.DeploymentParameters != null && (this.DeploymentParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DeploymentTargets. 
        /// <para>
        /// The organizational units (OUs) or the organization root to deploy to. This value replaces
        /// the current targets. If you don't specify this parameter, the current targets don't
        /// change.
        /// </para>
        /// </summary>
        public DeploymentTargets DeploymentTargets { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentTargets property is set.
        /// </summary>
        internal bool IsSetDeploymentTargets() => this.DeploymentTargets != null;

        /// <summary>
        /// Gets and sets the property InvokerRoleArn. 
        /// <para>
        /// The ARN of the deployment invoker role. The principal that calls this operation must
        /// have <c>iam:PassRole</c> permission on this role. If you don't specify this parameter,
        /// the current role doesn't change. For more information, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-prereqs.html">Prerequisites
        /// for auto deployment of Extended plan products</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string InvokerRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the InvokerRoleArn property is set.
        /// </summary>
        internal bool IsSetInvokerRoleArn() => this.InvokerRoleArn != null;

        /// <summary>
        /// Gets and sets the property TargetRegions. 
        /// <para>
        /// The Amazon Web Services Regions to deploy to. If the capability supports multiple
        /// Regions, specify 1–50 unique Regions. Otherwise, specify only the Region of the endpoint
        /// that you call. This list replaces the current Regions. If you don't specify this parameter,
        /// the current Regions don't change.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public List<string> TargetRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the TargetRegions property is set.
        /// </summary>
        internal bool IsSetTargetRegions() => this.TargetRegions != null && (this.TargetRegions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
