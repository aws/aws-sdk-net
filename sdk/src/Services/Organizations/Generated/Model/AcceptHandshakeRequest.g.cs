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

namespace Amazon.Organizations.Model
{
    /// <summary>
    /// Container for the parameters to the AcceptHandshake operation. Accepts a handshake
    /// by sending an <c>ACCEPTED</c> response to the sender. You can view accepted handshakes
    /// in API responses for 30 days before they are deleted. <para> <b>Only the management
    /// account can accept the following handshakes</b>: </para> <ul> <li> <para> Enable all
    /// features final confirmation (<c>APPROVE_ALL_FEATURES</c>) </para> </li> <li> <para>
    /// Billing transfer (<c>TRANSFER_RESPONSIBILITY</c>) </para> </li> </ul> <para> For more
    /// information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/manage-begin-all-features-standard-migration.html#manage-approve-all-features-invite">Enabling
    /// all features</a> and <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_transfer_billing-respond-invitation.html">Responding
    /// to a billing transfer invitation</a> in the <i>Organizations User Guide</i>. </para>
    /// <para> <b>Only a member account can accept the following handshakes</b>: </para> <ul>
    /// <li> <para> Invitation to join (<c>INVITE</c>) </para> </li> <li> <para> Approve all
    /// features request (<c>ENABLE_ALL_FEATURES</c>) </para> </li> </ul> <para> For more
    /// information, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_manage_accounts_accept-decline-invite.html">Responding
    /// to invitations</a> and <a href="https://docs.aws.amazon.com/organizations/latest/userguide/manage-begin-all-features-standard-migration.html#manage-approve-all-features-invite">Enabling
    /// all features</a> in the <i>Organizations User Guide</i>. </para> <para> Some invitation
    /// handshakes require a one-time passcode to join an organization. For these invitations,
    /// the handshake's <c>Resources</c> includes a <c>VERIFICATION_METHOD</c> entry with
    /// the value <c>ONE_TIME_PASSCODE</c>, and we send a one-time passcode to the primary
    /// email address of the invited account. To accept the invitation, specify the passcode
    /// in the <c>OneTimePasscode</c> parameter. A passcode is valid for 15 minutes. To get
    /// a new passcode, call <a>ResendOneTimePasscode</a>. </para> <para> When a handshake
    /// is accepted, Organizations logs membership events in CloudTrail, available only in
    /// the management account's event history. If the account was standalone and joined a
    /// new organization, an <c>AccountJoinedOrganization</c> event is logged with <c>joinedMethod:INVITED</c>
    /// and <c>joinedTime</c> fields. If the account departed one organization and joined
    /// another, both an <c>AccountDepartedOrganization</c> event with <c>departureMethod:LEFT</c>
    /// and <c>departureTime</c> and an <c>AccountJoinedOrganization</c> event with <c>joinedMethod:INVITED</c>
    /// and <c>joinedTime</c> are logged in their respective management accounts. </para>
    /// <para> When a billing transfer (<c>TRANSFER_RESPONSIBILITY</c>) handshake is accepted,
    /// Organizations publishes a <c>ResponsibilityTransferAccepted</c> service event to CloudTrail.
    /// Each affected account receives this event, including upstream participants such as
    /// distributors in a chained transfer. For an example log entry, see <a href="https://docs.aws.amazon.com/organizations/latest/userguide/orgs_cloudtrail-integration.html#Log-entries-accept-responsibility-transfer">Example
    /// log entries: AcceptResponsibilityTransfer</a> in the <i>Organizations User Guide</i>.
    /// </para>
    /// </summary>
    public partial class AcceptHandshakeRequest : AmazonOrganizationsRequest
    {
        /// <summary>
        /// Gets and sets the property HandshakeId. 
        /// <para>
        /// ID for the handshake that you want to accept.
        /// </para>
        ///  
        /// <para>
        /// The <a href="http://wikipedia.org/wiki/regex">regex pattern</a> for handshake ID string
        /// requires "h-" followed by from 8 to 32 lowercase letters or digits.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 34)]
        public string HandshakeId { get; set; }

        /// <summary>
        /// Checks to see if the HandshakeId property is set.
        /// </summary>
        internal bool IsSetHandshakeId() => this.HandshakeId != null;

        /// <summary>
        /// Gets and sets the property OneTimePasscode. 
        /// <para>
        /// The one-time passcode that we sent to the primary email address of the invited account.
        /// Required only when the handshake's <c>Resources</c> includes a <c>VERIFICATION_METHOD</c>
        /// entry with the value <c>ONE_TIME_PASSCODE</c>. If you requested a new passcode, specify
        /// the most recent one. If you specify this parameter for a handshake that doesn't require
        /// a passcode, the operation fails with <c>ConstraintViolationException</c> and the reason
        /// <c>ONE_TIME_PASSCODE_NOT_APPLICABLE</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 20)]
        public string OneTimePasscode { get; set; }

        /// <summary>
        /// Checks to see if the OneTimePasscode property is set.
        /// </summary>
        internal bool IsSetOneTimePasscode() => this.OneTimePasscode != null;
    }
}
