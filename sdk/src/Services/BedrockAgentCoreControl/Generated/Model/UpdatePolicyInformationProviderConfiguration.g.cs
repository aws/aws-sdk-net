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
    /// Specifies the configuration fields to change for a third-party guardrail provider.
    /// Fields that you omit keep their current values. To register a provider that isn't
    /// on the policy engine yet, specify <c>credentialProvider</c> in this object.
    /// </summary>
    public partial class UpdatePolicyInformationProviderConfiguration
    {
        /// <summary>
        /// Gets and sets the property CredentialProvider. 
        /// <para>
        /// The credential provider that the policy engine uses to call the provider. Specify
        /// the API key credential provider in AgentCore Identity that stores your provider API
        /// key.
        /// </para>
        /// </summary>
        public PolicyInformationProviderCredentialProvider CredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProvider property is set.
        /// </summary>
        internal bool IsSetCredentialProvider() => this.CredentialProvider != null;

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The provider URL to set. For a provider with a default URL (<c>CheckPoint</c>, <c>PromptSecurity</c>,
        /// or <c>Zscaler</c>), send an empty object to return to the default URL.
        /// </para>
        /// </summary>
        public UpdatedPolicyInformationProviderUrl Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
