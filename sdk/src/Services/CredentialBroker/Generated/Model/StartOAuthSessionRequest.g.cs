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

namespace Amazon.CredentialBroker.Model
{
    /// <summary>
    /// Container for the parameters to the StartOAuthSession operation. Starts a consent
    /// session so an end user can authorize the broker to obtain tokens on their behalf.
    /// Returns a URL to send the user's browser to, and a handle identifying the session.
    /// <para> Call this when GetOAuthToken returns no token for a provider that requires
    /// user consent. When a valid token is already available, this returns it directly and
    /// no consent is needed. </para> <para> The operation is not idempotent and takes no
    /// idempotency token: it is an OAuth consent-flow step rather than durable resource creation.
    /// A replayed session is rejected by <c>CompleteOAuthSessionBinding</c> with <c>SESSION_STATE_CONFLICT</c>.
    /// </para>
    /// </summary>
    public partial class StartOAuthSessionRequest : AmazonCredentialBrokerRequest
    {
        /// <summary>
        /// Gets and sets the property Audiences. 
        /// <para>
        /// Audience values (RFC 8693) naming the intended recipients of this token. Omit unless
        /// the authorization server requires them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> Audiences { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Audiences property is set.
        /// </summary>
        internal bool IsSetAudiences() => this.Audiences != null && (this.Audiences.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CredentialProviderArn. 
        /// <para>
        /// Amazon Resource Name of the credential provider the user is granting consent for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string CredentialProviderArn { get; set; }

        /// <summary>
        /// Checks to see if the CredentialProviderArn property is set.
        /// </summary>
        internal bool IsSetCredentialProviderArn() => this.CredentialProviderArn != null;

        /// <summary>
        /// Gets and sets the property CustomParameters. 
        /// <para>
        /// Extra parameters to include in the request to the authorization server, for vendor
        /// extensions. Added to the standard OAuth parameters; they never override them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 20)]
        public Dictionary<string, string> CustomParameters { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the CustomParameters property is set.
        /// </summary>
        internal bool IsSetCustomParameters() => this.CustomParameters != null && (this.CustomParameters.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CustomState. 
        /// <para>
        /// An opaque string of your own that is sent back to your session-binding URL unchanged.
        /// Use it to tie the response to the request you issued, so your handler can reject a
        /// response it did not initiate.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 2048)]
        public string CustomState { get; set; }

        /// <summary>
        /// Checks to see if the CustomState property is set.
        /// </summary>
        internal bool IsSetCustomState() => this.CustomState != null;

        /// <summary>
        /// Gets and sets the property Resources. 
        /// <para>
        /// Resource indicators (RFC 8707) naming the APIs this token is for. Omit unless the
        /// authorization server requires them.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 10)]
        public List<string> Resources { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Resources property is set.
        /// </summary>
        internal bool IsSetResources() => this.Resources != null && (this.Resources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Scopes. 
        /// <para>
        /// The OAuth scopes to request from the authorization server.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 20)]
        public List<string> Scopes { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Scopes property is set.
        /// </summary>
        internal bool IsSetScopes() => this.Scopes != null && (this.Scopes.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property SessionBindingUrl. 
        /// <para>
        /// The URL the end user's browser is returned to once they have responded to the consent
        /// prompt. Must match one of the session-binding URLs allowed on the provider.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 2048)]
        public string SessionBindingUrl { get; set; }

        /// <summary>
        /// Checks to see if the SessionBindingUrl property is set.
        /// </summary>
        internal bool IsSetSessionBindingUrl() => this.SessionBindingUrl != null;
    }
}
