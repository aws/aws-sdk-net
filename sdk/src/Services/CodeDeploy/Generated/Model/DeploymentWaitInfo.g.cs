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
    /// Information about a deployment that is waiting to start.
    /// </summary>
    public partial class DeploymentWaitInfo
    {
        /// <summary>
        /// Gets and sets the property Reason. 
        /// <para>
        /// Why the deployment is waiting. The valid value is:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>TARGET_BUSY</c>: Another deployment is running in the deployment group, or the
        /// group is reserved for a rollback. The deployment starts when the group is free. Rollbacks
        /// start before deployments that you create.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// A waiting deployment fails with error code <c>TIMEOUT</c> if it waits longer than
        /// the maximum wait time, measured from when it was created. The default is 48 hours.
        /// Your account can have a different limit, from 1 hour to 7 days. Rollbacks can wait
        /// up to 7 days.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DeploymentWaitReason Reason { get; set; }

        /// <summary>
        /// Checks to see if the Reason property is set.
        /// </summary>
        internal bool IsSetReason() => this.Reason != null;

        /// <summary>
        /// Gets and sets the property WaitingBehindDeploymentId. 
        /// <para>
        /// The ID of the deployment that this deployment is waiting behind. It can be a deployment
        /// that CodeDeploy created in your account, such as a rollback or an update of outdated
        /// instances. Deployments that Amazon EC2 Auto Scaling starts never block a waiting deployment,
        /// so they never appear here. Absent when no deployment is running in the deployment
        /// group.
        /// </para>
        /// </summary>
        public string WaitingBehindDeploymentId { get; set; }

        /// <summary>
        /// Checks to see if the WaitingBehindDeploymentId property is set.
        /// </summary>
        internal bool IsSetWaitingBehindDeploymentId() => this.WaitingBehindDeploymentId != null;
    }
}
