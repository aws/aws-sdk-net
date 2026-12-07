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
    /// Container for the parameters to the UpdateAgentContext operation. Updates an agent
    /// context's configuration.
    /// </summary>
    public partial class UpdateAgentContextRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property AgentContextId. 
        /// <para>
        /// The agent context to update, by its ID or ARN.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 180)]
        public string AgentContextId { get; set; }

        /// <summary>
        /// Checks to see if the AgentContextId property is set.
        /// </summary>
        internal bool IsSetAgentContextId() => this.AgentContextId != null;

        /// <summary>
        /// Gets and sets the property ConnectionMappings. 
        /// <para>
        /// The connection mappings for this agent context, 0–20 entries. If you provide a list,
        /// it replaces the stored set: AWS Context removes entries that are not in the list,
        /// adds new entries, and overwrites retained entries with exactly the values that you
        /// provide, without merging fields. An empty list removes all connection links. If you
        /// omit this member, the existing links are unchanged.
        /// </para>
        ///  
        /// <para>
        /// Each newly referenced connection must exist, be owned by your account, and be <c>ACTIVE</c>.
        /// Order is significant. When several connections reach the same AWS Glue Data Catalog
        /// table, AWS Context tries the connection mapped first, with its own access, and then
        /// the next.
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
        /// Gets and sets the property Description. 
        /// <para>
        /// The new description. Absent leaves the description unchanged. An empty string removes
        /// it.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 0, Max = 1024)]
        public string Description { get; set; }

        /// <summary>
        /// Checks to see if the Description property is set.
        /// </summary>
        internal bool IsSetDescription() => this.Description != null;

        /// <summary>
        /// Gets and sets the property EntityResolutionConfig. 
        /// <para>
        /// Merged into the agent context's entity resolution settings: an absent member leaves
        /// its stored value unchanged.
        /// </para>
        /// </summary>
        public EntityResolutionConfig EntityResolutionConfig { get; set; }

        /// <summary>
        /// Checks to see if the EntityResolutionConfig property is set.
        /// </summary>
        internal bool IsSetEntityResolutionConfig() => this.EntityResolutionConfig != null;

        /// <summary>
        /// Gets and sets the property Name. 
        /// <para>
        /// The new name. If you omit it, the name is unchanged.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property TraceAnalysisConfig. 
        /// <para>
        /// Merged into the agent context's trace analysis settings: an absent member leaves its
        /// stored value unchanged. <c>status</c> ENABLED requires a role, supplied here or already
        /// on the agent context. A role supplied without <c>status</c> requires the agent context's
        /// <c>status</c> to read ENABLED.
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
        /// Identity sources to trust in addition to your account. A present list replaces the
        /// stored list, <c>[]</c> clears it so only your account is trusted, and an absent field
        /// leaves it unchanged. Order is not significant: a list with the stored entries in another
        /// order changes nothing. A change takes effect within about a minute.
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
        /// Gets and sets the property WorkforceSignInConfig. 
        /// <para>
        /// Merged into the agent context's workforce sign-in settings: an absent member leaves
        /// its stored value unchanged. <c>signInUrl</c> replaces the stored URL and reads ENABLED.
        /// <c>status</c> DISABLED removes the stored URL. <c>status</c> ENABLED requires a URL,
        /// supplied here or already on the agent context.
        /// </para>
        /// </summary>
        public WorkforceSignInConfig WorkforceSignInConfig { get; set; }

        /// <summary>
        /// Checks to see if the WorkforceSignInConfig property is set.
        /// </summary>
        internal bool IsSetWorkforceSignInConfig() => this.WorkforceSignInConfig != null;
    }
}
