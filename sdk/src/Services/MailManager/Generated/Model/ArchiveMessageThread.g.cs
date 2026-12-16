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
    /// Contains the archived messages that belong to one conversation in one archive, along
    /// with status information about completeness.
    /// </summary>
    public partial class ArchiveMessageThread
    {
        /// <summary>
        /// Gets and sets the property Messages. 
        /// <para>
        /// The entries of the thread, ordered by <c>ReceivedTimestamp</c> and then by <c>ArchivedMessageId</c>.
        /// When <c>Status</c> is <c>TRUNCATED</c>, this list holds at most 100 consecutive entries
        /// around the requested message.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Max = 100)]
        public List<ArchiveThreadMessage> Messages { get; set; } = AWSConfigs.InitializeCollections ? new List<ArchiveThreadMessage>() : null;

        /// <summary>
        /// Checks to see if the Messages property is set.
        /// </summary>
        internal bool IsSetMessages() => this.Messages != null && (this.Messages.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// Specifies whether <c>Messages</c> holds every archived message of the conversation.
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>COMPLETE</c> – <c>Messages</c> holds every archived message of the conversation.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>TRUNCATED</c> – The conversation has more archived messages than <c>Messages</c>
        /// holds.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ArchiveThreadStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;
    }
}
