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

namespace Amazon.KiroAdmin.Model
{
    /// <summary>
    /// Container for the parameters to the ListUsageLimits operation. Lists the credit usage
    /// limits set for the credit pool, its groups, and its users. Each limit is the one currently
    /// in effect for its scope.
    /// </summary>
    public partial class ListUsageLimitsRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of results to return in
        /// one response. The response can contain fewer results even when more are available;
        /// use `nextToken` to get them.
        /// </summary>
        [AWSProperty(Min = 1, Max = 1000)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. The token for the next page of results, from
        /// the `nextToken` of a previous response. Use the same filter values as the request
        /// that returned the token.
        /// </summary>
        [AWSProperty(Min = 1, Max = 2048)]
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property ResourceType. Return only limits on this resource. If you
        /// don't specify a resource type, the response includes limits on every resource.
        /// </summary>
        public ResourceType ResourceType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceType property is set.
        /// </summary>
        internal bool IsSetResourceType() => this.ResourceType != null;

        /// <summary>
        /// Gets and sets the property Scope. Return only limits set at this scope. If you don't
        /// specify a scope, the response includes limits at every scope.
        /// </summary>
        public UsageLimitScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property ScopeId. Return only the limit for this ID: your AWS account
        /// ID for `POOL`, the group ID for `GROUP`, or the user ID for `USER`. Use with `scope`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 128)]
        public string ScopeId { get; set; }

        /// <summary>
        /// Checks to see if the ScopeId property is set.
        /// </summary>
        internal bool IsSetScopeId() => this.ScopeId != null;
    }
}
