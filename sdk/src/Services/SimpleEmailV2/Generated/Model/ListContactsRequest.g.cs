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
    /// Container for the parameters to the ListContacts operation. Lists the contacts present
    /// in a specific contact list.
    /// </summary>
    public partial class ListContactsRequest : AmazonSimpleEmailServiceV2Request
    {
        /// <summary>
        /// Gets and sets the property AttributesToGet. 
        /// <para>
        /// The names of the contact attributes to return in the <c>AttributesData</c> of each
        /// contact. You can specify up to 20 names. You can use this parameter with any filter,
        /// or with no filter. If you don't specify this parameter, or if you specify an empty
        /// list, <c>ListContacts</c> doesn't return attribute data.
        /// </para>
        ///  
        /// <para>
        /// To return every attribute in the contact attributes schema of the contact list, specify
        /// <c>*</c> as the only name in the list. If the list contains <c>*</c> and any other
        /// name, Amazon SES API v2 rejects the request with a <c>BadRequestException</c>.
        /// </para>
        ///  
        /// <para>
        /// If the contact list has a contact attributes schema, each name other than <c>*</c>
        /// must be an attribute in the schema. Otherwise, Amazon SES API v2 rejects the request
        /// with a <c>BadRequestException</c>.
        /// </para>
        ///  
        /// <para>
        /// If the contact list has no schema, each name other than <c>*</c> must still be a valid
        /// attribute path, or Amazon SES API v2 rejects the request with a <c>BadRequestException</c>.
        /// A period (.) separates nesting levels, so <c>address.city</c> names the <c>city</c>
        /// value inside <c>address</c>, never a key that contains a period. A name can have at
        /// most 5 levels, and a level can't be empty, contain <c>[</c>, <c>]</c>, or <c>\</c>,
        /// or have whitespace at its start or end. Amazon SES API v2 returns the value at each
        /// listed path, nested the same way in <c>AttributesData</c>, and <c>*</c> returns every
        /// top-level key of each contact. A stored key that itself contains a period can be returned
        /// only with <c>*</c>.
        /// </para>
        ///  
        /// <para>
        /// A request that specifies one or more names also requires permission for <c>ses:GetContact</c>
        /// on the contact list, in addition to <c>ses:ListContacts</c>. Without that permission,
        /// the request fails with an <c>AccessDeniedException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<string> AttributesToGet { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AttributesToGet property is set.
        /// </summary>
        internal bool IsSetAttributesToGet() => this.AttributesToGet != null && (this.AttributesToGet.Count > 0 || !AWSConfigs.InitializeCollections);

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
        /// Gets and sets the property Filter. 
        /// <para>
        /// A filter that can be applied to a list of contacts.
        /// </para>
        /// </summary>
        public ListContactsFilter Filter { get; set; }

        /// <summary>
        /// Checks to see if the Filter property is set.
        /// </summary>
        internal bool IsSetFilter() => this.Filter != null;

        /// <summary>
        /// Gets and sets the property NextToken. 
        /// <para>
        /// A string token indicating that there might be additional contacts available to be
        /// listed. Use the token provided in the Response to use in the subsequent call to ListContacts
        /// with the same parameters to retrieve the next page of contacts.
        /// </para>
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property PageSize. 
        /// <para>
        /// The number of contacts that may be returned at once, which is dependent on if there
        /// are more or less contacts than the value of the PageSize. Use this parameter to paginate
        /// results. If additional contacts exist beyond the specified limit, the <c>NextToken</c>
        /// element is sent in the response. Use the <c>NextToken</c> value in subsequent requests
        /// to retrieve additional contacts.
        /// </para>
        /// </summary>
        public int? PageSize { get; set; }

        /// <summary>
        /// Checks to see if the PageSize property is set.
        /// </summary>
        internal bool IsSetPageSize() => this.PageSize.HasValue;
    }
}
