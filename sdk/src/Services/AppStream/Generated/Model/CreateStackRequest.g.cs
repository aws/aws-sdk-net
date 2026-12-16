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

namespace Amazon.AppStream.Model
{
    /// <summary>
    /// Container for the parameters to the CreateStack operation. Creates a stack to start
    /// streaming applications to users. A stack consists of an associated fleet, user access
    /// policies, and storage configurations.
    /// </summary>
    public partial class CreateStackRequest : AmazonAppStreamRequest
    {
        /// <summary>
        /// Gets and sets the property AccessEndpoints. 
        /// <para>
        /// The list of interface VPC endpoint (interface endpoint) objects. Users of the stack
        /// can connect to WorkSpaces Applications only through the specified endpoints.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 4)]
        public List<AccessEndpoint> AccessEndpoints { get; set; } = AWSConfigs.InitializeCollections ? new List<AccessEndpoint>() : null;

        /// <summary>
        /// Checks to see if the AccessEndpoints property is set.
        /// </summary>
        internal bool IsSetAccessEndpoints() => this.AccessEndpoints != null && (this.AccessEndpoints.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AgentAccessConfig. 
        /// <para>
        /// The configuration for agent access on the stack. If specified, agent access is enabled
        /// for the stack.
        /// </para>
        /// </summary>
        public AgentAccessConfig AgentAccessConfig { get; set; }

        /// <summary>
        /// Checks to see if the AgentAccessConfig property is set.
        /// </summary>
        internal bool IsSetAgentAccessConfig() => this.AgentAccessConfig != null;

        /// <summary>
        /// Gets and sets the property ApplicationSettings. 
        /// <para>
        /// The persistent application settings for users of a stack. When these settings are
        /// enabled, changes that users make to applications and Windows settings are automatically
        /// saved after each session and applied to the next session.
        /// </para>
        /// </summary>
        public ApplicationSettings ApplicationSettings { get; set; }

        /// <summary>
        /// Checks to see if the ApplicationSettings property is set.
        /// </summary>
        internal bool IsSetApplicationSettings() => this.ApplicationSettings != null;

        /// <summary>
        /// Gets and sets the property ContentRedirection. 
        /// <para>
        /// Configuration for bidirectional URL redirection between the streaming session and
        /// the local client. Use HostToClient to redirect URLs from the remote desktop to the
        /// local browser.
        /// </para>
        /// </summary>
        public ContentRedirection ContentRedirection { get; set; }

        /// <summary>
        /// Checks to see if the ContentRedirection property is set.
        /// </summary>
        internal bool IsSetContentRedirection() => this.ContentRedirection != null;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description to display.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 256)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property DisplayName. 
        /// <para>
        /// The stack name to display.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public string DisplayName { get; set; }

        /// <summary>
        /// Checks to see if the DisplayName property is set.
        /// </summary>
        internal bool IsSetDisplayName() => this.DisplayName != null;

