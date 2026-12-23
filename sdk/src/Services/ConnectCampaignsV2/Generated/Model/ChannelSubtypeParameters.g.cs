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

namespace Amazon.ConnectCampaignsV2.Model
{
    /// <summary>
    /// ChannelSubtypeParameters for an outbound request
    /// </summary>
    public partial class ChannelSubtypeParameters
    {
        /// <summary>
        /// Gets and sets the property Email.
        /// </summary>
        public EmailChannelSubtypeParameters Email { get; set; }

        /// <summary>
        /// Checks to see if the Email property is set.
        /// </summary>
        internal bool IsSetEmail() => this.Email != null;

        /// <summary>
        /// Gets and sets the property Sms.
        /// </summary>
        public SmsChannelSubtypeParameters Sms { get; set; }

        /// <summary>
        /// Checks to see if the Sms property is set.
        /// </summary>
        internal bool IsSetSms() => this.Sms != null;

        /// <summary>
        /// Gets and sets the property Task.
        /// </summary>
        public TaskChannelSubtypeParameters Task { get; set; }

        /// <summary>
        /// Checks to see if the Task property is set.
        /// </summary>
        internal bool IsSetTask() => this.Task != null;

        /// <summary>
        /// Gets and sets the property Telephony.
        /// </summary>
        public TelephonyChannelSubtypeParameters Telephony { get; set; }

        /// <summary>
        /// Checks to see if the Telephony property is set.
        /// </summary>
        internal bool IsSetTelephony() => this.Telephony != null;

        /// <summary>
        /// Gets and sets the property WhatsApp.
        /// </summary>
        public WhatsAppChannelSubtypeParameters WhatsApp { get; set; }

        /// <summary>
        /// Checks to see if the WhatsApp property is set.
        /// </summary>
        internal bool IsSetWhatsApp() => this.WhatsApp != null;
    }
}
