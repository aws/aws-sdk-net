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
    /// How the provider's API key is supplied. Set exactly one member: give the key value
    /// and let the service store it in a secret it owns, or point at an AWS Secrets Manager
    /// secret you already own. Either way, reads return only the ARN of the secret, never
    /// the key.
    /// </summary>
    public partial class ApiKeySecretInput
    {
        /// <summary>
        /// Gets and sets the property ApiKey. 
        /// <para>
        /// The API key value. The service stores it in an AWS Secrets Manager secret that the
        /// service owns. Write-only: reads return only the ARN of the secret holding it.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 65536)]
        public string ApiKey { get; set; }

        /// <summary>
        /// Checks to see if the ApiKey property is set.
        /// </summary>
        internal bool IsSetApiKey() => this.ApiKey != null;

        /// <summary>
        /// Gets and sets the property ApiKeySecretReference. 
        /// <para>
        /// An AWS Secrets Manager secret you own that holds the API key. The service reads the
        /// key from your secret rather than storing a copy of its own.
        /// </para>
        /// </summary>
        public SecretReference ApiKeySecretReference { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeySecretReference property is set.
        /// </summary>
        internal bool IsSetApiKeySecretReference() => this.ApiKeySecretReference != null;
    }
}
