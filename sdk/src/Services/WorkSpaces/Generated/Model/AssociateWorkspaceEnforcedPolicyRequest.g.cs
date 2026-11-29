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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Container for the parameters to the AssociateWorkspaceEnforcedPolicy operation. Associates
    /// a WorkSpace-enforced policy with the specified WorkSpace, replacing its current WorkSpace-enforced
    /// policy. If the WorkSpace can't apply the policy, the policy stays associated and the
    /// operation returns <c>PolicyApplyFailedException</c>. If the WorkSpace is in a state
    /// that doesn't allow the change, the policy is being deleted, or another request changed
    /// the WorkSpace's WorkSpace-enforced policy at the same time, the operation returns
    /// <c>ConflictException</c>.
    /// </summary>
    public partial class AssociateWorkspaceEnforcedPolicyRequest : AmazonWorkSpacesRequest
    {
        /// <summary>
        /// Gets and sets the property PolicyId. 
        /// <para>
        /// The identifier of the policy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 13, Max = 64)]
        public string PolicyId { get; set; }

        /// <summary>
        /// Checks to see if the PolicyId property is set.
        /// </summary>
        internal bool IsSetPolicyId() => this.PolicyId != null;

        /// <summary>
        /// Gets and sets the property WorkspaceId. 
        /// <para>
        /// The identifier of the WorkSpace.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string WorkspaceId { get; set; }

        /// <summary>
        /// Checks to see if the WorkspaceId property is set.
        /// </summary>
        internal bool IsSetWorkspaceId() => this.WorkspaceId != null;
    }
}
