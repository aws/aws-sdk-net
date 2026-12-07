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

namespace Amazon.IdentityManagement.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateWorkloadIdentityProviderOutboundSigner operation.
    /// Rotates the X.509 outbound signer in a slot to a different Amazon Web Services Private
    /// CA certificate authority with the same key algorithm. You can also use it to cancel
    /// or re-time a rotation that is already in progress. <para> For an organization-scoped
    /// provider, only the organization's management account or a delegated administrator
    /// can call this operation. </para> <para> The certificate authority you specify determines
    /// what happens: </para> <ul> <li> <para> <b>A new authority</b> – IAM adds a new entry
    /// that starts signing after <c>SigningDelayInHours</c>. The current signer keeps signing
    /// until that moment and then stops, so there is no gap and no overlap in signing. The
    /// current signer stays <c>VALIDATING</c> for 12 hours after it stops, then becomes <c>INACTIVE</c>.
    /// </para> </li> <li> <para> <b>The authority that is currently signing</b> – If a rotation
    /// is pending, IAM cancels it and signing continues without interruption. If no rotation
    /// is pending, the request makes no change. </para> </li> <li> <para> <b>The authority
    /// that is being rotated in</b> – This changes the rotation's timing. Its start time
    /// moves to now plus <c>SigningDelayInHours</c>, and the current signer stops at that
    /// same moment. IAM adds no entry. You can shorten the delay, and IAM does not check
    /// that the delay leaves verifiers enough time to obtain the new trust material. </para>
    /// </li> <li> <para> <b>An authority whose entry in the slot has stopped signing</b>
    /// – An entry that is disabled, <c>VALIDATING</c> or <c>INACTIVE</c> attaches again as
    /// the incoming signer, following the rotation process above. </para> </li> </ul> <para>
    /// A slot holds at most five entries. When a rotation would exceed that, IAM first deletes
    /// the oldest <c>INACTIVE</c> entries in the slot, calling <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_DeleteWorkloadIdentityProviderOutboundSigner.html">DeleteWorkloadIdentityProviderOutboundSigner</a>
    /// on your behalf. Those deletions are permanent even if the rotation then fails. If
    /// there are not enough <c>INACTIVE</c> entries, the request fails with <c>LimitExceededException</c>.
    /// </para> <para> This operation only rotates within a slot. The certificate authority
    /// must therefore use the same key algorithm as the slot's signer, and it must meet the
    /// certificate authority requirements listed under <a href="https://docs.aws.amazon.com/IAM/latest/APIReference/API_CreateWorkloadIdentityProviderOutboundSigner.html">CreateWorkloadIdentityProviderOutboundSigner</a>.
    /// To start using a different key algorithm, use <c>CreateWorkloadIdentityProviderOutboundSigner</c>
    /// to fill that slot. </para>
    /// </summary>
    public partial class UpdateWorkloadIdentityProviderOutboundSignerRequest : AmazonIdentityManagementServiceRequest
    {
        /// <summary>
        /// Gets and sets the property OutboundSigner. 
        /// <para>
        /// The certificate authority to rotate to. Specify the <c>X509</c> member.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public WorkloadIdentityOutboundSignerConfiguration OutboundSigner { get; set; }

        /// <summary>
        /// Checks to see if the OutboundSigner property is set.
        /// </summary>
        internal bool IsSetOutboundSigner() => this.OutboundSigner != null;

        /// <summary>
        /// Gets and sets the property SigningDelayInHours. 
        /// <para>
        /// The number of hours before the incoming authority starts signing.
        /// </para>
        ///  
        /// <para>
        /// Default: 24.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 48)]
        public int? SigningDelayInHours { get; set; }

        /// <summary>
        /// Checks to see if the SigningDelayInHours property is set.
        /// </summary>
        internal bool IsSetSigningDelayInHours() => this.SigningDelayInHours.HasValue;

        /// <summary>
        /// Gets and sets the property WorkloadIdentityProviderArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the workload identity provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 2048)]
        public string WorkloadIdentityProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the WorkloadIdentityProviderArn property is set.
        /// </summary>
        internal bool IsSetWorkloadIdentityProviderArn() => this.WorkloadIdentityProviderArn != null;
    }
}
