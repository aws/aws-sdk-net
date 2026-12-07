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
    /// Specifies a third-party guardrail provider to register when you create a policy engine.
    /// It includes the API key credential provider that stores your provider API key and,
    /// optionally, the URL of your provider endpoint.
    /// </summary>
    public partial class CreatePolicyInformationProviderConfiguration
    {
        /// <summary>
        /// Gets and sets the property CredentialProvider. 
        /// <para>
        /// The credential provider that the policy engine uses to call the provider. Specify
        /// the API key credential provider in AgentCore Identity that stores your provider API
        /// key.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public PolicyInformationProviderCredentialProvider CredentialProvider { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProvider property is set.
        /// </summary>
        internal bool IsSetCredentialProvider() => this.CredentialProvider != null;

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The URL of your provider endpoint. If you omit it, <c>CheckPoint</c>, <c>PromptSecurity</c>,
        /// and <c>Zscaler</c> use their default URL. Netskope and Rubrik have no default URL,
        /// so you must specify it. The URL must use HTTPS and must not include a port. Its host
        /// name must match the provider:
        /// </para>
        ///  <dl> <dt>CheckPoint</dt> <dd> 
        /// <para>
        ///  <c>https://api.lakera.ai</c>, which is also the default.
        /// </para>
        ///  </dd> <dt>Netskope</dt> <dd> 
        /// <para>
        /// The API URL of your Netskope tenant, <c>https://<i>tenant</i>.goskope.com/api/v2</c>.
        /// Required.
        /// </para>
        ///  </dd> <dt>PromptSecurity</dt> <dd> 
        /// <para>
        /// The regional host name of your Prompt Security tenant, <c>https://<i>region</i>.prompt.security</c>.
        /// The default is <c>https://useast.prompt.security</c>.
        /// </para>
        ///  </dd> <dt>Rubrik</dt> <dd> 
        /// <para>
        /// The moderation webhook URL of your Rubrik Agent Cloud tenant, on a host name such
        /// as <c>webhooks.air-prod.predibase.com</c>. Required.
        /// </para>
        ///  </dd> <dt>Zscaler</dt> <dd> 
        /// <para>
        ///  <c>https://api.zseclipse.net</c>, which is the default, or a regional host name such
        /// as <c>https://api.us1.zseclipse.net</c>.
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
