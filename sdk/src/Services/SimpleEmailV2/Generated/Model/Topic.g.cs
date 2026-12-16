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
    /// An interest group, theme, or label within a list. Lists can have multiple topics.
    /// </summary>
    public partial class Topic
    {
        /// <summary>
        /// Gets and sets the property DefaultSubscriptionStatus. 
        /// <para>
        /// The default subscription status to be applied to a contact if the contact has not
        /// noted their preference for subscribing to a topic.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SubscriptionStatus DefaultSubscriptionStatus { get; set; }

        /// <summary>
        /// Checks to see if the DefaultSubscriptionStatus property is set.
        /// </summary>
        internal bool IsSetDefaultSubscriptionStatus() => this.DefaultSubscriptionStatus != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of what the topic is about, which the contact will see.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The name of the topic the contact will see.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property SubscriptionManagement. 
        /// <para>
        /// Specifies whether Amazon SES manages subscriptions for the topic. If the value is
        /// <c>DISABLED</c>, Amazon SES doesn't add an unsubscribe link or unsubscribe headers
        /// for the topic to your emails, and doesn't check subscriptions to the topic before
        /// it sends. If you don't specify a value, the topic uses <c>ENABLED</c>.
        /// </para>
        ///  
        /// <para>
        /// You set this value when you create the topic. An <c>UpdateContactList</c> request
        /// that specifies a different value for an existing topic fails. If you don't specify
        /// a value, or you specify the stored value, the stored value doesn't change.
        /// </para>
        ///  
        /// <para>
        /// A topic whose value is <c>DISABLED</c> isn't in <c>TopicDefaultPreferences</c>, and
        /// isn't in the <c>TopicPreferences</c> of a <c>GetContact</c> or <c>ListContacts</c>
        /// response, even when the contact has an explicit preference for it. Amazon SES still
        /// stores that preference.
        /// </para>
        /// </summary>
        public FeatureStatus SubscriptionManagement { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionManagement property is set.
        /// </summary>
        internal bool IsSetSubscriptionManagement() => this.SubscriptionManagement != null;

        /// <summary>
        /// Gets and sets the property TopicName. 
        /// <para>
        /// The name of the topic.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string TopicName { get; set; }

        /// <summary>
        /// Checks to see if the TopicName property is set.
        /// </summary>
        internal bool IsSetTopicName() => this.TopicName != null;
    }
}
