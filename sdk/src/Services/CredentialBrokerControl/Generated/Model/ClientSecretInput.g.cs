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
    /// How the provider's OAuth client secret is supplied. Set exactly one member: give the
    /// secret value and let the service store it, or point at a Secrets Manager secret you
    /// already own. Either way, reads return only the ARN of the secret, never the value.
    /// </summary>
    public partial class ClientSecretInput
    {
        /// <summary>
        /// Gets and sets the property ClientSecret. 
        /// <para>
        /// The client secret value. The service stores it in a Secrets Manager secret that it
        /// owns.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 2048)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecret property is set.
        /// </summary>
        internal bool IsSetClientSecret() => this.ClientSecret != null;

        /// <summary>
        /// Gets and sets the property ClientSecretReference. 
        /// <para>
        /// A Secrets Manager secret you own that holds the client secret.
        /// </para>
        /// </summary>
        public SecretReference ClientSecretReference { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretReference property is set.
        /// </summary>
        internal bool IsSetClientSecretReference() => this.ClientSecretReference != null;
    }
}
