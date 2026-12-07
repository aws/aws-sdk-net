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
    /// Container for the parameters to the CreateAgentContext operation. Creates an agent
    /// context over one or more connections. Creation is asynchronous. GetAgentContext returns
    /// its status.
    /// </summary>
    public partial class CreateAgentContextRequest : AmazonContextRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. 
        /// <para>
        /// Client idempotency token. The AWS SDKs generate one when it is absent. An identical
        /// request with the same token returns the existing agent context. The same token with
        /// a different request returns ValidationException. <c>trustedIdentitySources</c> with
        /// the same entries in another order is the same request.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property ConnectionMappings. 
        /// <para>
        /// The connection mappings for this agent context, up to 20. CreateAgentContext requires
        /// at least one: an empty list returns <c>ValidationException</c>. Each entry binds a
        /// connection to one or more ontologies, optionally scoped by a data filter, extraction
        /// depth, and path segments. Each referenced connection must exist, be owned by your
        /// account, and be <c>ACTIVE</c>. Order is significant. When several connections reach
        /// the same AWS Glue Data Catalog table, AWS Context tries the connection mapped first,
        /// with its own access, and then the next.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Required = true, Min = 0, Max = 20)]
        public List<ConnectionMapping> ConnectionMappings { get; set; } = AWSConfigs.InitializeCollections ? new List<ConnectionMapping>() : null;

        /// <summary>
        /// Checks to see if the ConnectionMappings property is set.
        /// </summary>
        internal bool IsSetConnectionMappings() => this.ConnectionMappings != null && (this.ConnectionMappings.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property CurationPolicyIds. 
        /// <para>
        /// Curation policies to associate with the new agent context, as IDs or ARNs, instead
        /// of the default curation policies. If you omit it or the list is empty, AWS Context
        /// associates the default curation policies. Each policy must be <c>ACTIVE</c> and owned
        /// by your account, and you need <c>context:AssociateCurationPolicy</c> permission on
        /// each. AWS Context checks both again on a <c>clientToken</c> retry. If a policy doesn't
        /// exist, the request fails with <c>ResourceNotFoundException</c>. If one has been deleted,
        /// it fails with <c>ConflictException</c>. Change the policies later with AssociateCurationPolicy
        /// and DisassociateCurationPolicy.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Min = 0, Max = 10)]
        public List<string> CurationPolicyIds { get; set; } = AWSConfigs.InitializeCollections ? new List<string>() : null;

        /// <summary>
        /// Checks to see if the CurationPolicyIds property is set.
        /// </summary>
        internal bool IsSetCurationPolicyIds() => this.CurationPolicyIds != null && (this.CurationPolicyIds.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property Description. 
        /// <para>
        /// Optional human-readable description of the agent context. An empty string is the same
        /// as none.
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
        /// Optional entity resolution settings. When the config or its <c>status</c> is absent,
        /// <c>status</c> reads ENABLED. You can change it with UpdateAgentContext.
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
        /// Optional. The name of the agent context. If you omit it, the name is <c>default</c>.
        /// You can change it later with UpdateAgentContext.
        /// </para>
        /// </summary>
        [AWSProperty(Min = 3, Max = 63)]
        public string Name { get; set; }

        /// <summary>
        /// Checks to see if the Name property is set.
        /// </summary>
        internal bool IsSetName() => this.Name != null;

        /// <summary>
        /// Gets and sets the property Tags. 
        /// <para>
        /// Tags to add to the agent context when you create it: up to 200 in the request, of
        /// which at most 50 can be user tags. Keys can't start with <c>aws:</c>. To add tags,
        /// you also need <c>context:TagResource</c> permission on the new agent context. If you
        /// specify more than 50 user tags, the request fails with <c>ServiceQuotaExceededException</c>,
        /// as on TagResource. If an AWS Organizations tag policy refuses a tag, the request fails
        /// with <c>ValidationException</c>.
        /// </para>
        /// <para />
        /// Starting with version 4 of the SDK this property will default to null. If no data
        /// for this property is returned from the service the property will also be null. This
        /// was changed to improve performance and allow the SDK and caller to distinguish between
        /// a property not set or a property being empty to clear out a value. To retain the previous
        /// SDK behavior set the AWSConfigs.InitializeCollections static property to true.
        /// </summary>
        [AWSProperty(Max = 200)]
        public Dictionary<string, string> Tags { get; set; } = AWSConfigs.InitializeCollections ? new Dictionary<string, string>() : null;

        /// <summary>
        /// Checks to see if the Tags property is set.
        /// </summary>
        internal bool IsSetTags() => this.Tags != null && (this.Tags.Count > 0 || !AWSConfigs.InitializeCollections);

        /// <summary>
        /// Gets and sets the property TraceAnalysisConfig. 
        /// <para>
        /// The agent context's trace analysis settings. Optional. You can change it with UpdateAgentContext.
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
        /// Optional identity sources to trust in addition to your account. At most 100 unique
        /// entries, each with exactly one member. Order is not significant. An empty list and
        /// an absent member are the same value: only your account is trusted. You can change
        /// it with UpdateAgentContext.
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
        /// Optional workforce sign-in settings. A config with <c>signInUrl</c> turns sign-in
        /// on (<c>status</c> defaults to ENABLED). <c>status</c> ENABLED without <c>signInUrl</c>
        /// is a ValidationException. You can change it with UpdateAgentContext.
        /// </para>
        /// </summary>
        public WorkforceSignInConfig WorkforceSignInConfig { get; set; }

        /// <summary>
        /// Checks to see if the WorkforceSignInConfig property is set.
        /// </summary>
        internal bool IsSetWorkforceSignInConfig() => this.WorkforceSignInConfig != null;
    }
}
