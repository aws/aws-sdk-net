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
    /// API key credential provider input configuration. On create, apiKeySecretInput is required
    /// (enforced by the service); on update it is optional and omitting it leaves the stored
    /// secret unchanged.
    /// </summary>
    public partial class ApiKeyCredentialProviderConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property ApiKeySecretInput. 
        /// <para>
        /// API key material: a raw managed key or an external secret reference.
        /// </para>
        /// </summary>
        public ApiKeySecretInput ApiKeySecretInput { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeySecretInput property is set.
        /// </summary>
        internal bool IsSetApiKeySecretInput() => this.ApiKeySecretInput != null;
    }
}
