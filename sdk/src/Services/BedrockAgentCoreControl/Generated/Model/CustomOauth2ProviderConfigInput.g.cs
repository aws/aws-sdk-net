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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// Input configuration for a custom OAuth2 provider.
    /// </summary>
    public partial class CustomOauth2ProviderConfigInput
    {
        /// <summary>
        /// Gets and sets the property CertificateConfigurations. 
        /// <para>
        /// The private certificate authority (CA) configurations for the identity provider. Use
        /// this to have AgentCore Identity trust a private CA when establishing TLS connections
        /// to identity provider endpoints. You can specify only one certificate authority configuration
        /// in this list. Provide the certificate by reference to an Amazon S3 object or an Amazon
        /// Web Services Secrets Manager secret. You can use this only together with <c>privateEndpoint</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1)]
        public List<CertificateConfiguration> CertificateConfigurations { get; set; } = AWSConfigs.InitializeCollections ? new List<CertificateConfiguration>() : null;

        /// <summary>
        /// Checks to see if the CertificateConfigurations property is set.
        /// </summary>
        internal bool IsSetCertificateConfigurations() => this.CertificateConfigurations != null && (this.CertificateConfigurations.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ClientAuthenticationMethod. 
        /// <para>
        /// The client authentication method to use when authenticating with the token endpoint.
        /// </para>
        /// </summary>
        public ClientAuthenticationMethodType ClientAuthenticationMethod { get; set; }

        /// <summary>
        /// Checks to see if the ClientAuthenticationMethod property is set.
        /// </summary>
        internal bool IsSetClientAuthenticationMethod() => this.ClientAuthenticationMethod != null;

        /// <summary>
        /// Gets and sets the property ClientId. 
        /// <para>
        /// The client ID for the custom OAuth2 provider.
        /// </para>
        /// </summary>
        [AWSProperty(Max = 256)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property ClientSecret. 
        /// <para>
        /// The client secret for the custom OAuth2 provider.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Max = 2048)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecret property is set.
        /// </summary>
        internal bool IsSetClientSecret() => this.ClientSecret != null;

        /// <summary>
        /// Gets and sets the property ClientSecretConfig. 
        /// <para>
        /// A reference to the Amazon Web Services Secrets Manager secret that stores the client
        /// secret. This includes the secret ID and the JSON key used to extract the client secret
        /// value from the secret. Required when <c>clientSecretSource</c> is set to <c>EXTERNAL</c>.
        /// </para>
        /// </summary>
        public SecretReference ClientSecretConfig { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretConfig property is set.
        /// </summary>
        internal bool IsSetClientSecretConfig() => this.ClientSecretConfig != null;

        /// <summary>
        /// Gets and sets the property ClientSecretSource. 
        /// <para>
        /// The source type of the client secret. Use <c>MANAGED</c> if the secret is managed
        /// by the service, or <c>EXTERNAL</c> if you manage the secret yourself in Amazon Web
        /// Services Secrets Manager.
        /// </para>
        /// </summary>
        public SecretSourceType ClientSecretSource { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretSource property is set.
        /// </summary>
        internal bool IsSetClientSecretSource() => this.ClientSecretSource != null;

        /// <summary>
        /// Gets and sets the property OauthDiscovery. 
        /// <para>
        /// The OAuth2 discovery information for the custom provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public Oauth2Discovery OauthDiscovery { get; set; }

        /// <summary>
        /// Checks to see if the OauthDiscovery property is set.
        /// </summary>
        internal bool IsSetOauthDiscovery() => this.OauthDiscovery != null;

        /// <summary>
        /// Gets and sets the property OnBehalfOfTokenExchangeConfig. 
        /// <para>
        /// The configuration for on-behalf-of token exchange. This enables authentication flows
        /// that use RFC 8693 token exchange or RFC 7523 JWT authorization grants.
        /// </para>
        /// </summary>
        public OnBehalfOfTokenExchangeConfigType OnBehalfOfTokenExchangeConfig { get; set; }

        /// <summary>
        /// Checks to see if the OnBehalfOfTokenExchangeConfig property is set.
        /// </summary>
        internal bool IsSetOnBehalfOfTokenExchangeConfig() => this.OnBehalfOfTokenExchangeConfig != null;

        /// <summary>
        /// Gets and sets the property PrivateEndpoint. 
        /// <para>
        /// The default private endpoint for the custom OAuth2 provider, enabling secure connectivity
        /// through a VPC Lattice resource configuration.
        /// </para>
        /// </summary>
        public PrivateEndpoint PrivateEndpoint { get; set; }

        /// <summary>
        /// Checks to see if the PrivateEndpoint property is set.
        /// </summary>
        internal bool IsSetPrivateEndpoint() => this.PrivateEndpoint != null;

        /// <summary>
        /// Gets and sets the property PrivateEndpointOverrides. 
        /// <para>
        /// The private endpoint overrides for the custom OAuth2 provider configuration.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 5)]
        public List<PrivateEndpointOverride> PrivateEndpointOverrides { get; set; } = AWSConfigs.InitializeCollections ? new List<PrivateEndpointOverride>() : null;

        /// <summary>
        /// Checks to see if the PrivateEndpointOverrides property is set.
        /// </summary>
        internal bool IsSetPrivateEndpointOverrides() => this.PrivateEndpointOverrides != null && (this.PrivateEndpointOverrides.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property PrivateKeyJwtConfig. 
        /// <para>
        /// The private_key_jwt client authentication configuration for this credential provider.
        /// When specified, the credential provider uses JWT client assertions to authenticate
        /// with the token endpoint.
        /// </para>
        /// </summary>
        public PrivateKeyJwtConfig PrivateKeyJwtConfig { get; set; }

        /// <summary>
        /// Checks to see if the PrivateKeyJwtConfig property is set.
        /// </summary>
        internal bool IsSetPrivateKeyJwtConfig() => this.PrivateKeyJwtConfig != null;

        /// <summary>
        /// Gets and sets the property TokenRefreshConfig. 
        /// <para>
        /// The configuration for access token refresh. This controls how long before an access
        /// token expires AgentCore Identity will attempt to obtain a new access token.
        /// </para>
        /// </summary>
        public TokenRefreshConfigType TokenRefreshConfig { get; set; }

        /// <summary>
        /// Checks to see if the TokenRefreshConfig property is set.
        /// </summary>
        internal bool IsSetTokenRefreshConfig() => this.TokenRefreshConfig != null;
    }
}
