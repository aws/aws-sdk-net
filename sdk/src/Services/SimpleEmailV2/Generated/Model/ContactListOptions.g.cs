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

namespace Amazon.SimpleEmailV2.Model
{
    /// <summary>
    /// Specifies the contact list, and optionally the topic, that Amazon SES applies to emails
    /// that you send using a configuration set. This is a union type, so you specify exactly
    /// one of its members.
    /// 
    ///  
    /// <para>
    /// For each email that you send, the <c>SubscriptionManagement</c> setting of the topic
    /// determines whether Amazon SES manages subscriptions for the email.
    /// </para>
    ///  
    /// <para>
    /// While a configuration set uses a contact list, a <c>DeleteContactList</c> request
    /// for that list fails with a <c>BadRequestException</c>. While a configuration set uses
    /// a topic, an <c>UpdateContactList</c> request that removes that topic fails with a
    /// <c>BadRequestException</c>. To release the list, set each configuration set that uses
    /// it to <c>NoContactListOptions</c>, or delete the configuration set. To release the
    /// topic, set each configuration set that uses it to <c>NoContactListOptions</c> or to
    /// a different topic, or delete the configuration set.
    /// </para>
    /// </summary>
    public partial class ContactListOptions
    {
        /// <summary>
        /// Gets and sets the property ListManagementOptions. 
        /// <para>
        /// The contact list, and optionally the topic, to apply to emails that you send using
        /// the configuration set.
        /// </para>
        /// </summary>
        public ConfigurationSetListManagementOptions ListManagementOptions { get; set; }

        /// <summary>
        /// Checks to see if the ListManagementOptions property is set.
        /// </summary>
        internal bool IsSetListManagementOptions() => this.ListManagementOptions != null;

        /// <summary>
        /// Gets and sets the property NoContactListOptions. 
        /// <para>
        /// Specifies that Amazon SES applies no contact list or topic to emails that you send
        /// using the configuration set.
        /// </para>
        /// </summary>
        public NoContactListOptions NoContactListOptions { get; set; }

        /// <summary>
        /// Checks to see if the NoContactListOptions property is set.
        /// </summary>
        internal bool IsSetNoContactListOptions() => this.NoContactListOptions != null;
    }
}
