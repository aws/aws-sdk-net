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
    /// Configures on-behalf-of token exchange (RFC 8693) for a credential provider, so the
    /// provider can trade a token identifying a user for a token scoped to another audience
    /// while preserving that user's identity. Supply this to enable the <c>TOKEN_EXCHANGE</c>
    /// grant; omit it on update to leave the existing exchange configuration unchanged.
    /// </summary>
    public partial class OnBehalfOfTokenExchangeConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property SubjectTokenSource. 
        /// <para>
        /// Where an on-behalf-of token exchange gets the subject token. The token identifying
        /// the user the exchanged token will represent. Set exactly one member.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public SubjectTokenSourceConfiguration SubjectTokenSource { get; set; }

        /// <summary>
        /// Checks to see if the SubjectTokenSource property is set.
        /// </summary>
        internal bool IsSetSubjectTokenSource() => this.SubjectTokenSource != null;

        /// <summary>
        /// Gets and sets the property TokenExchangeActorConfiguration. 
        /// <para>
        /// The actor presented alongside the subject in a token exchange, the party acting on
        /// the user's behalf. Omit to send no actor token.
        /// </para>
        /// </summary>
        public TokenExchangeActorConfigurationInput TokenExchangeActorConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the TokenExchangeActorConfiguration property is set.
        /// </summary>
        internal bool IsSetTokenExchangeActorConfiguration() => this.TokenExchangeActorConfiguration != null;

        /// <summary>
        /// Gets and sets the property TokenExchangeRequesterConfiguration. 
        /// <para>
        /// How the provider authenticates to the authorization server when making the token exchange
        /// request. Set exactly one member. This is separate from the provider's main client,
        /// so an exchange can present a different client than the one used to obtain the subject
        /// token.
        /// </para>
        /// </summary>
        public TokenExchangeRequesterConfigurationInput TokenExchangeRequesterConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the TokenExchangeRequesterConfiguration property is set.
        /// </summary>
        internal bool IsSetTokenExchangeRequesterConfiguration() => this.TokenExchangeRequesterConfiguration != null;
    }
}
