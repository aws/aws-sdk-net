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
    /// OAuth credential provider input configuration. On create, allowedGrantTypes and vendorConfigurationInput
    /// are required (enforced by the service). On update every field is optional; omit a
    /// field to leave it unchanged, and the supplied vendor member must match the provider's
    /// existing vendor type.
    /// </summary>
    public partial class OAuthCredentialProviderConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property AllowedGrantTypes. 
        /// <para>
        /// The grant types this provider is allowed to use. Required on create; omit on update
        /// to leave unchanged.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 4)]
        public List<string> AllowedGrantTypes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AllowedGrantTypes property is set.
        /// </summary>
        internal bool IsSetAllowedGrantTypes() => this.AllowedGrantTypes != null && (this.AllowedGrantTypes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AllowedSessionBindingUrls. 
        /// <para>
        /// Return URLs this provider accepts at the end of a user consent flow. Required when
        /// allowedGrantTypes includes AUTHORIZATION_CODE.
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
        /// Gets and sets the property ProviderEncryptionConfiguration. 
        /// <para>
        /// Overrides the pool-level customer-managed KMS key. Omit to leave the current encryption
        /// configuration unchanged.
        /// </para>
        /// </summary>
        public ProviderEncryptionConfiguration ProviderEncryptionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ProviderEncryptionConfiguration property is set.
        /// </summary>
        internal bool IsSetProviderEncryptionConfiguration() => this.ProviderEncryptionConfiguration != null;

        /// <summary>
        /// Gets and sets the property VendorConfigurationInput. 
        /// <para>
        /// Vendor-specific OAuth configuration (GitHub, Google, custom, and others). Required
        /// on create; omit on update to leave unchanged.
        /// </para>
        /// </summary>
        public OAuthVendorConfigurationInput VendorConfigurationInput { get; set; }

        /// <summary>
        /// Checks to see if the VendorConfigurationInput property is set.
        /// </summary>
        internal bool IsSetVendorConfigurationInput() => this.VendorConfigurationInput != null;
    }
}
