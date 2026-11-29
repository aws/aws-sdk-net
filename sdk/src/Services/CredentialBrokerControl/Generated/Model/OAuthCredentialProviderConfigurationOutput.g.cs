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
    /// Resolved OAuth configuration with redacted client authentication details.
    /// </summary>
    public partial class OAuthCredentialProviderConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property AllowedGrantTypes. 
        /// <para>
        /// The grant types this credential provider is allowed to use. A token request naming
        /// a grant that is not in this list is rejected.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 4)]
        public List<string> AllowedGrantTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AllowedGrantTypes property is set.
        /// </summary>
        internal bool IsSetAllowedGrantTypes() => this.AllowedGrantTypes != null && (this.AllowedGrantTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AllowedSessionBindingUrls. 
        /// <para>
        /// The return URLs this provider accepts at the end of a user consent flow, as configured
        /// at creation. Present only when the provider allows the AUTHORIZATION_CODE grant.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<string> AllowedSessionBindingUrls { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AllowedSessionBindingUrls property is set.
        /// </summary>
        internal bool IsSetAllowedSessionBindingUrls() => this.AllowedSessionBindingUrls != null && (this.AllowedSessionBindingUrls.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CallbackUrls. 
        /// <para>
        /// Redirect URIs to register with the authorization server as allowed callbacks for this
        /// provider. These are the URLs the authorization server redirects a user to after they
        /// complete the authorization flow. Present only when the provider allows the AUTHORIZATION_CODE
        /// grant.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 10)]
        public List<string> CallbackUrls { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the CallbackUrls property is set.
        /// </summary>
        internal bool IsSetCallbackUrls() => this.CallbackUrls != null && (this.CallbackUrls.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property EncryptionConfiguration. 
        /// <para>
        /// How cached tokens are encrypted at rest. Set exactly one member: a customer-managed
        /// configuration must name a KMS key, and a service-managed configuration takes no parameters.
        /// </para>
        /// </summary>
        public EncryptionConfiguration EncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetEncryptionConfiguration() => this.EncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property EncryptionSource. 
        /// <para>
        /// Whether encryptionConfiguration comes from the pool or the provider override.
        /// </para>
        /// </summary>
        public EncryptionSource EncryptionSource { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionSource property is set.
        /// </summary>
        internal bool IsSetEncryptionSource() => this.EncryptionSource != null;

        /// <summary>
        /// Gets and sets the property IdcInstanceArn. 
        /// <para>
        /// Amazon Resource Name of the IAM Identity Center instance to associate with a pool.
        /// The instance must already exist and be in the same Region as the pool.
        /// </para>
        /// </summary>
        public string IdcInstanceArn { get; set; }

        /// <summary>
        /// Checks to see if the IdcInstanceArn property is set.
        /// </summary>
        internal bool IsSetIdcInstanceArn() => this.IdcInstanceArn != null;

        /// <summary>
        /// Gets and sets the property IdentityCenterApplicationArn. 
        /// <para>
        /// Amazon Resource Name of the IAM Identity Center application created for a pool. Service-generated
        /// and read-only. It is created when an Identity Center instance is associated with the
        /// pool and deleted when the association is removed. Because the application belongs
        /// to the pool, every credential provider in that pool reports the same value.
        /// </para>
        /// </summary>
        public string IdentityCenterApplicationArn { get; set; }

        /// <summary>
        /// Checks to see if the IdentityCenterApplicationArn property is set.
        /// </summary>
        internal bool IsSetIdentityCenterApplicationArn() => this.IdentityCenterApplicationArn != null;

        /// <summary>
        /// Gets and sets the property VendorConfigurationOutput. 
        /// <para>
        /// Resolved discovery and redacted client authentication details.
        /// </para>
        /// </summary>
        public OAuthVendorConfigurationOutput VendorConfigurationOutput { get; set; }

        /// <summary>
        /// Checks to see if the VendorConfigurationOutput property is set.
        /// </summary>
        internal bool IsSetVendorConfigurationOutput() => this.VendorConfigurationOutput != null;
    }
}
