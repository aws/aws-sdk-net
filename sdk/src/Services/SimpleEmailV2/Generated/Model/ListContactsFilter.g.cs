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
    /// A filter that can be applied to a list of contacts.
    /// </summary>
    public partial class ListContactsFilter
    {
        /// <summary>
        /// Gets and sets the property AttributeFilter. 
        /// <para>
        /// The filter that selects contacts by the values of their contact attributes. You can't
        /// use this filter together with <c>FilteredStatus</c> or <c>TopicFilter</c>. If you
        /// do, Amazon SES API v2 rejects the request with a <c>BadRequestException</c>.
        /// </para>
        ///  
        /// <para>
        /// This filter selects contacts by their attribute values, so the contacts that it returns
        /// reveal those values. A <c>ListContacts</c> request that contains this filter therefore
        /// also requires permission for <c>ses:GetContact</c> on the contact list, in addition
        /// to <c>ses:ListContacts</c>. Without that permission, the request fails with an <c>AccessDeniedException</c>.
        /// </para>
        ///  
        /// <para>
        /// This filter doesn't return attribute data. To return attributes, use <c>AttributesToGet</c>.
        /// </para>
        /// </summary>
        public ContactAttributeFilter AttributeFilter { get; set; }

        /// <summary>
        /// Checks to see if the AttributeFilter property is set.
        /// </summary>
        internal bool IsSetAttributeFilter() => this.AttributeFilter != null;

        /// <summary>
        /// Gets and sets the property FilteredStatus. 
        /// <para>
        /// The status by which you are filtering: <c>OPT_IN</c> or <c>OPT_OUT</c>.
        /// </para>
        /// </summary>
        public SubscriptionStatus FilteredStatus { get; set; }

        /// <summary>
        /// Checks to see if the FilteredStatus property is set.
        /// </summary>
        internal bool IsSetFilteredStatus() => this.FilteredStatus != null;

        /// <summary>
        /// Gets and sets the property TopicFilter. 
        /// <para>
        /// Used for filtering by a specific topic preference.
        /// </para>
        /// </summary>
        public TopicFilter TopicFilter { get; set; }

        /// <summary>
        /// Checks to see if the TopicFilter property is set.
        /// </summary>
        internal bool IsSetTopicFilter() => this.TopicFilter != null;
    }
}
