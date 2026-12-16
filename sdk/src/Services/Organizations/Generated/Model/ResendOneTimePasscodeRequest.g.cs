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

namespace Amazon.Organizations.Model
{
    /// <summary>
    /// Container for the parameters to the ResendOneTimePasscode operation. Sends a new one-time
    /// passcode for a resource that requires one. We send the passcode to the primary email
    /// address of the account. The new passcode replaces the previous one, which no longer
    /// works. The new passcode is valid for 15 minutes. <para> You can request up to three
    /// new passcodes for each resource. If you request one too soon after the previous one
    /// was sent, the operation fails with <c>OneTimePasscodeResendCooldownException</c>,
    /// which tells you when you can request the next passcode. </para> <para> Only the account
    /// that receives the one-time passcode can call this operation. </para>
    /// </summary>
    public partial class ResendOneTimePasscodeRequest : AmazonOrganizationsRequest
    {
        /// <summary>
        /// Gets and sets the property ResourceId. 
        /// <para>
        /// The ID of the resource that you want a new one-time passcode for, such as a handshake
        /// that requires one.
        /// </para>
        ///  
        /// <para>
        /// The <a href="http://wikipedia.org/wiki/regex">regex pattern</a> for handshake ID string
        /// requires "h-" followed by from 8 to 32 lowercase letters or digits.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 34)]
        public string ResourceId { get; set; }

        /// <summary>
        /// Checks to see if the ResourceId property is set.
        /// </summary>
        internal bool IsSetResourceId() => this.ResourceId != null;
    }
}
