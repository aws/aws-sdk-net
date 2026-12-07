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
    /// Container for the parameters to the CreateCredentialProvider operation. Creates a
    /// CredentialProvider under a parent CredentialProviderPool. The provider type is determined
    /// by which member of <c>providerConfigurationInput</c> you set: <c>oauthConfiguration</c>
    /// creates an <c>OAUTH</c> provider, <c>apiKeyConfiguration</c> an <c>API_KEY</c> provider.
    /// Set exactly one. The operation always returns 202 Accepted. <para> Creation is asynchronous.
    /// The provider is returned with a transitional <c>status</c> and reaches <c>READY</c>
    /// or <c>FAILED</c> on its own; poll <c>GetCredentialProvider</c> to observe the transition.
    /// </para> <para> Credentials this provider caches are encrypted under the parent pool's
    /// encryption configuration unless the provider overrides it. Within <c>oauthConfiguration</c>,
    /// set <c>providerEncryptionConfiguration</c> to a customer managed key to use that key
    /// in place of the pool's, or to <c>inheritFromPool</c> to follow the pool. A provider
    /// cannot select service-managed encryption on its own, the only way to use the service-owned
    /// key is to inherit it from a pool configured that way. An OAuth provider's response
    /// reports which applies in <c>encryptionSource</c>, as <c>INHERITED</c> or <c>PROVIDER_OVERRIDE</c>,
    /// alongside the resolved <c>encryptionConfiguration</c>. </para> <para> <b>Required
    /// permissions:</b> in addition to permission for this operation, the service performs
    /// these actions on your behalf, each only when the request calls for it: <c>secretsmanager:GetSecretValue</c>
    /// and <c>secretsmanager:DescribeSecret</c> when the provider references a secret you
    /// own; <c>secretsmanager:CreateSecret</c> when you supply the credential value instead,
    /// so that the service stores it in a secret it creates; and <c>kms:CreateGrant</c>,
    /// <c>kms:DescribeKey</c>, <c>kms:GenerateDataKeyWithoutPlaintext</c>, <c>kms:ReEncryptFrom</c>,
    /// <c>kms:ReEncryptTo</c>, <c>kms:Encrypt</c>, and <c>kms:Decrypt</c> when a customer
    /// managed KMS key is in use. </para>
    /// </summary>
    public partial class CreateCredentialProviderRequest : AmazonCredentialBrokerControlRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// SDK-populated idempotency token for safe retries.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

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

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name for the credential provider. Must be unique among the providers that currently
        /// exist in the same pool. You can change it later with UpdateCredentialProvider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProviderConfigurationInput. 
        /// <para>
        /// Type-specific input configuration. Exactly one member must be set.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public CredentialProviderConfigurationInput ProviderConfigurationInput { get; set; }

        /// <summary>
        /// Checks to see if the ProviderConfigurationInput property is set.
        /// </summary>
        internal bool IsSetProviderConfigurationInput() => this.ProviderConfigurationInput != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags attached to a resource, as key-value pairs. Keys are unique within a resource
        /// and are case-sensitive. Use tags to categorize resources and to control access with
        /// tag-based IAM policies.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
