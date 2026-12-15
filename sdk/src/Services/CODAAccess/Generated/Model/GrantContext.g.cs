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
    /// The values that you present to the STS AssumeRole operation to assume a capability
    /// grant's role, with the role that they are bound to and their expiration time.
    /// </summary>
    public partial class GrantContext
    {
        /// <summary>
        /// Gets and sets the property ExpiresAt. 
        /// <para>
        /// The date and time when the grant context expires. Present the grant context to AssumeRole
        /// before this time.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property ProvidedContext. 
        /// <para>
        /// The entry to pass in <c>ProvidedContexts</c> on AssumeRole.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public ProvidedContext ProvidedContext { get; set; }

        /// <summary>
        /// Checks to see if the ProvidedContext property is set.
        /// </summary>
        internal bool IsSetProvidedContext() => this.ProvidedContext != null;

        /// <summary>
        /// Gets and sets the property RequestId. 
        /// <para>
        /// The request ID of the IssueGrantContext call, which is also the <c>x-amzn-RequestId</c>
        /// response header and the <c>requestID</c> of the call's CloudTrail event. Use this
        /// value to correlate the AssumeRole call with that event.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string RequestId { get; set; }

        /// <summary>
        /// Checks to see if the RequestId property is set.
        /// </summary>
        internal bool IsSetRequestId() => this.RequestId != null;

        /// <summary>
        /// Gets and sets the property RoleArn. 
        /// <para>
        /// The ARN of the role to assume. The grant context is valid only for this role.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 20, Max = 1011)]
        public string RoleArn { get; set; }

        /// <summary>
        /// Checks to see if the RoleArn property is set.
        /// </summary>
        internal bool IsSetRoleArn() => this.RoleArn != null;
    }
}
