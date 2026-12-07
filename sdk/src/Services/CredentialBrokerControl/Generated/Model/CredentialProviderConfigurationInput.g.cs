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
    /// Credential provider input configuration. Exactly one member is set based on the provider
    /// type. The same shape is used for create and update: on create the service requires
    /// the type-specific fields (enforced in the business layer); on update every field is
    /// optional and an omitted field is left unchanged (partial update).
    /// </summary>
    public partial class CredentialProviderConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property ApiKeyConfiguration. 
        /// <para>
        /// API key configuration.
        /// </para>
        /// </summary>
        public ApiKeyCredentialProviderConfigurationInput ApiKeyConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeyConfiguration property is set.
        /// </summary>
        internal bool IsSetApiKeyConfiguration() => this.ApiKeyConfiguration != null;

        /// <summary>
        /// Gets and sets the property OauthConfiguration. 
        /// <para>
        /// OAuth / OIDC configuration.
        /// </para>
        /// </summary>
        public OAuthCredentialProviderConfigurationInput OauthConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OauthConfiguration property is set.
        /// </summary>
        internal bool IsSetOauthConfiguration() => this.OauthConfiguration != null;
    }
}
