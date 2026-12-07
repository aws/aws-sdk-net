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

namespace Amazon.Assurance.Model
{
    /// <summary>
    /// Container for the parameters to the GetInvitation operation. Retrieves a single invitation,
    /// identified by <c>environmentArn</c> and <c>inviteeAccountId</c>. You can call this
    /// operation from the account that owns the environment or from the invited account.
    /// </summary>
    public partial class GetInvitationRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of the environment the invitation is for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 2048)]
        public string EnvironmentArn { get; set; }

        /// <summary>
        /// Checks to see if the EnvironmentArn property is set.
        /// </summary>
        internal bool IsSetEnvironmentArn() => this.EnvironmentArn != null;

        /// <summary>
        /// Gets and sets the property InviteeAccountId. 
        /// <para>
        /// The AWS account ID of the invited account. Supply this value when you are the environment
        /// owner reading a specific invitee's invitation. Omit it when you are the invited account
        /// reading your own invitation for the environment.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 12, Max = 12)]
        public string InviteeAccountId { get; set; }

        /// <summary>
        /// Checks to see if the InviteeAccountId property is set.
        /// </summary>
        internal bool IsSetInviteeAccountId() => this.InviteeAccountId != null;
    }
}
