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
    /// Describes the WorkSpace-enforced policy associated with a WorkSpace, and whether the
    /// WorkSpace has applied it.
    /// </summary>
    public partial class WorkspaceEnforcedPolicyAssociation
    {
        /// <summary>
        /// Gets and sets the property ErrorCode. 
        /// <para>
        /// The reason that the policy wasn't applied. This field is returned only when <c>SyncStatus</c>
        /// is <c>FAILED</c> because of this policy. If <c>SyncStatus</c> is <c>FAILED</c> and
        /// this field isn't returned, the failure has another cause.
        /// </para>
        /// </summary>
        public EnforcedPolicyErrorCode ErrorCode { get; set; }

        /// <summary>
        /// Checks to see if the ErrorCode property is set.
        /// </summary>
        internal bool IsSetErrorCode() => this.ErrorCode != null;

        /// <summary>
        /// Gets and sets the property ErrorMessage. 
        /// <para>
        /// A description of why the policy wasn't applied to the WorkSpace. This field is usually
        /// returned when <c>ErrorCode</c> is returned.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 1024)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Checks to see if the ErrorMessage property is set.
        /// </summary>
        internal bool IsSetErrorMessage() => this.ErrorMessage != null;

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
        /// Gets and sets the property SyncStatus. 
        /// <para>
        /// Whether the policy is applied:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>PENDING_UPDATE</c> – The WorkSpace hasn't confirmed the policy yet.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>IN_SYNC</c> – The policy is applied.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> – The policy isn't applied.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This field isn't returned if the service can't determine the status. Don't treat a
        /// missing value as <c>IN_SYNC</c>.
        /// </para>
        /// </summary>
        public EnforcedPolicySyncStatus SyncStatus { get; set; }

        /// <summary>
        /// Checks to see if the SyncStatus property is set.
        /// </summary>
        internal bool IsSetSyncStatus() => this.SyncStatus != null;
    }
}
