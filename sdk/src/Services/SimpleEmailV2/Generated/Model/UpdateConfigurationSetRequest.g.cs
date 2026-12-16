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
    /// Container for the parameters to the UpdateConfigurationSet operation. Updates an existing
    /// configuration set. <para> This operation performs a partial update. Only the attributes
    /// that you include in the request are updated; any omitted attribute is left unchanged.
    /// </para>
    /// </summary>
    public partial class UpdateConfigurationSetRequest : AmazonSimpleEmailServiceV2Request
    {
        /// <summary>
        /// Gets and sets the property ConfigurationSetName. 
        /// <para>
        /// The name of the configuration set to update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ConfigurationSetName { get; set; }

        /// <summary>
        /// Checks to see if the ConfigurationSetName property is set.
        /// </summary>
        internal bool IsSetConfigurationSetName() => this.ConfigurationSetName != null;

        /// <summary>
        /// Gets and sets the property ContactListOptions. 
        /// <para>
        /// An object that contains the contact list, and optionally the topic, that Amazon SES
        /// applies to emails that you send using the configuration set. If you specify this value,
        /// it replaces the stored value. To stop applying a contact list or topic, specify <c>NoContactListOptions</c>.
        /// </para>
        ///  
        /// <para>
        /// If the contact list or the topic that you specify doesn't exist, the request fails
        /// with a <c>NotFoundException</c>.
        /// </para>
        ///  
        /// <para>
        /// When you specify a contact list, Amazon SES API v2 authorizes the request against
        /// both the configuration set and the contact list. Your IAM policy must allow <c>ses:UpdateConfigurationSet</c>
        /// on the contact list's ARN as well as on the configuration set's ARN. Otherwise, the
        /// request fails with an <c>AccessDeniedException</c>.
        /// </para>
        /// </summary>
        public ContactListOptions ContactListOptions { get; set; }

        /// <summary>
        /// Checks to see if the ContactListOptions property is set.
        /// </summary>
        internal bool IsSetContactListOptions() => this.ContactListOptions != null;

        /// <summary>
        /// Gets and sets the property MessageSecurityOptions. 
        /// <para>
        /// The security options that apply to the MIME message itself for messages sent with
        /// the configuration set.
        /// </para>
        /// </summary>
        public MessageSecurityOptions MessageSecurityOptions { get; set; }

        /// <summary>
        /// Checks to see if the MessageSecurityOptions property is set.
        /// </summary>
        internal bool IsSetMessageSecurityOptions() => this.MessageSecurityOptions != null;

        /// <summary>
        /// Gets and sets the property TrackingOptions. 
        /// <para>
        /// The tracking options to update for the configuration set. Use the <c>MessageThreading</c>
        /// member to change the message threading options. You can specify only the message threading
        /// members that you want to change. Amazon SES API v2 does not change the members that
        /// you omit.
        /// </para>
        ///  
        /// <para>
        /// To change the custom tracking domain, use <c>PutConfigurationSetTrackingOptions</c>.
        /// </para>
        /// </summary>
        public TrackingOptions TrackingOptions { get; set; }

        /// <summary>
        /// Checks to see if the TrackingOptions property is set.
        /// </summary>
        internal bool IsSetTrackingOptions() => this.TrackingOptions != null;
    }
}