        /// <summary>
        /// Gets and sets the property EmbedHostDomains. 
        /// <para>
        /// The domains where WorkSpaces Applications streaming sessions can be embedded in an
        /// iframe. You must approve the domains that you want to host embedded WorkSpaces Applications
        /// streaming sessions. 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 3000)]
        public List<string> EmbedHostDomains { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the EmbedHostDomains property is set.
        /// </summary>
        internal bool IsSetEmbedHostDomains() => this.EmbedHostDomains != null && (this.EmbedHostDomains.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property FeedbackURL. 
        /// <para>
        /// The URL that users are redirected to after they click the Send Feedback link. If no
        /// URL is specified, no Send Feedback link is displayed.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000)]
        public string FeedbackURL { get; set; }

        /// <summary>
        /// Checks to see if the FeedbackURL property is set.
        /// </summary>
        internal bool IsSetFeedbackURL() => this.FeedbackURL != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the stack.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property NetworkOptimizerConfiguration. 
        /// <para>
        /// The network optimization configuration for the stack. If you omit this parameter,
        /// the AWS default applies. The AWS default is currently disabled.
        /// </para>
        /// </summary>
        public NetworkOptimizerConfiguration NetworkOptimizerConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the NetworkOptimizerConfiguration property is set.
        /// </summary>
        internal bool IsSetNetworkOptimizerConfiguration() => this.NetworkOptimizerConfiguration != null;

        /// <summary>
        /// Gets and sets the property RedirectURL. 
        /// <para>
        /// The URL that users are redirected to after their streaming session ends.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1000)]
        public string RedirectURL { get; set; }

        /// <summary>
        /// Checks to see if the RedirectURL property is set.
        /// </summary>
        internal bool IsSetRedirectURL() => this.RedirectURL != null;

        /// <summary>
        /// Gets and sets the property StorageConnectorAuthentication. 
        /// <para>
        /// Specifies whether users' cloud storage authentication persists across streaming sessions.
        /// When you specify FORCE_REAUTHENTICATION, WorkSpaces Applications removes the stored
        /// authentication for the stack's OneDrive and Google Drive connectors when a user's
        /// session ends. The user links their cloud storage again on their next session. The
        /// default is REUSE_CREDENTIALS.
        /// </para>
        /// </summary>
        public StorageConnectorAuthentication StorageConnectorAuthentication { get; set; }

        /// <summary>
        /// Checks to see if the StorageConnectorAuthentication property is set.
        /// </summary>
        internal bool IsSetStorageConnectorAuthentication() => this.StorageConnectorAuthentication != null;

        /// <summary>
        /// Gets and sets the property StorageConnectors. 
        /// <para>
        /// The storage connectors to enable.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<StorageConnector> StorageConnectors { get; set; } = AWSConfigs.InitializeCollections ? new List<StorageConnector>() : null;

        /// <summary>
        /// Checks to see if the StorageConnectors property is set.
        /// </summary>
        internal bool IsSetStorageConnectors() => this.StorageConnectors != null && (this.StorageConnectors.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property StreamingExperienceSettings. 
        /// <para>
        /// The streaming protocol you want your stack to prefer. This can be UDP or TCP. Currently,
        /// UDP is only supported in the Windows native client.
        /// </para>
        /// </summary>
        public StreamingExperienceSettings StreamingExperienceSettings { get; set; }

        /// <summary>
        /// Checks to see if the StreamingExperienceSettings property is set.
        /// </summary>
        internal bool IsSetStreamingExperienceSettings() => this.StreamingExperienceSettings != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// The tags to associate with the stack. A tag is a key-value pair, and the value is
        /// optional. For example, Environment=Test. If you do not specify a value, Environment=.
        /// 
        /// </para>
        ///  
        /// <para>
        /// If you do not specify a value, the value is set to an empty string.
        /// </para>
        ///  
        /// <para>
        /// Generally allowed characters are: letters, numbers, and spaces representable in UTF-8,
        /// and the following special characters: 
        /// </para>
        ///  
        /// <para>
        /// _ . : / = + \ - @
        /// </para>
        ///  
        /// <para>
        /// For more information about tags, see <a href="https://docs.aws.amazon.com/appstream2/latest/developerguide/tagging-basic.html">Tagging
        /// Your Resources</a> in the <i>Amazon WorkSpaces Applications Administration Guide</i>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1, Max = 50)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UserSettings. 
        /// <para>
        /// The actions that are enabled or disabled for users during their streaming sessions.
        /// By default, these actions are enabled. 
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 1)]
        public List<UserSetting> UserSettings { get; set; } = AWSConfigs.InitializeCollections ? new List<UserSetting>() : null;

        /// <summary>
        /// Checks to see if the UserSettings property is set.
        /// </summary>
        internal bool IsSetUserSettings() => this.UserSettings != null && (this.UserSettings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property WebAuthnRedirection. 
        /// <para>
        /// Configuration for WebAuthn redirection between the streaming session and the user's
        /// local device. Use ProcessCompatibilityList to specify which processes can use WebAuthn
        /// redirection on Windows fleets.
        /// </para>
        /// </summary>
        public WebAuthnRedirection WebAuthnRedirection { get; set; }

        /// <summary>
        /// Checks to see if the WebAuthnRedirection property is set.
        /// </summary>
        internal bool IsSetWebAuthnRedirection() => this.WebAuthnRedirection != null;
    }
}
