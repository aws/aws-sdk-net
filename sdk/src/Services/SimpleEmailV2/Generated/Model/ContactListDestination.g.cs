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
    /// An object that contains details about the action of a contact list.
    /// </summary>
    public partial class ContactListDestination
    {
        /// <summary>
        /// Gets and sets the property ContactListImportAction. 
        /// <para>
        /// >The type of action to perform on the addresses. The following are the possible values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// PUT: add the addresses to the contact list. If the record already exists, it will
        /// override it with the new value.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// DELETE: remove the addresses from the contact list.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public ContactListImportAction ContactListImportAction { get; set; }

        /// <summary>
        /// Checks to see if the ContactListImportAction property is set.
        /// </summary>
        internal bool IsSetContactListImportAction() => this.ContactListImportAction != null;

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
        /// Gets and sets the property EmailAddressValidation. 
        /// <para>
        /// The email address validation options for the import job. Use these options to import
        /// only the contacts whose email addresses meet a confidence threshold. You can specify
        /// these options only when <c>ContactListImportAction</c> is <c>PUT</c>. Otherwise, Amazon
        /// SES API v2 rejects the request with a <c>BadRequestException</c>.
        /// </para>
        /// </summary>
        public EmailAddressValidation EmailAddressValidation { get; set; }

        /// <summary>
        /// Checks to see if the EmailAddressValidation property is set.
        /// </summary>
        internal bool IsSetEmailAddressValidation() => this.EmailAddressValidation != null;
    }
}
