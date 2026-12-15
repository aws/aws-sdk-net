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

namespace Amazon.CODA.Model
{
    /// <summary>
    /// Container for the parameters to the PutAccessGroupPolicy operation. Sets the resource
    /// policy of the specified access group. The change can take a short time to apply to
    /// calls to the IssueGrantContext operation of IAM CODA Access. <para> An empty policy
    /// document resets the access group to its default policy, which allows principals in
    /// the owning account to call that operation if their identity-based policies also allow
    /// it. </para>
    /// </summary>
    public partial class PutAccessGroupPolicyRequest : AmazonCODARequest
    {
        /// <summary>
        /// Gets and sets the property AccessGroupArn. 
        /// <para>
        /// The ARN of the access group whose resource policy to set.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 1011)]
        public string AccessGroupArn { get; set; }

        /// <summary>
        /// Checks to see if the AccessGroupArn property is set.
        /// </summary>
        internal bool IsSetAccessGroupArn() => this.AccessGroupArn != null;

        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property PolicyDocument. 
        /// <para>
        /// The resource policy to set, in JSON format. Every principal that the policy names
        /// must exist. Specify an empty string to reset the access group to its default policy.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Max = 20480)]
        public string PolicyDocument { get; set; }

        /// <summary>
        /// Checks to see if the PolicyDocument property is set.
        /// </summary>
        internal bool IsSetPolicyDocument() => this.PolicyDocument != null;
    }
}
