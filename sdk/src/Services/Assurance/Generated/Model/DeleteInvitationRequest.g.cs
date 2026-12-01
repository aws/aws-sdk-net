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
    /// Container for the parameters to the DeleteInvitation operation. Deletes an invitation
    /// or unlinks a connected account for an environment. Call this operation from the environment
    /// owner account. This operation is idempotent—deleting an already-removed invitation
    /// or connection has no effect. <para> Withdraws a pending invitation or removes an active
    /// connection, in any state. After you remove the connection, AWS Assurance no longer
    /// evaluates that account. </para>
    /// </summary>
    public partial class DeleteInvitationRequest : AmazonAssuranceRequest
    {
        /// <summary>
        /// Gets and sets the property EnvironmentArn. 
        /// <para>
        /// The ARN of this governance environment.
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
        /// The invited or connected account whose invitation or connection to delete.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 12)]
        public string InviteeAccountId { get; set; }

        /// <summary>
        /// Checks to see if the InviteeAccountId property is set.
        /// </summary>
        internal bool IsSetInviteeAccountId() => this.InviteeAccountId != null;
    }
}
