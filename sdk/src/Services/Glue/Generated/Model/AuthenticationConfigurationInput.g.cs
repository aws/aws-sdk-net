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

namespace Amazon.Glue.Model
{
    /// <summary>
    /// A structure containing the authentication configuration in the CreateConnection request.
    /// </summary>
    public partial class AuthenticationConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property AuthenticationType. 
        /// <para>
        /// A structure containing the authentication configuration in the CreateConnection request.
        /// </para>
        /// </summary>
        public AuthenticationType AuthenticationType { get; set; }

        /// <summary>
        /// Checks to see if the AuthenticationType property is set.
        /// </summary>
        internal bool IsSetAuthenticationType() => this.AuthenticationType != null;

        /// <summary>
        /// Gets and sets the property BasicAuthenticationCredentials. 
        /// <para>
        /// The credentials used when the authentication type is basic authentication.
        /// </para>
        /// </summary>
        public BasicAuthenticationCredentials BasicAuthenticationCredentials { get; set; }

        /// <summary>
        /// Checks to see if the BasicAuthenticationCredentials property is set.
        /// </summary>
        internal bool IsSetBasicAuthenticationCredentials() => this.BasicAuthenticationCredentials != null;

        /// <summary>
        /// Gets and sets the property CredentialBrokerProperties. 
        /// <para>
        /// Credential broker settings used to obtain OAuth tokens for this connection.
        /// </para>
        /// </summary>
        public CredentialBrokerProperties CredentialBrokerProperties { get; set; }

        /// <summary>
        /// Checks to see if the CredentialBrokerProperties property is set.
        /// </summary>
        internal bool IsSetCredentialBrokerProperties() => this.CredentialBrokerProperties != null;

        /// <summary>
        /// Gets and sets the property CustomAuthenticationCredentials. 
        /// <para>
        /// The credentials used when the authentication type is custom authentication.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Sensitive = true)]
        public Dictionary<string, string> CustomAuthenticationCredentials { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the CustomAuthenticationCredentials property is set.
        /// </summary>
        internal bool IsSetCustomAuthenticationCredentials() => this.CustomAuthenticationCredentials != null && (this.CustomAuthenticationCredentials.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property KmsKeyArn. 
        /// <para>
        /// The ARN of the KMS key used to encrypt the connection. Only taken an as input in the
        /// request and stored in the Secret Manager.
        /// </para>
        /// </summary>
        public string KmsKeyArn { get; set; }

        /// <summary>
        /// Checks to see if the KmsKeyArn property is set.
        /// </summary>
        internal bool IsSetKmsKeyArn() => this.KmsKeyArn != null;

        /// <summary>
        /// Gets and sets the property OAuth2Properties. 
        /// <para>
        /// The properties for OAuth2 authentication in the CreateConnection request.
        /// </para>
        /// </summary>
        public OAuth2PropertiesInput OAuth2Properties { get; set; }

        /// <summary>
        /// Checks to see if the OAuth2Properties property is set.
        /// </summary>
        internal bool IsSetOAuth2Properties() => this.OAuth2Properties != null;

        /// <summary>
        /// Gets and sets the property SecretArn. 
        /// <para>
        /// The secret manager ARN to store credentials in the CreateConnection request.
        /// </para>
        /// </summary>
        public string SecretArn { get; set; }

        /// <summary>
        /// Checks to see if the SecretArn property is set.
        /// </summary>
        internal bool IsSetSecretArn() => this.SecretArn != null;
    }
}
