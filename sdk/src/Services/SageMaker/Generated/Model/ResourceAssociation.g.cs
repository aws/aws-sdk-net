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
    /// The association of a training plan with a target resource.
    /// </summary>
    public partial class ResourceAssociation
    {
        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The status of the association:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>Pending</c>: SageMaker is associating the plan with the target resource. This
        /// can take several minutes.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Active</c>: The target resource can use the plan's capacity.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Failed</c>: The association didn't complete. You can try again.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>Deleting</c>: SageMaker is removing the target resource from the plan.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceAssociationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TargetResource. 
        /// <para>
        /// The target resource that the training plan is associated with.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SageMakerResourceName TargetResource { get; set; }

        /// <summary>
        /// Checks to see if the TargetResource property is set.
        /// </summary>
        internal bool IsSetTargetResource() => this.TargetResource != null;
    }
}
