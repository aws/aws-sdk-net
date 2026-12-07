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
    /// Where the provider's API key is stored. Reports the ARN of the AWS Secrets Manager
    /// secret holding it and whether that secret is service-owned or yours, never the key
    /// itself.
    /// </summary>
    public partial class ApiKeySecretOutput
    {
        /// <summary>
        /// Gets and sets the property ApiKeySecretArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the AWS Secrets Manager secret holding the API key.
        /// Returned instead of the key itself, so reads never expose the value.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string ApiKeySecretArn { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeySecretArn property is set.
        /// </summary>
        internal bool IsSetApiKeySecretArn() => this.ApiKeySecretArn != null;

        /// <summary>
        /// Gets and sets the property ApiKeySecretJsonKey. 
        /// <para>
        /// The key read from the secret's JSON payload to obtain the API key. Present only when
        /// the secret is one you own and holds a JSON object.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ApiKeySecretJsonKey { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeySecretJsonKey property is set.
        /// </summary>
        internal bool IsSetApiKeySecretJsonKey() => this.ApiKeySecretJsonKey != null;

        /// <summary>
        /// Gets and sets the property ApiKeySecretSource. 
        /// <para>
        /// Whether the secret holding the API key is one the service created and owns (MANAGED),
        /// or one you own in AWS Secrets Manager that the service reads (EXTERNAL).
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SecretSource ApiKeySecretSource { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeySecretSource property is set.
        /// </summary>
        internal bool IsSetApiKeySecretSource() => this.ApiKeySecretSource != null;
    }
}
