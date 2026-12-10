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

namespace Amazon.SocialMessaging.Model
{
    /// <summary>
    /// Container for the parameters to the UpdateWhatsAppUsername operation. Adopts or changes
    /// the business username of a WhatsApp business phone number. A phone number can have
    /// only one username, and usernames are unique across WhatsApp. <para> If your Amazon
    /// Web Services account hasn't accepted the WhatsApp username agreement, this operation
    /// returns <c>AccessDeniedException</c>. Accept the agreement, and then retry the request.
    /// </para>
    /// </summary>
    public partial class UpdateWhatsAppUsernameRequest : AmazonSocialMessagingRequest
    {
        /// <summary>
        /// Gets and sets the property OriginationPhoneNumberId. 
        /// <para>
        /// The unique identifier of the phone number to set the username for. The phone number
        /// identifiers are formatted as <c>phone-number-id-01234567890123456789012345678901</c>.
        /// Use <c>GetLinkedWhatsAppBusinessAccount</c> to find a phone number's ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 115)]
        public string OriginationPhoneNumberId { get; set; }

        /// <summary>
        /// Checks to see if the OriginationPhoneNumberId property is set.
        /// </summary>
        internal bool IsSetOriginationPhoneNumberId() => this.OriginationPhoneNumberId != null;

        /// <summary>
        /// Gets and sets the property TransferAction. 
        /// <para>
        /// What to do when another phone number in the same business portfolio already uses the
        /// username. Valid values are <c>none</c> and <c>force_transfer</c>. With <c>none</c>,
        /// the default, the request fails. With <c>force_transfer</c>, the username moves from
        /// the other phone number to this one.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public string TransferAction { get; set; }

        /// <summary>
        /// Checks to see if the TransferAction property is set.
        /// </summary>
        internal bool IsSetTransferAction() => this.TransferAction != null;

        /// <summary>
        /// Gets and sets the property Username. 
        /// <para>
        /// The username to adopt. A username is 3 to 35 characters long and can contain only
        /// lowercase letters (a-z), digits (0-9), periods (.), and underscores (_). It must contain
        /// at least one letter, can't start or end with a period or contain two consecutive periods,
        /// can't start with <c>www</c>, and can't end with a domain suffix such as <c>.com</c>.
        /// </para>
        ///  
        /// <para>
        /// Usernames are compared without regard to case. Meta can reject a username that meets
        /// these rules. If a Facebook Page or Instagram account already uses the username, you
        /// must link your phone number to that account first.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Sensitive = true, Min = 3, Max = 35)]
        public string Username { get; set; }

        /// <summary>
        /// Checks to see if the Username property is set.
        /// </summary>
        internal bool IsSetUsername() => this.Username != null;
    }
}
