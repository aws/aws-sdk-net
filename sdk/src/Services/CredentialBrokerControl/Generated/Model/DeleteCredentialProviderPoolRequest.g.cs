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

namespace Amazon.CredentialBrokerControl.Model
{
    /// <summary>
    /// Container for the parameters to the DeleteCredentialProviderPool operation. Deletes
    /// a CredentialProviderPool. Deletion is asynchronous; the pool transitions to DELETING.
    /// <para> The operation is idempotent. Poll <c>GetCredentialProviderPool</c> until it
    /// returns a resource-not-found error to observe that deletion has finished. </para>
    /// <para> <b>Required permissions:</b> in addition to permission for this operation,
    /// the service performs <c>sso:DeleteApplication</c> on your behalf, but only when the
    /// pool is associated with an IAM Identity Center instance. </para>
    /// </summary>
    public partial class DeleteCredentialProviderPoolRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property CredentialProviderPoolIdentifier. 
        /// <para>
        /// Identifies a credential provider pool. Accepts either the pool's ARN or its service-generated
        /// ID; both refer to the same pool.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CredentialProviderPoolIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderPoolIdentifier property is set.
        /// </summary>
        internal bool IsSetCredentialProviderPoolIdentifier() => this.CredentialProviderPoolIdentifier != null;
    }
}
