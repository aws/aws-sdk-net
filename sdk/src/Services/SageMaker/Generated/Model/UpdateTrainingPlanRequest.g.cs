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
    /// Container for the parameters to the UpdateTrainingPlan operation. Use this operation
    /// to update a training plan. You can update the target resources that the plan is associated
    /// with: add a target resource so that more than one type of workload can use the plan's
    /// capacity, or remove one. Specify the complete list of target resources that you want
    /// the plan to have. Your list must differ from the plan's current list by exactly one
    /// target resource. <para> When you add a target resource, the status of its association
    /// is <c>Pending</c> until the target resource can use the plan's capacity, and then
    /// <c>Active</c>. If the association fails, its status is <c>Failed</c>. To try again,
    /// call UpdateTrainingPlan with the same list. To check the status, call <a href="https://docs.aws.amazon.com/sagemaker/latest/APIReference/API_DescribeTrainingPlan.html">DescribeTrainingPlan</a>
    /// and look at <c>ResourceAssociations</c>. To find which target resources a training
    /// plan offering supports, see <c>EligibleResources</c> in the response of <a href="https://docs.aws.amazon.com/sagemaker/latest/APIReference/API_SearchTrainingPlanOfferings.html">SearchTrainingPlanOfferings</a>.
    /// </para> <para> The following rules apply: </para> <ul> <li> <para> Only the account
    /// that owns the training plan can update it. </para> </li> <li> <para> The plan's status
    /// must be <c>Scheduled</c> (bought, and waiting for its start time) or <c>Active</c>
    /// (its capacity is available now). </para> </li> <li> <para> You can't remove the target
    /// resource that the plan was bought for. </para> </li> <li> <para> You can't change
    /// the target resources of an UltraServer plan. </para> </li> </ul>
    /// </summary>
    public partial class UpdateTrainingPlanRequest : AmazonSageMakerRequest
    {
        /// <summary>
        /// Gets and sets the property TargetResources. 
        /// <para>
        /// The complete list of target resources that you want the training plan to have. Include
        /// the plan's current target resources and add or remove exactly one target resource.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1)]
        public List<string> TargetResources { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the TargetResources property is set.
        /// </summary>
        internal bool IsSetTargetResources() => this.TargetResources != null && (this.TargetResources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TrainingPlanArn. 
        /// <para>
        /// The Amazon Resource Name (ARN); of the training plan to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 50, Max = 2048)]
        public string TrainingPlanArn { get; set; }

        /// <summary>
        /// Checks to see if the TrainingPlanArn property is set.
        /// </summary>
        internal bool IsSetTrainingPlanArn() => this.TrainingPlanArn != null;
    }
}
