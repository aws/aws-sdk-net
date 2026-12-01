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
    /// A new URL for a third-party guardrail provider. For a provider with a default URL
    /// (<c>CheckPoint</c>, <c>PromptSecurity</c>, or <c>Zscaler</c>), send an empty object
    /// to return to the default URL.
    /// </summary>
    public partial class UpdatedPolicyInformationProviderUrl
    {
        /// <summary>
        /// Gets and sets the property OptionalValue. 
        /// <para>
        /// The URL of your provider endpoint. For a provider with a default URL (<c>CheckPoint</c>,
        /// <c>PromptSecurity</c>, or <c>Zscaler</c>), omit this field to return to the default
        /// URL. The URL must use HTTPS and must not include a port, and its host name must match
        /// the provider:
        /// </para>
        ///  <dl> <dt>CheckPoint</dt> <dd> 
        /// <para>
        ///  <c>api.lakera.ai</c> 
        /// </para>
        ///  </dd> <dt>Netskope</dt> <dd> 
        /// <para>
        /// A subdomain of <c>goskope.com</c> 
        /// </para>
        ///  </dd> <dt>PromptSecurity</dt> <dd> 
        /// <para>
        /// A subdomain of <c>prompt.security</c> 
        /// </para>
        ///  </dd> <dt>Rubrik</dt> <dd> 
        /// <para>
        /// A Rubrik Agent Cloud webhook host name, such as <c>webhooks.air-prod.predibase.com</c>
        /// 
        /// </para>
        ///  </dd> <dt>Zscaler</dt> <dd> 
        /// <para>
        ///  <c>api.zseclipse.net</c> or a regional host name such as <c>api.us1.zseclipse.net</c>
        /// 
        /// </para>
        ///  </dd> </dl>
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string OptionalValue { get; set; }

        /// <summary>
        /// Checks to see if the OptionalValue property is set.
        /// </summary>
        internal bool IsSetOptionalValue() => this.OptionalValue != null;
    }
}
