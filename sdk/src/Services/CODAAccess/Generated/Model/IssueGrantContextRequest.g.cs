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

namespace Amazon.CODAAccess.Model
{
    /// <summary>
    /// Container for the parameters to the IssueGrantContext operation. Returns a grant context
    /// for a capability grant. To assume the grant's role, call the STS AssumeRole operation
    /// with the grant context's <c>RoleArn</c> as the role to assume and its <c>ProvidedContext</c>
    /// as an entry in <c>ProvidedContexts</c>. You must have permission for <c>sts:AssumeRole</c>
    /// and <c>sts:SetContext</c> on the role. <para> The access group's resource policy must
    /// allow you, and the grant must be associated with the access group. The grant must
    /// be <c>ACTIVE</c> and of type <c>DELEGATION_AND_ACCESS</c>, and its delegation must
    /// be <c>ACCEPTED</c> and not about to expire. Otherwise, or if the access group or the
    /// grant does not exist or is not in your account, the operation fails with <c>AccessDeniedException</c>.
    /// The session context mapping of your account must set <c>Operator</c> and <c>OperatorEntity</c>,
    /// and both must resolve for the calling principal; otherwise, the operation fails with
    /// <c>ValidationException</c>. </para> <para> The grant context is valid only for the
    /// calling principal and only for the role in its <c>RoleArn</c>. The session that you
    /// obtain lasts up to 1 hour and ends no later than the delegation's <c>ExpiresAt</c>.
    /// IAM CODA does not issue credentials, and a grant context does not guarantee that the
    /// role's trust policy allows you to assume the role. Each call returns a new grant context,
    /// and an unused grant context expires. </para>
    /// </summary>
    public partial class IssueGrantContextRequest : AmazonCODAAccessRequest
    {
        /// <summary>
        /// Gets and sets the property AccessGroupArn. 
        /// <para>
        /// The ARN of the access group to issue the grant context for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string AccessGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the AccessGroupArn property is set.
        /// </summary>
        internal bool IsSetAccessGroupArn() => this.AccessGroupArn != null;

        /// <summary>
        /// Gets and sets the property CapabilityGrantArn. 
        /// <para>
        /// The ARN of the capability grant to issue the grant context for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string CapabilityGrantArn { get; set; }

        /// <summary>
        /// Checks to see if the CapabilityGrantArn property is set.
        /// </summary>
        internal bool IsSetCapabilityGrantArn() => this.CapabilityGrantArn != null;
    }
}
