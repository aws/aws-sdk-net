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

namespace Amazon.CredentialBroker.Model
{
    /// <summary>
    /// Container for the parameters to the GetApiKey operation. Retrieves the API key held
    /// by an API key credential provider. The broker reads the key from the AWS Secrets Manager
    /// secret the provider was configured with and returns it, so your workload does not
    /// need its own access to that secret.
    /// </summary>
    public partial class GetApiKeyRequest : AmazonCredentialBrokerRequest
    {
        /// <summary>
        /// Gets and sets the property CredentialProviderArn. 
        /// <para>
        /// Amazon Resource Name of the credential provider to obtain the key from. The provider
        /// must be an API key provider and must be READY.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CredentialProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderArn property is set.
        /// </summary>
        internal bool IsSetCredentialProviderArn() => this.CredentialProviderArn != null;
    }
}
