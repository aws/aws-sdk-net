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

namespace Amazon.Account.Model
{
    /// <summary>
    /// This is the response object from the GetContactInformation operation.
    /// </summary>
    public partial class GetContactInformationResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property ContactInformation. 
        /// <para>
        /// Contains the details of the primary contact information associated with an Amazon
        /// Web Services account.
        /// </para>
        /// </summary>
        public ContactInformation ContactInformation { get; set; }

        /// <summary>
        /// Checks to see if the ContactInformation property is set.
        /// </summary>
        internal bool IsSetContactInformation() => this.ContactInformation != null;

        /// <summary>
        /// Gets and sets the property VerificationStatus. 
        /// <para>
        /// The verification status of the primary contact phone number that is currently associated
        /// with the account. Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>VERIFIED</c>: The phone number currently on file is verified.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UNVERIFIED</c>: The phone number currently on file isn't verified. If you change
        /// the phone number, the status describes the new number.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NOT_SUPPORTED</c>: Phone number verification isn't available for this account.
        /// </para>
        ///  </li> </ul> 
        /// <para>
        /// This operation doesn't return <c>PENDING</c>. After you call <a>SendPhoneNumberVerification</a>,
        /// the status remains <c>UNVERIFIED</c> until <a>VerifyPhoneNumber</a> succeeds. In partitions
        /// where phone number verification isn't offered, the response doesn't include this field.
        /// </para>
        /// </summary>
        public PhoneNumberVerificationStatus VerificationStatus { get; set; }

        /// <summary>
        /// Checks to see if the VerificationStatus property is set.
        /// </summary>
        internal bool IsSetVerificationStatus() => this.VerificationStatus != null;
    }
}
