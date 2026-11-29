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
    /// Identifies the authorization server a credential provider talks to, and carries the
    /// settings that server needs. Set exactly one member; the member you choose fixes the
    /// provider's vendor, which cannot be changed afterwards. Well-known vendors resolve
    /// their own OAuth endpoints, so you supply only client credentials and any tenant-specific
    /// detail. Use <c>customConfiguration</c> for any other OAuth authorization server.
    /// </summary>
    public partial class OAuthVendorConfigurationInput
    {
        /// <summary>
        /// Gets and sets the property AtlassianConfiguration. 
        /// <para>
        /// Configuration for Atlassian.
        /// </para>
        /// </summary>
        public AtlassianOAuthConfigurationInput AtlassianConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AtlassianConfiguration property is set.
        /// </summary>
        internal bool IsSetAtlassianConfiguration() => this.AtlassianConfiguration != null;

        /// <summary>
        /// Gets and sets the property CognitoConfiguration. 
        /// <para>
        /// Configuration for an Amazon Cognito user pool.
        /// </para>
        /// </summary>
        public CognitoOAuthConfigurationInput CognitoConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CognitoConfiguration property is set.
        /// </summary>
        internal bool IsSetCognitoConfiguration() => this.CognitoConfiguration != null;

        /// <summary>
        /// Gets and sets the property CustomConfiguration. 
        /// <para>
        /// Configuration for any other OAuth authorization server, whose endpoints you supply.
        /// </para>
        /// </summary>
        public CustomOAuthConfigurationInput CustomConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CustomConfiguration property is set.
        /// </summary>
        internal bool IsSetCustomConfiguration() => this.CustomConfiguration != null;

        /// <summary>
        /// Gets and sets the property GithubConfiguration. 
        /// <para>
        /// Configuration for GitHub.
        /// </para>
        /// </summary>
        public GithubOAuthConfigurationInput GithubConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the GithubConfiguration property is set.
        /// </summary>
        internal bool IsSetGithubConfiguration() => this.GithubConfiguration != null;

        /// <summary>
        /// Gets and sets the property GoogleConfiguration. 
        /// <para>
        /// Configuration for Google.
        /// </para>
        /// </summary>
        public GoogleOAuthConfigurationInput GoogleConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the GoogleConfiguration property is set.
        /// </summary>
        internal bool IsSetGoogleConfiguration() => this.GoogleConfiguration != null;

        /// <summary>
        /// Gets and sets the property LinkedinConfiguration. 
        /// <para>
        /// Configuration for LinkedIn.
        /// </para>
        /// </summary>
        public LinkedinOAuthConfigurationInput LinkedinConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the LinkedinConfiguration property is set.
        /// </summary>
        internal bool IsSetLinkedinConfiguration() => this.LinkedinConfiguration != null;

        /// <summary>
        /// Gets and sets the property MicrosoftConfiguration. 
        /// <para>
        /// Configuration for Microsoft Entra ID.
        /// </para>
        /// </summary>
        public MicrosoftOAuthConfigurationInput MicrosoftConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MicrosoftConfiguration property is set.
        /// </summary>
        internal bool IsSetMicrosoftConfiguration() => this.MicrosoftConfiguration != null;

        /// <summary>
        /// Gets and sets the property OktaConfiguration. 
        /// <para>
        /// Configuration for Okta.
        /// </para>
        /// </summary>
        public OktaOAuthConfigurationInput OktaConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OktaConfiguration property is set.
        /// </summary>
        internal bool IsSetOktaConfiguration() => this.OktaConfiguration != null;

        /// <summary>
        /// Gets and sets the property SalesforceConfiguration. 
        /// <para>
        /// Configuration for Salesforce.
        /// </para>
        /// </summary>
        public SalesforceOAuthConfigurationInput SalesforceConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SalesforceConfiguration property is set.
        /// </summary>
        internal bool IsSetSalesforceConfiguration() => this.SalesforceConfiguration != null;

        /// <summary>
        /// Gets and sets the property SlackConfiguration. 
        /// <para>
        /// Configuration for Slack.
        /// </para>
        /// </summary>
        public SlackOAuthConfigurationInput SlackConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SlackConfiguration property is set.
        /// </summary>
        internal bool IsSetSlackConfiguration() => this.SlackConfiguration != null;
    }
}
