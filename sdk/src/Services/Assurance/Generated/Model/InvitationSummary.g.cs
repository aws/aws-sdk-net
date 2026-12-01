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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// A summary view of an invitation returned in list responses. Additional fields (such
    /// as <c>roleArn</c> and <c>updatedAt</c>) are available through <c>GetInvitation</c>.
    /// </summary>
    public partial class InvitationSummary
    {
        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The time when the invitation expires if not accepted. Present only while the invitation
        /// is PENDING.
        /// </para>
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property InviteeAccountId. 
        /// <para>
        /// The ID of the invited AWS account.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string InviteeAccountId { get; set; }

        /// <summary>
        /// Checks to see if the InviteeAccountId property is set.
        /// </summary>
        internal bool IsSetInviteeAccountId() => this.InviteeAccountId != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The current lifecycle state of the invitation.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public InvitationStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
