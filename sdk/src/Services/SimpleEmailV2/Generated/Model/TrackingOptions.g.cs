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
    /// An object that defines the tracking options for a configuration set. When you use
    /// the Amazon SES API v2 to send an email, it contains an invisible image that's used
    /// to track when recipients open your email. If your email contains links, those links
    /// are changed slightly in order to track when recipients click them.
    /// 
    ///  
    /// <para>
    /// These images and links include references to a domain operated by Amazon Web Services.
    /// You can optionally configure the Amazon SES to use a domain that you operate for these
    /// images and links.
    /// </para>
    ///  
    /// <para>
    /// This object also holds the message threading options of the configuration set. You
    /// must specify <c>CustomRedirectDomain</c>, <c>MessageThreading</c>, or both.
    /// </para>
    /// </summary>
    public partial class TrackingOptions
    {
        /// <summary>
        /// Gets and sets the property CustomRedirectDomain. 
        /// <para>
        /// The domain to use for tracking open and click events. This value is optional when
        /// you specify <c>MessageThreading</c>.
        /// </para>
        /// </summary>
        public string CustomRedirectDomain { get; set; }

        /// <summary>
        /// Checks to see if the CustomRedirectDomain property is set.
        /// </summary>
        internal bool IsSetCustomRedirectDomain() => this.CustomRedirectDomain != null;

        /// <summary>
        /// Gets and sets the property HttpsPolicy. 
        /// <para>
        /// The https policy to use for tracking open and click events.
        /// </para>
        /// </summary>
        public HttpsPolicy HttpsPolicy { get; set; }

        /// <summary>
        /// Checks to see if the HttpsPolicy property is set.
        /// </summary>
        internal bool IsSetHttpsPolicy() => this.HttpsPolicy != null;

        /// <summary>
        /// Gets and sets the property MessageThreading. 
        /// <para>
        /// An object that defines the message threading options for emails that you send using
        /// the configuration set. When you enable message threading, Amazon SES API v2 adds a
        /// <c>Reply-To</c> header and an <c>X-SES-CONVERSATION-ID</c> header to each email. Replies
        /// from your recipients go to the Mail Manager rule set that you specify.
        /// </para>
        /// </summary>
        public MessageThreading MessageThreading { get; set; }

        /// <summary>
        /// Checks to see if the MessageThreading property is set.
        /// </summary>
        internal bool IsSetMessageThreading() => this.MessageThreading != null;
    }
}
