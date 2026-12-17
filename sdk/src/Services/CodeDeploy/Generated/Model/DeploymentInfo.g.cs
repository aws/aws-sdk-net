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

namespace Amazon.CodeDeploy.Model
{
    /// <summary>
    /// Information about a deployment.
    /// </summary>
    public partial class DeploymentInfo
    {
        /// <summary>
        /// Gets and sets the property AdditionalDeploymentStatusInfo. 
        /// <para>
        /// Provides information about the results of a deployment, such as whether instances
        /// in the original environment in a blue/green deployment were not terminated.
        /// </para>
        /// </summary>
        public string AdditionalDeploymentStatusInfo { get; set; }

        /// <summary>
        /// Checks to see if the AdditionalDeploymentStatusInfo property is set.
        /// </summary>
        internal bool IsSetAdditionalDeploymentStatusInfo() => this.AdditionalDeploymentStatusInfo != null;

        /// <summary>
        /// Gets and sets the property ApplicationName. 
        /// <para>
        /// The application name.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string ApplicationName { get; set; }

        /// <summary>
        /// Checks to see if the ApplicationName property is set.
        /// </summary>
        internal bool IsSetApplicationName() => this.ApplicationName != null;

        /// <summary>
        /// Gets and sets the property AutoRollbackConfiguration. 
        /// <para>
        /// Information about the automatic rollback configuration associated with the deployment.
        /// </para>
        /// </summary>
        public AutoRollbackConfiguration AutoRollbackConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AutoRollbackConfiguration property is set.
        /// </summary>
        internal bool IsSetAutoRollbackConfiguration() => this.AutoRollbackConfiguration != null;

        /// <summary>
        /// Gets and sets the property BlueGreenDeploymentConfiguration. 
        /// <para>
        /// Information about blue/green deployment options for this deployment.
        /// </para>
        /// </summary>
        public BlueGreenDeploymentConfiguration BlueGreenDeploymentConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the BlueGreenDeploymentConfiguration property is set.
        /// </summary>
        internal bool IsSetBlueGreenDeploymentConfiguration() => this.BlueGreenDeploymentConfiguration != null;

        /// <summary>
        /// Gets and sets the property CompleteTime. 
        /// <para>
        /// A timestamp that indicates when the deployment was complete.
        /// </para>
        /// </summary>
        public DateTime? CompleteTime { get; set; }

        /// <summary>
        /// Checks to see if the CompleteTime property is set.
        /// </summary>
        internal bool IsSetCompleteTime() => this.CompleteTime.HasValue;

        /// <summary>
        /// Gets and sets the property ComputePlatform. 
        /// <para>
        /// The destination platform type for the deployment (<c>Lambda</c>, <c>Server</c>, or
        /// <c>ECS</c>).
        /// </para>
        /// </summary>
        public ComputePlatform ComputePlatform { get; set; }

        /// <summary>
        /// Checks to see if the ComputePlatform property is set.
        /// </summary>
        internal bool IsSetComputePlatform() => this.ComputePlatform != null;

        /// <summary>
        /// Gets and sets the property CreateTime. 
        /// <para>
        /// A timestamp that indicates when the deployment was created.
        /// </para>
        /// </summary>
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// Checks to see if the CreateTime property is set.
        /// </summary>
        internal bool IsSetCreateTime() => this.CreateTime.HasValue;

        /// <summary>
        /// Gets and sets the property Creator. 
        /// <para>
        /// The means by which the deployment was created:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>user</c>: A user created the deployment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>autoscaling</c>: Amazon EC2 Auto Scaling created the deployment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>codeDeployRollback</c>: A rollback process created the deployment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CodeDeployAutoUpdate</c>: An auto-update process created the deployment when it
        /// detected outdated Amazon EC2 instances.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public DeploymentCreator Creator { get; set; }

        /// <summary>
        /// Checks to see if the Creator property is set.
        /// </summary>
        internal bool IsSetCreator() => this.Creator != null;

        /// <summary>
        /// Gets and sets the property DeploymentConfigName. 
        /// <para>
        ///  The deployment configuration name. 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string DeploymentConfigName { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentConfigName property is set.
        /// </summary>
        internal bool IsSetDeploymentConfigName() => this.DeploymentConfigName != null;

