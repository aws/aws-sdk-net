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
    /// The OAuth client credentials a provider uses to authenticate to its authorization
    /// server. Supply this when creating a provider; on update, omit it to leave the existing
    /// client unchanged. Any client secret given here is write-only and is never returned
    /// on reads.
    /// </summary>
    public partial class ClientAuthenticationConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property ClientAuthenticationMethod. 
        /// <para>
        /// How the client authenticates to its authorization server. Optional: when omitted,
        /// the service defaults to CLIENT_SECRET_BASIC. CLIENT_SECRET_BASIC and CLIENT_SECRET_POST
        /// both require a clientSecret; NONE is a public client that sends no secret.
        /// </para>
        /// </summary>
        public ClientAuthenticationMethod ClientAuthenticationMethod { get; set; }

        /// <summary>
        /// Checks to see if the ClientAuthenticationMethod property is set.
        /// </summary>
        internal bool IsSetClientAuthenticationMethod() => this.ClientAuthenticationMethod != null;

        /// <summary>
        /// Gets and sets the property ClientId. 
        /// <para>
        /// OAuth client identifier registered with the authorization server.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 512)]
        public string ClientId { get; set; }

        /// <summary>
        /// Checks to see if the ClientId property is set.
        /// </summary>
        internal bool IsSetClientId() => this.ClientId != null;

        /// <summary>
        /// Gets and sets the property ClientSecret. 
        /// <para>
        /// The client secret, supplied either as a value for the service to store or as a reference
        /// to a secret you own. Required when clientAuthenticationMethod is CLIENT_SECRET_BASIC
        /// or CLIENT_SECRET_POST, and must be omitted when it is NONE.
        /// </para>
        /// </summary>
        public ClientSecretInput ClientSecret { get; set; }

        /// <summary>
        /// Checks to see if the ClientSecret property is set.
        /// </summary>
        internal bool IsSetClientSecret() => this.ClientSecret != null;
    }
}
