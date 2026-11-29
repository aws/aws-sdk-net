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

namespace Amazon.WorkSpaces.Model
{
    /// <summary>
    /// Describes an agentic connector: a Model Context Protocol (MCP) server whose tools
    /// the agent on a WorkSpace can use.
    /// </summary>
    public partial class AgenticConnector
    {
        /// <summary>
        /// Gets and sets the property ActivationStatus. 
        /// <para>
        /// The activation status of the connector for your account:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>ACTIVATED</c> – You activated the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEACTIVATED</c> – You deactivated the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING</c> – The service is activating the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>PENDING_DELETE</c> – The service is deactivating the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVATION_ERROR</c> – The service couldn't activate the connector.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DEACTIVATION_ERROR</c> – The service couldn't deactivate the connector.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorActivationStatus ActivationStatus { get; set; }

        /// <summary>
        /// Checks to see if the ActivationStatus property is set.
        /// </summary>
        internal bool IsSetActivationStatus() => this.ActivationStatus != null;

        /// <summary>
        /// Gets and sets the property AllowedTools. 
        /// <para>
        /// The connector tools the agent can use. If absent, all tools not in <c>BlockedTools</c>
        /// are allowed.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<string> AllowedTools { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the AllowedTools property is set.
        /// </summary>
        internal bool IsSetAllowedTools() => this.AllowedTools != null && (this.AllowedTools.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property ApiKeySecretArn. 
        /// <para>
        /// The Amazon Resource Name (ARN) of the Amazon Web Services Secrets Manager secret that
        /// holds the API key, when <c>AuthType</c> is <c>API_KEY</c>. This field is absent when
        /// <c>AuthType</c> isn't <c>API_KEY</c>.
        /// </para>
        /// </summary>
        public string ApiKeySecretArn { get; set; }

        /// <summary>
        /// Checks to see if the ApiKeySecretArn property is set.
        /// </summary>
        internal bool IsSetApiKeySecretArn() => this.ApiKeySecretArn != null;

        /// <summary>
        /// Gets and sets the property Args. 
        /// <para>
        /// The arguments passed to a local connector's command.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 50)]
        public List<string> Args { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the Args property is set.
        /// </summary>
        internal bool IsSetArgs() => this.Args != null && (this.Args.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property AuthType. 
        /// <para>
        /// How the connector authenticates:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>OAUTH</c> – The connector uses OAuth.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>API_KEY</c> – The connector uses an API key.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>NONE</c> – The connector doesn't require authentication.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorAuthType AuthType { get; set; }

        /// <summary>
        /// Checks to see if the AuthType property is set.
        /// </summary>
        internal bool IsSetAuthType() => this.AuthType != null;

        /// <summary>
        /// Gets and sets the property BlockedTools. 
        /// <para>
        /// The connector tools the agent can't use.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 100)]
        public List<string> BlockedTools { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the BlockedTools property is set.
        /// </summary>
        internal bool IsSetBlockedTools() => this.BlockedTools != null && (this.BlockedTools.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Command. 
        /// <para>
        /// The command that starts a local connector's server.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Command { get; set; }

        /// <summary>
        /// Checks to see if the Command property is set.
        /// </summary>
        internal bool IsSetCommand() => this.Command != null;

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The creation time of the connector. You might not see this field for every connector.
        /// </para>
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// The description of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 255)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The identifier of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 10, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the connector.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property OAuthConfig. 
        /// <para>
        /// The OAuth settings, when <c>AuthType</c> is <c>OAUTH</c>.
        /// </para>
        /// </summary>
        public AgenticConnectorOAuthConfig OAuthConfig { get; set; }

        /// <summary>
        /// Checks to see if the OAuthConfig property is set.
        /// </summary>
        internal bool IsSetOAuthConfig() => this.OAuthConfig != null;

        /// <summary>
        /// Gets and sets the property ServerType. 
        /// <para>
        /// Where the connector's server runs:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>HOSTED</c> – The server is accessed through a URL.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>LOCAL</c> – The server runs on the WorkSpace.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgenticConnectorServerType ServerType { get; set; }

        /// <summary>
        /// Checks to see if the ServerType property is set.
        /// </summary>
        internal bool IsSetServerType() => this.ServerType != null;

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// The time when the connector's activation status last changed for your account. Your
        /// account doesn't see this field for a connector it has never activated.
        /// </para>
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Url. 
        /// <para>
        /// The URL of a hosted connector's server.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 2048)]
        public string Url { get; set; }

        /// <summary>
        /// Checks to see if the Url property is set.
        /// </summary>
        internal bool IsSetUrl() => this.Url != null;
    }
}
