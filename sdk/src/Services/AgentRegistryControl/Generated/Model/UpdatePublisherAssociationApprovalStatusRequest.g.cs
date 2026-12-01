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

namespace Amazon.AgentRegistryControl.Model
{
    /// <summary>
    /// Container for the parameters to the UpdatePublisherAssociationApprovalStatus operation.
    /// Records a curator's decision, <c>APPROVED</c> or <c>REJECTED</c>, on the publisher
    /// association of a registry record. Repeating the decision that the association already
    /// has changes nothing. The same <c>approvalStatus</c> with a different <c>approvalStatusReason</c>
    /// updates the reason. If you have no access to a publisher association for the registry
    /// record, the request fails with <c>AccessDeniedException</c>. The request fails with
    /// <c>ConflictException</c> if the association isn't in a status that accepts the decision,
    /// such as <c>SUSPENDED</c>, or if it changed while the request was being applied. Get
    /// the association again before you decide whether to resubmit.
    /// </summary>
    public partial class UpdatePublisherAssociationApprovalStatusRequest : AmazonAgentRegistryControlRequest
    {
        /// <summary>
        /// Gets and sets the property ApprovalStatus. 
        /// <para>
        /// The decision on the association: <c>APPROVED</c> or <c>REJECTED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public AssociationApprovalStatus ApprovalStatus { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalStatus property is set.
        /// </summary>
        internal bool IsSetApprovalStatus() => this.ApprovalStatus != null;

        /// <summary>
        /// Gets and sets the property ApprovalStatusReason. 
        /// <para>
        /// The reason for the decision. Can be an empty string, and can be up to 255 characters
        /// long.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 0, Max = 255)]
        public string ApprovalStatusReason { get; set; }

        /// <summary>
        /// Checks to see if the ApprovalStatusReason property is set.
        /// </summary>
        internal bool IsSetApprovalStatusReason() => this.ApprovalStatusReason != null;

        /// <summary>
        /// Gets and sets the property RecordArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the registry record whose publisher association
        /// you're deciding on.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string RecordArn { get; set; }

        /// <summary>
        /// Checks to see if the RecordArn property is set.
        /// </summary>
        internal bool IsSetRecordArn() => this.RecordArn != null;
    }
}
