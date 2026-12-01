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
    /// Specifies the credential provider that a policy engine uses to call a guardrail provider.
    /// </summary>
    public partial class PolicyInformationProviderCredentialProvider
    {
        /// <summary>
        /// Gets and sets the property ApiKey. 
        /// <para>
        /// An API key credential provider in AgentCore Identity that stores your provider API
        /// key. Use it for every third-party provider.
        /// </para>
        /// </summary>
        public PolicyInformationProviderApiKeyCredentialProvider ApiKey { get; set; }

        /// <summary>
        /// Checks to see if the ApiKey property is set.
        /// </summary>
        internal bool IsSetApiKey() => this.ApiKey != null;

        /// <summary>
        /// Gets and sets the property Iam. 
        /// <para>
        /// The policy engine calls the provider with Amazon Web Services credentials instead
        /// of a credential provider. Only the built-in <c>BedrockGuardrails</c> provider reports
        /// this value, and you can't specify it in a request.
        /// </para>
        /// </summary>
        public PolicyInformationProviderIamCredentials Iam { get; set; }

        /// <summary>
        /// Checks to see if the Iam property is set.
        /// </summary>
        internal bool IsSetIam() => this.Iam != null;
    }
}
