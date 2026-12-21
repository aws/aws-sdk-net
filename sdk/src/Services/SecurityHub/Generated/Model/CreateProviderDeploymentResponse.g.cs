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
    /// This is the response object from the CreateProviderDeployment operation.
    /// </summary>
    public partial class CreateProviderDeploymentResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property AutoDeploymentMode. 
        /// <para>
        /// Shows whether Security Hub starts the deployment automatically after the provider
        /// completes the provisioning.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AutoDeploymentMode AutoDeploymentMode { get; set; }

        /// <summary>
        /// Checks to see if the AutoDeploymentMode property is set.
        /// </summary>
        internal bool IsSetAutoDeploymentMode() => this.AutoDeploymentMode != null;

        /// <summary>
        /// Gets and sets the property CapabilityId. 
        /// <para>
        /// The identifier of the capability that the deployment deploys.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CapabilityId { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityId property is set.
        /// </summary>
        internal bool IsSetCapabilityId() => this.CapabilityId != null;

        /// <summary>
        /// Gets and sets the property CapabilityVersion. 
        /// <para>
        /// The version of the capability template that the deployment uses.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string CapabilityVersion { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityVersion property is set.
        /// </summary>
        internal bool IsSetCapabilityVersion() => this.CapabilityVersion != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the deployment was created.
        /// </para>
        ///  
        /// <para>
        /// For more information about the validation and formatting of timestamp fields in Security
        /// Hub, see <a href="https://docs.aws.amazon.com/securityhub/1.0/APIReference/Welcome.html#timestamps">Timestamps</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property CrossAccountRoleArns. 
        /// <para>
        /// The ARN of the management account role. This parameter is present only if the deployment
        /// uses a management account role.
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
        /// Gets and sets the property DeploymentArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the provider deployment.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string DeploymentArn { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentArn property is set.
        /// </summary>
        internal bool IsSetDeploymentArn() => this.DeploymentArn != null;

        /// <summary>
        /// Gets and sets the property DeploymentId. 
        /// <para>
        /// The unique identifier of the provider deployment.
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
        /// The values that you specified for the parameters of the capability template.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 100)]
        public List<DeploymentParameter> DeploymentParameters { get; set; } = AWSConfigs.InitializeCollections ? new List<DeploymentParameter>() : null;

        /// <summary>
        /// Checks to see if the DeploymentParameters property is set.
        /// </summary>
        internal bool IsSetDeploymentParameters() => this.DeploymentParameters != null && (this.DeploymentParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DeploymentRequestToken. 
        /// <para>
        /// The <c>ClientRequestToken</c> that Security Hub passed to CloudFormation when it last
        /// started the deployment. Use this token to find the matching CloudFormation stack operation.
        /// </para>
        /// </summary>
        public string DeploymentRequestToken { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentRequestToken property is set.
        /// </summary>
        internal bool IsSetDeploymentRequestToken() => this.DeploymentRequestToken != null;

        /// <summary>
        /// Gets and sets the property DeploymentResourceArn. 
        /// <para>
        /// The ARN of the CloudFormation stack that the deployment creates. This parameter is
        /// present only after the deployment starts for the first time.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 20, Max = 2048)]
        public string DeploymentResourceArn { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentResourceArn property is set.
        /// </summary>
        internal bool IsSetDeploymentResourceArn() => this.DeploymentResourceArn != null;

        /// <summary>
        /// Gets and sets the property DeploymentStatus. 
        /// <para>
        /// The status of the deployment. For the meaning of each status, see <a href="https://docs.aws.amazon.com/securityhub/latest/userguide/securityhub-v2-extended-plan-deployment-monitor.html#securityhub-v2-extended-plan-deployment-status">Deployment
        /// statuses</a> in the <i>Security Hub User Guide</i>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DeploymentStatus DeploymentStatus { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentStatus property is set.
        /// </summary>
        internal bool IsSetDeploymentStatus() => this.DeploymentStatus != null;

        /// <summary>
        /// Gets and sets the property DeploymentStatusReason. 
        /// <para>
        /// Describes why the deployment is in a failed status. This parameter is present when
        /// <c>DeploymentStatus</c> is <c>CAPABILITY_PROVISIONING_FAILED</c>, <c>DEPLOY_FAILED</c>,
        /// or <c>DELETE_FAILED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string DeploymentStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentStatusReason property is set.
        /// </summary>
        internal bool IsSetDeploymentStatusReason() => this.DeploymentStatusReason != null;

        /// <summary>
        /// Gets and sets the property DeploymentTargets. 
        /// <para>
        /// The organizational units (OUs) or the organization root that the deployment targets.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DeploymentTargets DeploymentTargets { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentTargets property is set.
        /// </summary>
        internal bool IsSetDeploymentTargets() => this.DeploymentTargets != null;

        /// <summary>
        /// Gets and sets the property InvokerRoleArn. 
        /// <para>
        /// The ARN of the deployment invoker role.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string InvokerRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the InvokerRoleArn property is set.
        /// </summary>
        internal bool IsSetInvokerRoleArn() => this.InvokerRoleArn != null;

        /// <summary>
        /// Gets and sets the property ProductId. 
        /// <para>
        /// The identifier of the Extended plan product that the deployment is for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 255)]
        public string ProductId { get; set; }

        /// <summary>
        /// Checks to see if the ProductId property is set.
        /// </summary>
        internal bool IsSetProductId() => this.ProductId != null;

        /// <summary>
        /// Gets and sets the property StartedAt. 
        /// <para>
        /// The date and time when the most recent deployment started.
        /// </para>
        ///  
        /// <para>
        /// For more information about the validation and formatting of timestamp fields in Security
        /// Hub, see <a href="https://docs.aws.amazon.com/securityhub/1.0/APIReference/Welcome.html#timestamps">Timestamps</a>.
        /// </para>
        /// </summary>
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property TargetRegions. 
        /// <para>
        /// The Amazon Web Services Regions that the deployment targets.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 50)]
        public List<string> TargetRegions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the TargetRegions property is set.
        /// </summary>
        internal bool IsSetTargetRegions() => this.TargetRegions != null && (this.TargetRegions.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TenantId. 
        /// <para>
        /// The identifier of the provider tenant that the deployment is for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string TenantId { get; set; }

        /// <summary>
        /// Checks to see if the TenantId property is set.
        /// </summary>
        internal bool IsSetTenantId() => this.TenantId != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The date and time when the deployment was last updated.
        /// </para>
        ///  
        /// <para>
        /// For more information about the validation and formatting of timestamp fields in Security
        /// Hub, see <a href="https://docs.aws.amazon.com/securityhub/1.0/APIReference/Welcome.html#timestamps">Timestamps</a>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;
    }
}
