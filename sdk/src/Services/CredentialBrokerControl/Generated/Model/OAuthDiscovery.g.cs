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
    /// How the authorization server's OAuth endpoints are determined. Set exactly one member:
    /// give a discovery URL and let the service fetch the endpoints, or state the endpoints
    /// yourself. On reads, this reports the endpoints the service resolved and is using.
    /// </summary>
    public partial class OAuthDiscovery
    {
        /// <summary>
        /// Gets and sets the property AuthorizationServerMetadata. 
        /// <para>
        /// The authorization server's endpoints, supplied explicitly instead of discovered.
        /// </para>
        /// </summary>
        public AuthorizationServerMetadata AuthorizationServerMetadata { get; set; }

        /// <summary>
        /// Checks to see if the AuthorizationServerMetadata property is set.
        /// </summary>
        internal bool IsSetAuthorizationServerMetadata() => this.AuthorizationServerMetadata != null;

        /// <summary>
        /// Gets and sets the property DiscoveryUrl. 
        /// <para>
        /// URL of the authorization server's discovery document. The service fetches it and resolves
        /// the endpoints from it.
        /// </para>
        /// </summary>
        public string DiscoveryUrl { get; set; }

        /// <summary>
        /// Checks to see if the DiscoveryUrl property is set.
        /// </summary>
        internal bool IsSetDiscoveryUrl() => this.DiscoveryUrl != null;
    }
}
