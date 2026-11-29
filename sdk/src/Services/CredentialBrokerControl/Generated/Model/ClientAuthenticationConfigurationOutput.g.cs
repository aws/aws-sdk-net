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
    /// The client credentials this provider uses to authenticate to its authorization server.
    /// The client secret is reported as an AWS Secrets Manager ARN, never as a value.
    /// </summary>
    public partial class ClientAuthenticationConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property ClientAuthenticationMethod. 
        /// <para>
        /// How a credential provider authenticates itself to its authorization server on token
        /// requests. The authorization server decides which methods it accepts, so choose the
        /// one it is configured for.
        /// </para>
        /// </summary>
        public ClientAuthenticationMethod ClientAuthenticationMethod { get; set; }

        /// <summary>
        /// Checks to see if the ClientAuthenticationMethod property is set.
        /// </summary>
        internal bool IsSetClientAuthenticationMethod() => this.ClientAuthenticationMethod != null;

        /// <summary>
        /// Gets and sets the property ClientId. 
        /// <para>
        /// OAuth client identifier registered with the authorization server.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 512)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property ClientSecretArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the AWS Secrets Manager secret holding the client
        /// secret. Present when clientAuthenticationMethod is CLIENT_SECRET_BASIC or CLIENT_SECRET_POST;
        /// absent for a public client authenticating with NONE.
        /// </para>
        /// </summary>
        public string ClientSecretArn { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretArn property is set.
        /// </summary>
        internal bool IsSetClientSecretArn() => this.ClientSecretArn != null;

        /// <summary>
        /// Gets and sets the property ClientSecretJsonKey. 
        /// <para>
        /// Key to read from the secret's JSON payload. The secret value must be a JSON object,
        /// and this key must be present in it; the value stored under the key is used as the
        /// credential.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientSecretJsonKey { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretJsonKey property is set.
        /// </summary>
        internal bool IsSetClientSecretJsonKey() => this.ClientSecretJsonKey != null;

        /// <summary>
        /// Gets and sets the property ClientSecretSource. 
        /// <para>
        /// Whether the client secret is held in a secret the service owns or in one you own.
        /// </para>
        /// </summary>
        public ClientSecretSource ClientSecretSource { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretSource property is set.
        /// </summary>
        internal bool IsSetClientSecretSource() => this.ClientSecretSource != null;
    }
}