        /// <summary>
        /// Gets and sets the property DeploymentGroupName. 
        /// <para>
        ///  The deployment group name. 
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public string DeploymentGroupName { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentGroupName property is set.
        /// </summary>
        internal bool IsSetDeploymentGroupName() => this.DeploymentGroupName != null;

        /// <summary>
        /// Gets and sets the property DeploymentId. 
        /// <para>
        ///  The unique ID of a deployment. 
        /// </para>
        /// </summary>
        public string DeploymentId { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentId property is set.
        /// </summary>
        internal bool IsSetDeploymentId() => this.DeploymentId != null;

        /// <summary>
        /// Gets and sets the property DeploymentMode. 
        /// <para>
        /// The deployment's type. Valid values are:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>STANDARD</c>: The deployment installed the specified revision.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RESTART</c>: The deployment restarted the application on the target instances
        /// using the revision from the deployment group's last successful deployment, without
        /// downloading a new revision.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This field is absent for deployments created before <c>deploymentMode</c> existed,
        /// and for <c>STANDARD</c> deployments. An absent value must not be interpreted as <c>STANDARD</c>;
        /// it simply means no value was recorded either way.
        /// </para>
        /// </summary>
        public DeploymentMode DeploymentMode { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentMode property is set.
        /// </summary>
        internal bool IsSetDeploymentMode() => this.DeploymentMode != null;

        /// <summary>
        /// Gets and sets the property DeploymentOverview. 
        /// <para>
        /// A summary of the deployment status of the instances in the deployment.
        /// </para>
        /// </summary>
        public DeploymentOverview DeploymentOverview { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentOverview property is set.
        /// </summary>
        internal bool IsSetDeploymentOverview() => this.DeploymentOverview != null;

        /// <summary>
        /// Gets and sets the property DeploymentStatusMessages. 
        /// <para>
        /// Messages that contain information about the status of a deployment.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> DeploymentStatusMessages { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the DeploymentStatusMessages property is set.
        /// </summary>
        internal bool IsSetDeploymentStatusMessages() => this.DeploymentStatusMessages != null && (this.DeploymentStatusMessages.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property DeploymentStyle. 
        /// <para>
        /// Information about the type of deployment, either in-place or blue/green, you want
        /// to run and whether to route deployment traffic behind a load balancer.
        /// </para>
        /// </summary>
        public DeploymentStyle DeploymentStyle { get; set; }

        /// <summary>
        /// Checks to see if the DeploymentStyle property is set.
        /// </summary>
        internal bool IsSetDeploymentStyle() => this.DeploymentStyle != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A comment about the deployment.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Ec2DeploymentOptions.
        /// </summary>
        public EC2DeploymentOptions Ec2DeploymentOptions { get; set; }

        /// <summary>
        /// Checks to see if the Ec2DeploymentOptions property is set.
        /// </summary>
        internal bool IsSetEc2DeploymentOptions() => this.Ec2DeploymentOptions != null;

        /// <summary>
        /// Gets and sets the property ErrorInformation. 
        /// <para>
        /// Information about any error associated with this deployment.
        /// </para>
        /// </summary>
        public ErrorInformation ErrorInformation { get; set; }

        /// <summary>
        /// Checks to see if the ErrorInformation property is set.
        /// </summary>
        internal bool IsSetErrorInformation() => this.ErrorInformation != null;

        /// <summary>
        /// Gets and sets the property ExternalId. 
        /// <para>
        /// The unique ID for an external resource (for example, a CloudFormation stack ID) that
        /// is linked to this deployment.
        /// </para>
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Checks to see if the ExternalId property is set.
        /// </summary>
        internal bool IsSetExternalId() => this.ExternalId != null;

        /// <summary>
        /// Gets and sets the property FileExistsBehavior. 
        /// <para>
        /// Information about how CodeDeploy handles files that already exist in a deployment
        /// target location but weren't part of the previous successful deployment.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>DISALLOW</c>: The deployment fails. This is also the default behavior if no option
        /// is specified.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>OVERWRITE</c>: The version of the file from the application revision currently
        /// being deployed replaces the version already on the instance.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>RETAIN</c>: The version of the file already on the instance is kept and used as
        /// part of the new deployment.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public FileExistsBehavior FileExistsBehavior { get; set; }

        /// <summary>
        /// Checks to see if the FileExistsBehavior property is set.
        /// </summary>
        internal bool IsSetFileExistsBehavior() => this.FileExistsBehavior != null;

        /// <summary>
        /// Gets and sets the property IgnoreApplicationStopFailures. 
        /// <para>
        ///  If true, then if an <c>ApplicationStop</c>, <c>BeforeBlockTraffic</c>, or <c>AfterBlockTraffic</c>
        /// deployment lifecycle event to an instance fails, then the deployment continues to
        /// the next deployment lifecycle event. For example, if <c>ApplicationStop</c> fails,
        /// the deployment continues with DownloadBundle. If <c>BeforeBlockTraffic</c> fails,
        /// the deployment continues with <c>BlockTraffic</c>. If <c>AfterBlockTraffic</c> fails,
        /// the deployment continues with <c>ApplicationStop</c>. 
        /// </para>
        ///  
        /// <para>
        ///  If false or not specified, then if a lifecycle event fails during a deployment to
        /// an instance, that deployment fails. If deployment to that instance is part of an overall
        /// deployment and the number of healthy hosts is not less than the minimum number of
        /// healthy hosts, then a deployment to the next instance is attempted. 
        /// </para>
        ///  
        /// <para>
        ///  During a deployment, the CodeDeploy agent runs the scripts specified for <c>ApplicationStop</c>,
        /// <c>BeforeBlockTraffic</c>, and <c>AfterBlockTraffic</c> in the AppSpec file from the
        /// previous successful deployment. (All other scripts are run from the AppSpec file in
        /// the current deployment.) If one of these scripts contains an error and does not run
        /// successfully, the deployment can fail. 
        /// </para>
        ///  
        /// <para>
        ///  If the cause of the failure is a script from the last successful deployment that
        /// will never run successfully, create a new deployment and use <c>ignoreApplicationStopFailures</c>
        /// to specify that the <c>ApplicationStop</c>, <c>BeforeBlockTraffic</c>, and <c>AfterBlockTraffic</c>
        /// failures should be ignored. 
        /// </para>
        /// </summary>
        public bool? IgnoreApplicationStopFailures { get; set; }

        /// <summary>
        /// Checks to see if the IgnoreApplicationStopFailures property is set.
        /// </summary>
        internal bool IsSetIgnoreApplicationStopFailures() => this.IgnoreApplicationStopFailures.HasValue;

        /// <summary>
        /// Gets and sets the property InstanceTerminationWaitTimeStarted. 
        /// <para>
        /// Indicates whether the wait period set for the termination of instances in the original
        /// environment has started. Status is 'false' if the KEEP_ALIVE option is specified.
        /// Otherwise, 'true' as soon as the termination wait period starts.
        /// </para>
        /// </summary>
        public bool? InstanceTerminationWaitTimeStarted { get; set; }

        /// <summary>
        /// Checks to see if the InstanceTerminationWaitTimeStarted property is set.
        /// </summary>
        internal bool IsSetInstanceTerminationWaitTimeStarted() => this.InstanceTerminationWaitTimeStarted.HasValue;

        /// <summary>
        /// Gets and sets the property LoadBalancerInfo. 
        /// <para>
        /// Information about the load balancer used in the deployment.
        /// </para>
        /// </summary>
        public LoadBalancerInfo LoadBalancerInfo { get; set; }

        /// <summary>
        /// Checks to see if the LoadBalancerInfo property is set.
        /// </summary>
        internal bool IsSetLoadBalancerInfo() => this.LoadBalancerInfo != null;

        /// <summary>
        /// Gets and sets the property OverrideAlarmConfiguration.
        /// </summary>
        public AlarmConfiguration OverrideAlarmConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OverrideAlarmConfiguration property is set.
        /// </summary>
        internal bool IsSetOverrideAlarmConfiguration() => this.OverrideAlarmConfiguration != null;

        /// <summary>
        /// Gets and sets the property PreviousRevision. 
        /// <para>
        /// Information about the application revision that was deployed to the deployment group
        /// before the most recent successful deployment.
        /// </para>
        /// </summary>
        public RevisionLocation PreviousRevision { get; set; }

        /// <summary>
        /// Checks to see if the PreviousRevision property is set.
        /// </summary>
        internal bool IsSetPreviousRevision() => this.PreviousRevision != null;

        /// <summary>
        /// Gets and sets the property Priority. 
        /// <para>
        /// The priority from the <c>CreateDeployment</c> request. Valid values are <c>NORMAL</c>
        /// and <c>EXPEDITED</c>. If the request didn't specify a priority, the value is <c>NORMAL</c>.
        /// This value isn't set for rollbacks, for 'auto-update outdated instances' deployments,
        /// for deployments that Amazon EC2 Auto Scaling creates, or for blue/green deployments
        /// that CloudFormation creates. It also isn't set for deployments that were created before
        /// CodeDeploy started recording the priority.
        /// </para>
        /// </summary>
        public DeploymentPriority Priority { get; set; }

        /// <summary>
        /// Checks to see if the Priority property is set.
        /// </summary>
        internal bool IsSetPriority() => this.Priority != null;

        /// <summary>
        /// Gets and sets the property RelatedDeployments.
        /// </summary>
        public RelatedDeployments RelatedDeployments { get; set; }

        /// <summary>
        /// Checks to see if the RelatedDeployments property is set.
        /// </summary>
        internal bool IsSetRelatedDeployments() => this.RelatedDeployments != null;

        /// <summary>
        /// Gets and sets the property Revision. 
        /// <para>
        /// Information about the location of stored application artifacts and the service from
        /// which to retrieve them.
        /// </para>
        /// </summary>
        public RevisionLocation Revision { get; set; }

        /// <summary>
        /// Checks to see if the Revision property is set.
        /// </summary>
        internal bool IsSetRevision() => this.Revision != null;

        /// <summary>
        /// Gets and sets the property RollbackInfo. 
        /// <para>
        /// Information about a deployment rollback.
        /// </para>
        /// </summary>
        public RollbackInfo RollbackInfo { get; set; }

        /// <summary>
        /// Checks to see if the RollbackInfo property is set.
        /// </summary>
        internal bool IsSetRollbackInfo() => this.RollbackInfo != null;

        /// <summary>
        /// Gets and sets the property StartTime. 
        /// <para>
        /// A timestamp that indicates when the deployment was deployed to the deployment group.
        /// </para>
        ///  
        /// <para>
        /// In some cases, the reported value of the start time might be later than the complete
        /// time. This is due to differences in the clock settings of backend servers that participate
        /// in the deployment process.
        /// </para>
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// Checks to see if the StartTime property is set.
        /// </summary>
        internal bool IsSetStartTime() => this.StartTime.HasValue;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current state of the deployment as a whole.
        /// </para>
        /// </summary>
        public DeploymentStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TargetInstances. 
        /// <para>
        /// Information about the instances that belong to the replacement environment in a blue/green
        /// deployment.
        /// </para>
        /// </summary>
        public TargetInstances TargetInstances { get; set; }

        /// <summary>
        /// Checks to see if the TargetInstances property is set.
        /// </summary>
        internal bool IsSetTargetInstances() => this.TargetInstances != null;

        /// <summary>
        /// Gets and sets the property UpdateOutdatedInstancesOnly. 
        /// <para>
        /// Indicates whether only instances that are not running the latest application revision
        /// are to be deployed to.
        /// </para>
        /// </summary>
        public bool? UpdateOutdatedInstancesOnly { get; set; }

        /// <summary>
        /// Checks to see if the UpdateOutdatedInstancesOnly property is set.
        /// </summary>
        internal bool IsSetUpdateOutdatedInstancesOnly() => this.UpdateOutdatedInstancesOnly.HasValue;

        /// <summary>
        /// Gets and sets the property WaitInfo. 
        /// <para>
        /// Information about why the deployment has not started yet and which deployment it is
        /// waiting behind. Present only while the deployment's status is <c>Queued</c> and it
        /// is waiting to start. It can also be absent for a waiting deployment, when its wait
        /// details could not be read.
        /// </para>
        /// </summary>
        public DeploymentWaitInfo WaitInfo { get; set; }

        /// <summary>
        /// Checks to see if the WaitInfo property is set.
        /// </summary>
        internal bool IsSetWaitInfo() => this.WaitInfo != null;
    }
}
