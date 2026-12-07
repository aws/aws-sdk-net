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

namespace Amazon.DLM.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateLifecyclePolicy operation. Updates the specified
    /// lifecycle policy. <para> For more information about updating a policy, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/view-modify-delete.html#modify">Modify
    /// lifecycle policies</a>. </para>
    /// </summary>
    public partial class UpdateLifecyclePolicyRequest : AmazonDLMRequest
    {
        /// <summary>
        /// Gets and sets the property CopyTags. 
        /// <para>
        ///  <b>[Default and MultiAvailabilityZone policies only]</b> Indicates whether the policy
        /// should copy tags from the source resource to the snapshot or AMI.
        /// </para>
        /// </summary>
        public bool? CopyTags { get; set; }

        /// <summary>
        /// Checks to see if the CopyTags property is set.
        /// </summary>
        internal bool IsSetCopyTags() => this.CopyTags.HasValue;

        /// <summary>
        /// Gets and sets the property CreateInterval. 
        /// <para>
        ///  <b>[Default policies only]</b> Specifies how often the policy should run and create
        /// snapshots or AMIs. The creation frequency can range from 1 to 7 days.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? CreateInterval { get; set; }

        /// <summary>
        /// Checks to see if the CreateInterval property is set.
        /// </summary>
        internal bool IsSetCreateInterval() => this.CreateInterval.HasValue;

        /// <summary>
        /// Gets and sets the property CrossRegionCopyConfiguration. 
        /// <para>
        ///  <b>[MultiAvailabilityZone policies only]</b> Specifies a new <c>CrossRegionCopyConfiguration</c>
        /// for the policy. The value you specify replaces the existing <c>CrossRegionCopyConfiguration</c>
        /// on the policy. To stop creating cross-Region copies, specify an empty configuration
        /// (<c>{}</c>). To leave the existing configuration unchanged, omit this parameter.
        /// </para>
        /// </summary>
        public CrossRegionCopyConfiguration CrossRegionCopyConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CrossRegionCopyConfiguration property is set.
        /// </summary>
        internal bool IsSetCrossRegionCopyConfiguration() => this.CrossRegionCopyConfiguration != null;

        /// <summary>
        /// Gets and sets the property CrossRegionCopyTargets. 
        /// <para>
        ///  <b>[Default policies only]</b> Specifies destination Regions for snapshot or AMI
        /// copies. You can specify up to 3 destination Regions. If you do not want to create
        /// cross-Region copies, omit this parameter.
        /// </para>
        ///  
        /// <para>
        ///  <b>[MultiAvailabilityZone policies only]</b> Use <c>CrossRegionCopyConfiguration</c>
        /// instead.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 3)]
        public List<CrossRegionCopyTarget> CrossRegionCopyTargets { get; set; } = AWSConfigs.InitializeCollections ? new List<CrossRegionCopyTarget>() : null;

        /// <summary>
        /// Checks to see if the CrossRegionCopyTargets property is set.
        /// </summary>
        internal bool IsSetCrossRegionCopyTargets() => this.CrossRegionCopyTargets != null && (this.CrossRegionCopyTargets.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the lifecycle policy.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 500)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Exclusions. 
        /// <para>
        ///  <b>[Default and MultiAvailabilityZone policies only]</b> Specifies exclusion parameters
        /// for volumes or instances for which you do not want to create snapshots or AMIs. The
        /// policy will not create snapshots or AMIs for target resources that match any of the
        /// specified exclusion parameters.
        /// </para>
        /// </summary>
        public Exclusions Exclusions { get; set; }

        /// <summary>
        /// Checks to see if the Exclusions property is set.
        /// </summary>
        internal bool IsSetExclusions() => this.Exclusions != null;

        /// <summary>
        /// Gets and sets the property ExecutionRoleArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the IAM role used to run the operations specified
        /// by the lifecycle policy.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string ExecutionRoleArn { get; set; }

        /// <summary>
        /// Checks to see if the ExecutionRoleArn property is set.
        /// </summary>
        internal bool IsSetExecutionRoleArn() => this.ExecutionRoleArn != null;

        /// <summary>
        /// Gets and sets the property ExtendDeletion. 
        /// <para>
        ///  <b>[Default policies only]</b> Defines the snapshot or AMI retention behavior for
        /// the policy if the source volume or instance is deleted, or if the policy enters the
        /// error, disabled, or deleted state.
        /// </para>
        ///  
        /// <para>
        /// By default (<b>ExtendDeletion=false</b>):
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// If a source resource is deleted, Amazon Data Lifecycle Manager will continue to delete
        /// previously created snapshots or AMIs, up to but not including the last one, based
        /// on the specified retention period. If you want Amazon Data Lifecycle Manager to delete
        /// all snapshots or AMIs, including the last one, specify <c>true</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// If a policy enters the error, disabled, or deleted state, Amazon Data Lifecycle Manager
        /// stops deleting snapshots and AMIs. If you want Amazon Data Lifecycle Manager to continue
        /// deleting snapshots or AMIs, including the last one, if the policy enters one of these
        /// states, specify <c>true</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// If you enable extended deletion (<b>ExtendDeletion=true</b>), you override both default
        /// behaviors simultaneously.
        /// </para>
        ///  
        /// <para>
        /// Default: false
        /// </para>
        /// </summary>
        public bool? ExtendDeletion { get; set; }

        /// <summary>
        /// Checks to see if the ExtendDeletion property is set.
        /// </summary>
        internal bool IsSetExtendDeletion() => this.ExtendDeletion.HasValue;

        /// <summary>
        /// Gets and sets the property PolicyDetails. 
        /// <para>
        /// The configuration of the lifecycle policy. You cannot update the policy type or the
        /// resource type.
        /// </para>
        /// </summary>
        public PolicyDetails PolicyDetails { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDetails property is set.
        /// </summary>
        internal bool IsSetPolicyDetails() => this.PolicyDetails != null;

        /// <summary>
        /// Gets and sets the property PolicyId. 
        /// <para>
        /// The identifier of the lifecycle policy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 64)]
        public string PolicyId { get; set; }

        /// <summary>
        /// Checks to see if the PolicyId property is set.
        /// </summary>
        internal bool IsSetPolicyId() => this.PolicyId != null;

        /// <summary>
        /// Gets and sets the property RetainInterval. 
        /// <para>
        ///  <b>[Default policies only]</b> Specifies how long the policy should retain snapshots
        /// or AMIs before deleting them. The retention period can range from 2 to 14 days, but
        /// it must be greater than the creation frequency to ensure that the policy retains at
        /// least 1 snapshot or AMI at any given time.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1)]
        public int? RetainInterval { get; set; }

        /// <summary>
        /// Checks to see if the RetainInterval property is set.
        /// </summary>
        internal bool IsSetRetainInterval() => this.RetainInterval.HasValue;

        /// <summary>
        /// Gets and sets the property State. 
        /// <para>
        /// The desired activation state of the lifecycle policy after creation.
        /// </para>
        /// </summary>
        public SettablePolicyStateValues State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;
    }
}
