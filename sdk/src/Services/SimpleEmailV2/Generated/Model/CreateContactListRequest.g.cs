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
    /// Container for the parameters to the CreateContactList operation. Creates a contact
    /// list.
    /// </summary>
    public partial class CreateContactListRequest : AmazonSimpleEmailServiceV2Request
    {
        /// <summary>
        /// Gets and sets the property AttributesSchema. 
        /// <para>
        /// The contact attributes schema of the contact list. The schema maps each attribute
        /// name to its type. If you don't specify a schema, or you specify an empty map, the
        /// contact list has no schema. Each attribute that you declare is <c>ACTIVE</c> as soon
        /// as the contact list is created.
        /// </para>
        ///  
        /// <para>
        /// The schema can have a maximum of 20 attributes. An attribute name can have from 1
        /// to 64 characters. It can't contain spaces or other separator characters, control or
        /// format characters, private-use or unassigned characters, or a dollar sign ($). It
        /// can't start with <c>ses:</c>. An attribute can't be named <c>*</c>, because <c>ListContacts</c>
        /// reserves that name in <c>AttributesToGet</c>. Each type must be <c>STRING</c>, <c>NUMBER</c>,
        /// <c>BOOLEAN</c>, or <c>DATE</c>. Amazon SES API v2 rejects a schema that doesn't meet
        /// these requirements with a <c>BadRequestException</c>.
        /// </para>
        ///  
        /// <para>
        /// In an attribute name, a period (.) separates nesting levels. For example, <c>address.city</c>
        /// names the <c>city</c> value inside <c>address</c>, written as <c>{"address": {"city":
        /// ...}}</c>. A name can have at most 5 levels, a level can't be empty or contain <c>[</c>,
        /// <c>]</c>, or <c>\</c>, and a level can't have whitespace at its start or end. In a
        /// schema, a name can't also be the parent of another name, such as <c>address</c> together
        /// with <c>address.city</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public Dictionary<string, string> AttributesSchema { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the AttributesSchema property is set.
        /// </summary>
        internal bool IsSetAttributesSchema() => this.AttributesSchema != null && (this.AttributesSchema.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property Description. 
        /// <para>
        /// A description of what the contact list is about.
        /// </para>
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags associated with a contact list.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Tag> Tags { get; set; } = AWSConfigs.InitializeCollections ? new List<Tag>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Topics. 
        /// <para>
        /// An interest group, theme, or label within a list. A contact list can have multiple
        /// topics.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<Topic> Topics { get; set; } = AWSConfigs.InitializeCollections ? new List<Topic>() : null;

        /// <summary>
        /// Checks to see if the Topics property is set.
        /// </summary>
        internal bool IsSetTopics() => this.Topics != null && (this.Topics.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
