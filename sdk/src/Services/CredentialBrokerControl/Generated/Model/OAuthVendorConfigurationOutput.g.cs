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
    /// A provider's vendor configuration as stored. The member that is set matches the provider's
    /// vendor, which is fixed at creation. Each member reports the OAuth endpoints the service
    /// resolved, and reports client secrets as Secrets Manager ARNs rather than values.
    /// </summary>
    public partial class OAuthVendorConfigurationOutput
    {
        /// <summary>
        /// Gets and sets the property AtlassianConfiguration. 
        /// <para>
        /// Configuration of an Atlassian provider.
        /// </para>
        /// </summary>
        public AtlassianOAuthConfigurationOutput AtlassianConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the AtlassianConfiguration property is set.
        /// </summary>
        internal bool IsSetAtlassianConfiguration() => this.AtlassianConfiguration != null;

        /// <summary>
        /// Gets and sets the property CognitoConfiguration. 
        /// <para>
        /// Configuration of an Amazon Cognito provider.
        /// </para>
        /// </summary>
        public CognitoOAuthConfigurationOutput CognitoConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CognitoConfiguration property is set.
        /// </summary>
        internal bool IsSetCognitoConfiguration() => this.CognitoConfiguration != null;

        /// <summary>
        /// Gets and sets the property CustomConfiguration. 
        /// <para>
        /// Configuration of a provider for any other OAuth authorization server.
        /// </para>
        /// </summary>
        public CustomOAuthConfigurationOutput CustomConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the CustomConfiguration property is set.
        /// </summary>
        internal bool IsSetCustomConfiguration() => this.CustomConfiguration != null;

        /// <summary>
        /// Gets and sets the property GithubConfiguration. 
        /// <para>
        /// Configuration of a GitHub provider.
        /// </para>
        /// </summary>
        public GithubOAuthConfigurationOutput GithubConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the GithubConfiguration property is set.
        /// </summary>
        internal bool IsSetGithubConfiguration() => this.GithubConfiguration != null;

        /// <summary>
        /// Gets and sets the property GoogleConfiguration. 
        /// <para>
        /// Configuration of a Google provider.
        /// </para>
        /// </summary>
        public GoogleOAuthConfigurationOutput GoogleConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the GoogleConfiguration property is set.
        /// </summary>
        internal bool IsSetGoogleConfiguration() => this.GoogleConfiguration != null;

        /// <summary>
        /// Gets and sets the property LinkedinConfiguration. 
        /// <para>
        /// Configuration of a LinkedIn provider.
        /// </para>
        /// </summary>
        public LinkedinOAuthConfigurationOutput LinkedinConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the LinkedinConfiguration property is set.
        /// </summary>
        internal bool IsSetLinkedinConfiguration() => this.LinkedinConfiguration != null;

        /// <summary>
        /// Gets and sets the property MicrosoftConfiguration. 
        /// <para>
        /// Configuration of a Microsoft Entra ID provider.
        /// </para>
        /// </summary>
        public MicrosoftOAuthConfigurationOutput MicrosoftConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the MicrosoftConfiguration property is set.
        /// </summary>
        internal bool IsSetMicrosoftConfiguration() => this.MicrosoftConfiguration != null;

        /// <summary>
        /// Gets and sets the property OktaConfiguration. 
        /// <para>
        /// Configuration of an Okta provider.
        /// </para>
        /// </summary>
        public OktaOAuthConfigurationOutput OktaConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the OktaConfiguration property is set.
        /// </summary>
        internal bool IsSetOktaConfiguration() => this.OktaConfiguration != null;

        /// <summary>
        /// Gets and sets the property SalesforceConfiguration. 
        /// <para>
        /// Configuration of a Salesforce provider.
        /// </para>
        /// </summary>
        public SalesforceOAuthConfigurationOutput SalesforceConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SalesforceConfiguration property is set.
        /// </summary>
        internal bool IsSetSalesforceConfiguration() => this.SalesforceConfiguration != null;

        /// <summary>
        /// Gets and sets the property SlackConfiguration. 
        /// <para>
        /// Configuration of a Slack provider.
        /// </para>
        /// </summary>
        public SlackOAuthConfigurationOutput SlackConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SlackConfiguration property is set.
        /// </summary>
        internal bool IsSetSlackConfiguration() => this.SlackConfiguration != null;
    }
}
