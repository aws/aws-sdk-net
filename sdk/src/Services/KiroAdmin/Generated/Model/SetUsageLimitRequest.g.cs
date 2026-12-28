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
    /// Container for the parameters to the SetUsageLimit operation. Sets or removes a credit
    /// usage limit for the credit pool, a group, or a user.
    /// </summary>
    public partial class SetUsageLimitRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property ClientToken. A unique, case-sensitive identifier that you
        /// provide to ensure the idempotency of the request. If you don't specify one, the AWS
        /// SDK generates one.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string ClientToken { get; set; }

        /// <summary>
        /// Checks to see if the ClientToken property is set.
        /// </summary>
        internal bool IsSetClientToken() => this.ClientToken != null;

        /// <summary>
        /// Gets and sets the property ResourceType. The resource to limit. Use `CREDIT`.
        /// </summary>
        [AWSProperty(Required = true)]
        public ResourceType ResourceType { get; set; }

        /// <summary>
        /// Checks to see if the ResourceType property is set.
        /// </summary>
        internal bool IsSetResourceType() => this.ResourceType != null;

        /// <summary>
        /// Gets and sets the property Scope. What the limit applies to.
        /// </summary>
        [AWSProperty(Required = true)]
        public UsageLimitScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property ScopeId. The ID of what the limit applies to: your AWS
        /// account ID for `POOL`, the group ID for `GROUP`, or the user ID for `USER`.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string ScopeId { get; set; }

        /// <summary>
        /// Checks to see if the ScopeId property is set.
        /// </summary>
        internal bool IsSetScopeId() => this.ScopeId != null;

        /// <summary>
        /// Gets and sets the property UsageLimit. The limit, in credits. If you don't specify
        /// a limit, Kiro removes the existing limit for this scope.
        /// </summary>
        public double? UsageLimit { get; set; }

        /// <summary>
        /// Checks to see if the UsageLimit property is set.
        /// </summary>
        internal bool IsSetUsageLimit() => this.UsageLimit.HasValue;
    }
}
