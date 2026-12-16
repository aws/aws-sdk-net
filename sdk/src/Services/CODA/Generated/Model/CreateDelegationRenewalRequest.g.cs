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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Container for the parameters to the CreateDelegationRenewal operation. Proposes a
    /// new expiration date for a delegation. Only the service provider that created the delegation
    /// can call this operation, and only while the delegation is <c>ACCEPTED</c>, has not
    /// expired, and has no pending renewal. Otherwise, the operation fails with <c>ConflictException</c>.
    /// Your account must have an eligible Amazon Web Services Support plan; otherwise, the
    /// operation fails with <c>AccessDeniedException</c>. <para> The customer responds with
    /// AcceptDelegationRenewal or RejectDelegationRenewal. While the renewal is pending,
    /// the delegation's <c>RenewalStatus</c> is <c>PENDING_RENEWAL</c> and its <c>Status</c>
    /// does not change. You cannot replace a pending renewal; propose a new one after the
    /// customer accepts or rejects it. </para>
    /// </summary>
    public partial class CreateDelegationRenewalRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property DelegationArn. 
        /// <para>
        /// The ARN of the delegation to renew.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string DelegationArn { get; set; }

        /// <summary>
        /// Checks to see if the DelegationArn property is set.
        /// </summary>
        internal bool IsSetDelegationArn() => this.DelegationArn != null;

        /// <summary>
        /// Gets and sets the property Message. 
        /// <para>
        /// A message delivered to the customer with the renewal proposal.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 4096)]
        public string Message { get; set; }

        /// <summary>
        /// Checks to see if the Message property is set.
        /// </summary>
        internal bool IsSetMessage() => this.Message != null;

        /// <summary>
        /// Gets and sets the property ProposedExpiresAt. 
        /// <para>
        /// The proposed expiration date and time. The value must be in the future, after the
        /// delegation's current <c>ExpiresAt</c>, and no later than 23:59:59 UTC (inclusive)
        /// on the date 3 calendar years after the UTC date of the request (February 28 for a
        /// request on February 29).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ProposedExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ProposedExpiresAt property is set.
        /// </summary>
        internal bool IsSetProposedExpiresAt() => this.ProposedExpiresAt.HasValue;
    }
}
