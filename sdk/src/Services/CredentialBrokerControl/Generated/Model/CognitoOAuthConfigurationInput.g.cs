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
    /// Settings for a provider that obtains credentials from an Amazon Cognito user pool.
    /// The user pool determines the endpoints, so <c>userPoolId</c> is required.
    /// </summary>
    public partial class CognitoOAuthConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property ClientAuthenticationConfiguration.
        /// </summary>
        public ClientAuthenticationConfigurationInput ClientAuthenticationConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the ClientAuthenticationConfiguration property is set.
        /// </summary>
        internal bool IsSetClientAuthenticationConfiguration() => this.ClientAuthenticationConfiguration != null;

        /// <summary>
        /// Gets and sets the property CognitoRegion. 
        /// <para>
        /// Defaults to the call region when omitted.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string CognitoRegion { get; set; }

        /// <summary>
        /// Checks to see if the CognitoRegion property is set.
        /// </summary>
        internal bool IsSetCognitoRegion() => this.CognitoRegion != null;

        /// <summary>
        /// Gets and sets the property OnBehalfOfTokenExchangeConfiguration.
        /// </summary>
        public OnBehalfOfTokenExchangeConfigurationInput OnBehalfOfTokenExchangeConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OnBehalfOfTokenExchangeConfiguration property is set.
        /// </summary>
        internal bool IsSetOnBehalfOfTokenExchangeConfiguration() => this.OnBehalfOfTokenExchangeConfiguration != null;

        /// <summary>
        /// Gets and sets the property UserPoolId. 
        /// <para>
        /// Identifier of the Amazon Cognito user pool that issues the credentials.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 55)]
        public string UserPoolId { get; set; }

        /// <summary>
        /// Checks to see if the UserPoolId property is set.
        /// </summary>
        internal bool IsSetUserPoolId() => this.UserPoolId != null;
    }
}
