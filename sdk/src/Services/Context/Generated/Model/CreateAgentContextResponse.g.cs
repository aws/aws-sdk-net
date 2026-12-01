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

namespace Amazon.Context.Model
{
    /// <summary>
    /// This is the response object from the CreateAgentContext operation.
    /// </summary>
    public partial class CreateAgentContextResponse : AmazonWebServiceResponse
    {
        /// <summary>
        /// Gets and sets the property Arn. 
        /// <para>
        /// The ARN of the agent context, in the form <c>arn:&lt;partition&gt;:context:&lt;region&gt;:&lt;account-id&gt;:agent-context/&lt;id&gt;</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string Arn { get; set; }

        /// <summary>
        /// Checks to see if the Arn property is set.
        /// </summary>
        internal bool IsSetArn() => this.Arn != null;

        /// <summary>
        /// Gets and sets the property ConnectionMappings. 
        /// <para>
        /// The agent context's connection mappings.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 20)]
        public List<ConnectionMapping> ConnectionMappings { get; set; } = AWSConfigs.InitializeCollections ? new List<ConnectionMapping>() : null;

        /// <summary>
        /// Checks to see if the ConnectionMappings property is set.
        /// </summary>
        internal bool IsSetConnectionMappings() => this.ConnectionMappings != null && (this.ConnectionMappings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CreatedAt. 
        /// <para>
        /// The date and time when the agent context was created.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// A human-readable description, if one was set.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EncryptionConfig. 
        /// <para>
        /// The agent context's encryption settings.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public EncryptionConfig EncryptionConfig { get; set; }

        /// <summary>
        /// Checks to see if the EncryptionConfig property is set.
        /// </summary>
        internal bool IsSetEncryptionConfig() => this.EncryptionConfig != null;

        /// <summary>
        /// Gets and sets the property EntityResolutionConfig. 
        /// <para>
        /// The agent context's entity resolution settings. Populated on every response path that
        /// returns the resource.
        /// </para>
        /// </summary>
        public EntityResolutionConfig EntityResolutionConfig { get; set; }

        /// <summary>
        /// Checks to see if the EntityResolutionConfig property is set.
        /// </summary>
        internal bool IsSetEntityResolutionConfig() => this.EntityResolutionConfig != null;

        /// <summary>
        /// Gets and sets the property Id. 
        /// <para>
        /// The agent context's opaque ID.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string Id { get; set; }

        /// <summary>
        /// Checks to see if the Id property is set.
        /// </summary>
        internal bool IsSetId() => this.Id != null;

        /// <summary>
        /// Gets and sets the property McpServerUrl. 
        /// <para>
        /// The Model Context Protocol (MCP) server URL to give your employees while workforce
        /// sign-in is <c>ENABLED</c>. The URL is the agent context's MCP endpoint, with <c>workforceSignInConfig.signInUrl</c>
        /// as its <c>login_hint</c> query parameter and the ID that AWS Context assigns to that
        /// sign-in URL as its <c>tenantId</c> query parameter. Absent while workforce sign-in
        /// is <c>DISABLED</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 4096)]
        public string McpServerUrl { get; set; }

        /// <summary>
        /// Checks to see if the McpServerUrl property is set.
        /// </summary>
        internal bool IsSetMcpServerUrl() => this.McpServerUrl != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The name of the agent context. If you didn't specify a name when you created it, the
        /// name is <c>default</c>.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Status. 
        /// <para>
        /// The agent context's lifecycle status.
        /// </para>
        ///  
        /// <para>
        /// Valid values:
        /// </para>
        ///  <ul> <li> 
        /// <para>
        ///  <c>CREATING</c> - The agent context is being created.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>ACTIVE</c> - The agent context is ready to use.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>UPDATING</c> - The agent context is being updated.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>DELETING</c> - The agent context is being deleted.
        /// </para>
        ///  </li> <li> 
        /// <para>
        ///  <c>FAILED</c> - The agent context failed.
        /// </para>
        ///  </li> </ul>
        /// </summary>
        [AWSProperty(Required = true)]
        public AgentContextStatus Status { get; set; }

        /// <summary>
        /// Checks to see if the Status property is set.
        /// </summary>
        internal bool IsSetStatus() => this.Status != null;

        /// <summary>
        /// Gets and sets the property TraceAnalysisConfig. 
        /// <para>
        /// The agent context's trace analysis settings.
        /// </para>
        /// </summary>
        public TraceAnalysisConfig TraceAnalysisConfig { get; set; }

        /// <summary>
        /// Checks to see if the TraceAnalysisConfig property is set.
        /// </summary>
        internal bool IsSetTraceAnalysisConfig() => this.TraceAnalysisConfig != null;

        /// <summary>
        /// Gets and sets the property TrustedIdentitySources. 
        /// <para>
        /// Identity sources this agent context trusts in addition to its owner's account. Absent
        /// or empty: only the owner's account is trusted.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 100)]
        public List<TrustedIdentitySource> TrustedIdentitySources { get; set; } = AWSConfigs.InitializeCollections ? new List<TrustedIdentitySource>() : null;

        /// <summary>
        /// Checks to see if the TrustedIdentitySources property is set.
        /// </summary>
        internal bool IsSetTrustedIdentitySources() => this.TrustedIdentitySources != null && (this.TrustedIdentitySources.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property UpdatedAt. 
        /// <para>
        /// When the resource last changed. Equal to <c>createdAt</c> until the first update.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Checks to see if the UpdatedAt property is set.
        /// </summary>
        internal bool IsSetUpdatedAt() => this.UpdatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property WorkforceSignInConfig. 
        /// <para>
        /// How your employees sign in to this agent context's MCP server through your identity
        /// provider (workforce sign-in). <c>status</c> reads ENABLED while a sign-in URL is stored,
        /// DISABLED otherwise.
        /// </para>
        /// </summary>
        public WorkforceSignInConfig WorkforceSignInConfig { get; set; }

        /// <summary>
        /// Checks to see if the WorkforceSignInConfig property is set.
        /// </summary>
        internal bool IsSetWorkforceSignInConfig() => this.WorkforceSignInConfig != null;
    }
}
