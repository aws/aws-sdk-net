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
    /// Container for the parameters to the ListWhatsAppUsernameSuggestions operation. Lists
    /// the usernames that Meta has reserved for the business portfolio of a WhatsApp business
    /// phone number. A reserved username is more likely to be approved. To adopt one, call
    /// <c>UpdateWhatsAppUsername</c>. If a Facebook Page or Instagram account already uses
    /// a suggested username, you must link your phone number to that account first. <para>
    /// If your Amazon Web Services account hasn't accepted the WhatsApp username agreement,
    /// this operation returns <c>AccessDeniedException</c>. Accept the agreement, and then
    /// retry the request. </para>
    /// </summary>
    public partial class ListWhatsAppUsernameSuggestionsRequest : AmazonSocialMessagingRequest
    {
        /// <summary>
        /// Gets and sets the property OriginationPhoneNumberId. 
        /// <para>
        /// The unique identifier of the phone number to list username suggestions for. The phone
        /// number identifiers are formatted as <c>phone-number-id-01234567890123456789012345678901</c>.
        /// Use <c>GetLinkedWhatsAppBusinessAccount</c> to find a phone number's ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 115)]
        public string OriginationPhoneNumberId { get; set; }

        /// <summary>
        /// Checks to see if the OriginationPhoneNumberId property is set.
        /// </summary>
        internal bool IsSetOriginationPhoneNumberId() => this.OriginationPhoneNumberId != null;
    }
}
