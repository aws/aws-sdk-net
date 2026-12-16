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
    /// PayPal configuration output, with the ARN of the secret that holds the client secret.
    /// </summary>
    public partial class PayPalConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property ClientId. PayPal REST app client ID.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property ClientSecretArn. ARN of the secret that holds the client
        /// secret.
        /// </summary>
        [AWSProperty(Required = true)]
        public Secret ClientSecretArn { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretArn property is set.
        /// </summary>
        internal bool IsSetClientSecretArn() => this.ClientSecretArn != null;

        /// <summary>
        /// Gets and sets the property ClientSecretJsonKey. 
        /// <para>
        /// The key in the secret's JSON value that holds the client secret. Present only when
        /// the secret stores the client secret under a named key.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ClientSecretJsonKey { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretJsonKey property is set.
        /// </summary>
        internal bool IsSetClientSecretJsonKey() => this.ClientSecretJsonKey != null;

        /// <summary>
        /// Gets and sets the property ClientSecretSource. 
        /// <para>
        /// Where the client secret is stored.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>MANAGED</c> - AgentCore stores the client secret.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>EXTERNAL</c> - The client secret is in your own Amazon Web Services Secrets Manager
        /// secret.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        public SecretSourceType ClientSecretSource { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecretSource property is set.
        /// </summary>
        internal bool IsSetClientSecretSource() => this.ClientSecretSource != null;

        /// <summary>
        /// Gets and sets the property Environment. 
        /// <para>
        /// The PayPal environment that the REST app belongs to.
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>LIVE</c> - The PayPal production environment.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>SANDBOX</c> - The PayPal sandbox environment, for testing.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public PayPalEnvironmentType Environment { get; set; }

        /// <summary>
        /// Checks to see if the Environment property is set.
        /// </summary>
        internal bool IsSetEnvironment() => this.Environment != null;
    }
}
