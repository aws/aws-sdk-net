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
    /// Describes a guardrail provider registered on a policy engine. It includes the credential
    /// provider, the URL through which the policy engine calls the provider, the provider
    /// settings, and the checks that the provider offers.
    /// </summary>
    public partial class PolicyInformationProviderConfiguration
    {
        /// <summary>
        /// Gets and sets the property CredentialProvider. 
        /// <para>
        /// The credential provider that the policy engine uses to call the provider. It is one
        /// of the following:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        /// For a third-party provider, the API key credential provider that stores your provider
        /// API key.
        /// </para>
        ///  </li> <li> 
        /// <para>
        /// For the built-in <c>BedrockGuardrails</c> provider, IAM. The policy engine calls Amazon
        /// Bedrock Guardrails with Amazon Web Services credentials instead of a credential provider.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PolicyInformationProviderCredentialProvider CredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProvider property is set.
        /// </summary>
        internal bool IsSetCredentialProvider() => this.CredentialProvider != null;

        /// <summary>
        /// Gets and sets the property ProviderCapabilities. 
        /// <para>
        /// The checks that the provider offers, keyed by check name, such as <c>CheckPoint::PromptAttack</c>.
        /// Policies call these checks in a guardrails condition block.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 20)]
        public Dictionary<string, PolicyInformationProviderCapability> ProviderCapabilities { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, PolicyInformationProviderCapability>() : null;

        /// <summary>
        /// Checks to see if the ProviderCapabilities property is set.
        /// </summary>
        internal bool IsSetProviderCapabilities() => this.ProviderCapabilities != null && (this.ProviderCapabilities.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Settings. 
        /// <para>
        /// The provider settings, keyed by setting name, including <c>windowSize</c>. You can't
        /// change these settings.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 10)]
        public Dictionary<string, Amazon.Runtime.Documents.Document> Settings { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, Amazon.Runtime.Documents.Document>() : null;

        /// <summary>
        /// Checks to see if the Settings property is set.
        /// </summary>
        internal bool IsSetSettings() => this.Settings != null && (this.Settings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The URL through which the policy engine calls the provider. If you didn't specify
        /// a URL, the policy engine uses the provider's default URL.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
