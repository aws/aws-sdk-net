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
    /// Container for the parameters to the UpdateContact operation. Updates a contact's preferences
    /// for a list. <note> <para> You must specify all existing topic preferences in the <c>TopicPreferences</c>
    /// object, not just the ones that need updating; otherwise, all your existing preferences
    /// will be removed. </para> </note>
    /// </summary>
    public partial class UpdateContactRequest : AmazonSimpleEmailServiceV2Request
    {
        /// <summary>
        /// Gets and sets the property AttributesData. 
        /// <para>
        /// The attribute data attached to a contact. The value can have a maximum of 1,000 characters.
        /// </para>
        ///  
        /// <para>
        /// If the contact list has a non-empty contact attributes schema, Amazon SES API v2 rejects
        /// the request with a <c>BadRequestException</c> and doesn't change the contact in any
        /// of the following cases:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// The attribute data isn't a single JSON object. Amazon SES API v2 rejects duplicate
        /// keys.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// The attribute data has a key, at any nesting level, that isn't in the schema.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A schema attribute's value isn't of its declared type. Attribute values can't be arrays.
        /// To store several values, use separate attributes.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// A nested schema attribute is sent as one dotted key, such as <c>{"address.city": "Seattle"}</c>
        /// instead of <c>{"address": {"city": "Seattle"}}</c>.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// Schema attributes are optional, and a null value counts as an absent attribute.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 0, Max = 1000)]
        public string AttributesData { get; set; }

        /// <summary>
        /// Checks to see if the AttributesData property is set.
        /// </summary>
        internal bool IsSetAttributesData() => this.AttributesData != null;

        /// <summary>
        /// Gets and sets the property ContactListName. 
        /// <para>
        /// The name of the contact list.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ContactListName { get; set; }

        /// <summary>
        /// Checks to see if the ContactListName property is set.
        /// </summary>
        internal bool IsSetContactListName() => this.ContactListName != null;

        /// <summary>
        /// Gets and sets the property DefaultSubscriptionStatus. 
        /// <para>
        /// The default subscription status of the contact. If you don't specify a value, the
        /// stored value doesn't change.
        /// </para>
        /// </summary>
        public DefaultContactSubscriptionStatus DefaultSubscriptionStatus { get; set; }

        /// <summary>
        /// Checks to see if the DefaultSubscriptionStatus property is set.
        /// </summary>
        internal bool IsSetDefaultSubscriptionStatus() => this.DefaultSubscriptionStatus != null;

        /// <summary>
        /// Gets and sets the property EmailAddress. 
        /// <para>
        /// The contact's email address.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Checks to see if the EmailAddress property is set.
        /// </summary>
        internal bool IsSetEmailAddress() => this.EmailAddress != null;

        /// <summary>
        /// Gets and sets the property TopicPreferences. 
        /// <para>
        /// The contact's preference for being opted-in to or opted-out of a topic.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<TopicPreference> TopicPreferences { get; set; } = AWSConfigs.InitializeCollections ? new List<TopicPreference>() : null;

        /// <summary>
        /// Checks to see if the TopicPreferences property is set.
        /// </summary>
        internal bool IsSetTopicPreferences() => this.TopicPreferences != null && (this.TopicPreferences.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UnsubscribeAll. 
        /// <para>
        /// A boolean value status noting if the contact is unsubscribed from all contact list
        /// topics.
        /// </para>
        /// </summary>
        public bool? UnsubscribeAll { get; set; }

        /// <summary>
        /// Checks to see if the UnsubscribeAll property is set.
        /// </summary>
        internal bool IsSetUnsubscribeAll() => this.UnsubscribeAll.HasValue;
    }
}
