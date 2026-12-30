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

namespace Amazon.BedrockAgentCoreControl.Model
{
    /// <summary>
    /// The configuration for a Model Context Protocol (MCP) gateway. This structure defines
    /// how the gateway implements the MCP protocol.
    /// </summary>
    public partial class MCPGatewayConfiguration
    {
        /// <summary>
        /// Gets and sets the property DisableMcpListToolsPagination. 
        /// <para>
        /// Specifies whether the gateway disables pagination for the Model Context Protocol (MCP)
        /// <c>tools/list</c> operation. When set to <c>true</c>, the gateway returns the complete
        /// list of tools (up to 200) in a single response without a pagination cursor. When set
        /// to <c>false</c> or omitted, the gateway returns tools in paginated responses. To set
        /// this value to <c>true</c>, the account must be allowlisted. The <c>tools/list</c>
        /// request with pagination disabled fails if the gateway has more than 200 tools. For
        /// information about changing this value on an existing gateway, see <a href="https://docs.aws.amazon.com/bedrock-agentcore-control/latest/APIReference/API_UpdateGateway.html">UpdateGateway</a>.
        /// </para>
        /// </summary>
        public bool? DisableMcpListToolsPagination { get; set; }

        /// <summary>
        /// Checks to see if the DisableMcpListToolsPagination property is set.
        /// </summary>
        internal bool IsSetDisableMcpListToolsPagination() => this.DisableMcpListToolsPagination.HasValue;

        /// <summary>
        /// Gets and sets the property Instructions. 
        /// <para>
        /// The instructions for using the Model Context Protocol gateway. These instructions
        /// provide guidance on how to interact with the gateway.
        /// </para>
        /// </summary>
        [AWSProperty(Sensitive = true, Min = 1, Max = 2048)]
        public string Instructions { get; set; }

        /// <summary>
        /// Checks to see if the Instructions property is set.
        /// </summary>
        internal bool IsSetInstructions() => this.Instructions != null;

        /// <summary>
        /// Gets and sets the property ListingFailureMode. 
        /// <para>
        /// Specifies what the gateway does when an MCP server target that lists its capabilities
        /// dynamically fails during a Model Context Protocol (MCP) list operation (<c>tools/list</c>,
        /// <c>prompts/list</c>, <c>resources/list</c>, or <c>resources/templates/list</c>). The
        /// setting applies to all such targets on the gateway. If you don't specify a value,
        /// the gateway uses <c>FAIL_FAST</c>.
        /// </para>
        /// </summary>
        public ListingFailureMode ListingFailureMode { get; set; }

        /// <summary>
        /// Checks to see if the ListingFailureMode property is set.
        /// </summary>
        internal bool IsSetListingFailureMode() => this.ListingFailureMode != null;

        /// <summary>
        /// Gets and sets the property SearchType. 
        /// <para>
        /// The search type for the Model Context Protocol gateway. This field specifies how the
        /// gateway handles search operations.
        /// </para>
        /// </summary>
        public SearchType SearchType { get; set; }

        /// <summary>
        /// Checks to see if the SearchType property is set.
        /// </summary>
        internal bool IsSetSearchType() => this.SearchType != null;

        /// <summary>
        /// Gets and sets the property SessionConfiguration. 
        /// <para>
        /// The session configuration for the MCP gateway. This configuration controls session
        /// behavior, including session timeout settings.
        /// </para>
        /// </summary>
        public SessionConfiguration SessionConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the SessionConfiguration property is set.
        /// </summary>
        internal bool IsSetSessionConfiguration() => this.SessionConfiguration != null;

        /// <summary>
        /// Gets and sets the property StreamingConfiguration. 
        /// <para>
        /// The streaming configuration for the MCP gateway. This configuration controls whether
        /// response streaming is enabled for the gateway.
        /// </para>
        /// </summary>
        public StreamingConfiguration StreamingConfiguration { get; set; }

        /// <summary>
        /// Checks to see if the StreamingConfiguration property is set.
        /// </summary>
        internal bool IsSetStreamingConfiguration() => this.StreamingConfiguration != null;

        /// <summary>
        /// Gets and sets the property SupportedVersions. 
        /// <para>
        /// The supported versions of the Model Context Protocol. This field specifies which versions
        /// of the protocol the gateway can use.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        public List<string> SupportedVersions { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the SupportedVersions property is set.
        /// </summary>
        internal bool IsSetSupportedVersions() => this.SupportedVersions != null && (this.SupportedVersions.Count > 0 || !AWSConfigs.InitializeCollections);
    }
}
