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

namespace Amazon.Continuum.Model
{
    /// <summary>
    /// Container for the parameters to the StartIntegrationAuthorization operation. Starts
    /// an OAuth authorization for a new Continuum integration. Returns a server-stored OAuth
    /// `state` nonce and the PKCE code challenge for the matching code verifier HoFES retains.
    /// The caller sends the state and code challenge to the provider's authorize endpoint;
    /// CreateIntegration redeems the authorization code with the matching state.
    /// </summary>
    public partial class StartIntegrationAuthorizationRequest : AmazonContinuumRequest
    {
        /// <summary>
        /// Gets and sets the property Name. Optional name the resulting integration will be created
        /// with. When set, the service pre-reserves the name against the forwarded customer account.
        /// </summary>
        [AWSProperty(Min = 1, Max = 255)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property ProviderType. Provider to authorize.
        /// </summary>
        [AWSProperty(Required = true)]
        public IntegrationAuthorizationProviderType ProviderType { get; set; }

        /// <summary>
        /// Checks to see if the ProviderType property is set.
        /// </summary>
        internal bool IsSetProviderType() => this.ProviderType != null;
    }
}
