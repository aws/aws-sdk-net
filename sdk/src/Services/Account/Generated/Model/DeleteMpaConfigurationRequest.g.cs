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
    /// Container for the parameters to the DeleteMpaConfiguration operation. Removes multi-party
    /// approval from the calling management account. This operation starts an approval session
    /// for the currently associated team and returns an HTTP 202 response. Multi-party approval
    /// stays in effect for your account until the team approves the session.
    /// </summary>
    public partial class DeleteMpaConfigurationRequest : AmazonAccountRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// A unique, case-sensitive identifier that you provide to ensure the idempotency of
        /// the request. If you retry a request with the same client token and the same parameters,
        /// the operation returns the result of the original request without an error and doesn't
        /// start a new approval session. If you use the same client token with different parameters,
        /// the operation returns a <c>ConflictException</c>. Amazon Web Services SDKs generate
        /// a client token for you if you don't specify one.
        /// </para>
        /// </summary>
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property RequesterComment. 
        /// <para>
        /// An optional comment, up to 200 characters, that the approvers see with the approval
        /// request. Use it to explain why you're removing multi-party approval.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 200)]
        public string RequesterComment { get; set; }

        /// <summary>
        /// Checks to see if the RequesterComment property is set.
        /// </summary>
        internal bool IsSetRequesterComment() => this.RequesterComment != null;
    }
}
