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

namespace Amazon.MailManager.Model
{
    /// <summary>
    /// Contains information about one archived message in a thread, including its identifier,
    /// timestamp, and link state.
    /// </summary>
    public partial class ArchiveThreadMessage
    {
        /// <summary>
        /// Gets and sets the property ArchivedMessageId. 
        /// <para>
        /// The archived message ID of the entry. You can use this ID with <c>GetArchiveMessage</c>
        /// and <c>GetArchiveMessageContent</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ArchivedMessageId { get; set; }

        /// <summary>
        /// Checks to see if the ArchivedMessageId property is set.
        /// </summary>
        internal bool IsSetArchivedMessageId() => this.ArchivedMessageId != null;

        /// <summary>
        /// Gets and sets the property LinkState. 
        /// <para>
        /// How the entry relates to its parent entry in the thread. This is a logical parent-child
        /// relationship, not a hyperlink. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ROOT</c> – The entry has no parent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LINKED</c> – Exactly one entry of the thread is the parent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UNLINKED</c> – The entry has a parent, but no entry of the thread is that parent.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>CONFLICT</c> – The entry has a parent, and more than one entry of the thread matches
        /// it.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ArchiveThreadLinkState LinkState { get; set; }

        /// <summary>
        /// Checks to see if the LinkState property is set.
        /// </summary>
        internal bool IsSetLinkState() => this.LinkState != null;

        /// <summary>
        /// Gets and sets the property ParentArchivedMessageId. 
        /// <para>
        /// The archived message ID of the parent entry. This member is present only when <c>LinkState</c>
        /// is <c>LINKED</c>. When the thread <c>Status</c> is <c>TRUNCATED</c>, the parent can
        /// be outside <c>Messages</c>.
        /// </para>
        /// </summary>
        public string ParentArchivedMessageId { get; set; }

        /// <summary>
        /// Checks to see if the ParentArchivedMessageId property is set.
        /// </summary>
        internal bool IsSetParentArchivedMessageId() => this.ParentArchivedMessageId != null;

        /// <summary>
        /// Gets and sets the property ReceivedTimestamp. 
        /// <para>
        /// The time that orders the entry in the thread.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ReceivedTimestamp { get; set; }

        /// <summary>
        /// Checks to see if the ReceivedTimestamp property is set.
        /// </summary>
        internal bool IsSetReceivedTimestamp() => this.ReceivedTimestamp.HasValue;
    }
}
