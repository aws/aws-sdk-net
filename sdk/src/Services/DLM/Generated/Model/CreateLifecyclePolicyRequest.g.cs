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
    /// Container for the parameters to the CreateLifecyclePolicy operation. Creates an Amazon
    /// Data Lifecycle Manager lifecycle policy. Amazon Data Lifecycle Manager supports the
    /// following policy types: <ul> <li> <para> Custom EBS snapshot policy </para> </li>
    /// <li> <para> Custom EBS-backed AMI policy </para> </li> <li> <para> Cross-account copy
    /// event policy </para> </li> <li> <para> Default policy for EBS snapshots </para> </li>
    /// <li> <para> Default policy for EBS-backed AMIs </para> </li> <li> <para> MultiAvailabilityZone
    /// policy for EBS snapshots </para> </li> </ul> <para> For more information, see <a href="https://docs.aws.amazon.com/AWSEC2/latest/UserGuide/policy-differences.html">
    /// Default policies vs custom policies</a>. </para> <important> <para> If you create
    /// a default policy, you can specify the request parameters either in the request body,
    /// or in the PolicyDetails request structure, but not both. </para> <para> If you create
    /// a MultiAvailabilityZone policy, specify the request parameters in the request body.
    /// You can't use the PolicyDetails request structure. </para> </important>
    /// </summary>
    public partial class CreateLifecyclePolicyRequest : AmazonDLMRequest
    {
        /// <summary>
        /// Gets and sets the property CopyTags. 
        /// <para>
        ///  <b>[Default and MultiAvailabilityZone policies only]</b> Indicates whether the policy
        /// should copy tags from the source resource to the snapshot or AMI. If you do not specify
        /// a value, the default is <c>false</c>.
        /// </para>
        ///  
        /// <para>
        /// Default: false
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
        /// snapshots or AMIs. The creation frequency can range from 1 to 7 days. If you do not
        /// specify a value, the default is 1.
        /// </para>
        ///  
        /// <para>
        /// Default: 1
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
        ///  <b>[MultiAvailabilityZone policies only]</b> Specifies cross-Region copy settings
        /// for the policy. You can copy each snapshot to up to 3 destination Regions, at a minimum
        /// copy interval of 1 hour. If you do not want to create cross-Region copies, omit this
        /// parameter.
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
        /// Gets and sets the property DefaultPolicy. 
        /// <para>
        ///  <b>[Default policies only]</b> Specify the type of default policy to create.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// To create a default policy for EBS snapshots, that creates snapshots of all volumes
        /// in the Region that do not have recent backups, specify <c>VOLUME</c>.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// To create a default policy for EBS-backed AMIs, that creates EBS-backed AMIs from
        /// all instances in the Region that do not have recent backups, specify <c>INSTANCE</c>.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DefaultPolicyTypeValues DefaultPolicy { get; set; }

        /// <summary>
        /// Checks to see if the DefaultPolicy property is set.
        /// </summary>
        internal bool IsSetDefaultPolicy() => this.DefaultPolicy != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of the lifecycle policy. The characters ^[0-9A-Za-z _-]+$ are supported.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 500)]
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
        [AWSProperty(Required = true, Min = 0, Max = 2048)]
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
        /// If you do not specify a value, the default is <c>false</c>.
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
        /// Gets and sets the property PolicyClass. 
        /// <para>
        /// Specifies the class of the lifecycle policy. A policy's class defines its overall
        /// behavior, including target selection, cadence, and retention. Currently, the only
        /// supported class is:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MULTI_AVAILABILITY_ZONE_POLICY</c> - Creates a MultiAvailabilityZone policy that
        /// takes a snapshot of each Multi-AZ volume every 15 minutes and retains only the most
        /// recent completed snapshot. If a snapshot takes longer than 15 minutes, the policy
        /// creates the next snapshot as soon as the previous one completes. MultiAvailabilityZone
        /// policies create EBS snapshots only. They do not create EBS-backed AMIs. You can create
        /// one MultiAvailabilityZone policy per Region.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public PolicyClassValues PolicyClass { get; set; }

        /// <summary>
        /// Checks to see if the PolicyClass property is set.
        /// </summary>
        internal bool IsSetPolicyClass() => this.PolicyClass != null;

        /// <summary>
        /// Gets and sets the property PolicyDetails. 
        /// <para>
        /// The configuration details of the lifecycle policy.
        /// </para>
        ///  <important> 
        /// <para>
        /// If you create a default policy, you can specify the request parameters either in the
        /// request body, or in the PolicyDetails request structure, but not both.
        /// </para>
        ///  
        /// <para>
        /// If you create a MultiAvailabilityZone policy, specify the request parameters in the
        /// request body. You can't use the PolicyDetails request structure.
        /// </para>
        ///  </important>
        /// </summary>
        public PolicyDetails PolicyDetails { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDetails property is set.
        /// </summary>
        internal bool IsSetPolicyDetails() => this.PolicyDetails != null;

        /// <summary>
        /// Gets and sets the property RetainInterval. 
        /// <para>
        ///  <b>[Default policies only]</b> Specifies how long the policy should retain snapshots
        /// or AMIs before deleting them. The retention period can range from 2 to 14 days, but
        /// it must be greater than the creation frequency to ensure that the policy retains at
        /// least 1 snapshot or AMI at any given time. If you do not specify a value, the default
        /// is 7.
        /// </para>
        ///  
        /// <para>
        /// Default: 7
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
        /// The activation state of the lifecycle policy after creation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SettablePolicyStateValues State { get; set; }

        /// <summary>
        /// Checks to see if the State property is set.
        /// </summary>
        internal bool IsSetState() => this.State != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to apply to the lifecycle policy during creation.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
