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
    /// Container for the parameters to the GetCredentialProvider operation. Retrieves a CredentialProvider
    /// of any provider type. Credential material is never returned: the response reports
    /// the Amazon Resource Name of the secret holding each credential, not its value. Nor
    /// does the response include the provider's tags; call <c>ListTagsForResource</c> for
    /// those. <para> This is also the operation to poll while an asynchronous create, update,
    /// or delete settles: <c>status</c> reports the transition. Once a delete finishes the
    /// provider no longer exists, so this operation returns <c>ResourceNotFoundException</c>
    /// rather than a deleted status. </para>
    /// </summary>
    public partial class GetCredentialProviderRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property CredentialProviderIdentifier. 
        /// <para>
        /// Identifies a credential provider. Accepts either the provider's ARN or its service-generated
        /// ID; both refer to the same provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string CredentialProviderIdentifier { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderIdentifier property is set.
        /// </summary>
        internal bool IsSetCredentialProviderIdentifier() => this.CredentialProviderIdentifier != null;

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
