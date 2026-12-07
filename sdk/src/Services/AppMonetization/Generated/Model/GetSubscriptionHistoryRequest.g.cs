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

namespace Amazon.AppMonetization.Model
{
    /// <summary>
    /// Container for the parameters to the GetSubscriptionHistory operation. Returns the
    /// historical subscription records for a user. We recommend using pagination to ensure
    /// that the operation returns quickly and successfully.
    /// </summary>
    public partial class GetSubscriptionHistoryRequest : AmazonAppMonetizationRequest
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property EffectiveAfter. Returns records whose effectiveDate is
        /// at or after this instant (inclusive).
        /// </summary>
        public DateTime? EffectiveAfter { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveAfter property is set.
        /// </summary>
        internal bool IsSetEffectiveAfter() => this.EffectiveAfter.HasValue;

        /// <summary>
        /// Gets and sets the property EffectiveBefore. Returns records whose effectiveDate is
        /// before this instant (exclusive).
        /// </summary>
        public DateTime? EffectiveBefore { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveBefore property is set.
        /// </summary>
        internal bool IsSetEffectiveBefore() => this.EffectiveBefore.HasValue;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of items to return in a
        /// single page.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. An opaque pagination token. Pass the value returned
        /// in a response back on the next request to retrieve the following page; absent when
        /// there are no more results.
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Scope. Required. The environment: live or sandbox.
        /// </summary>
        [AWSProperty(Required = true)]
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property UserId. An opaque identifier that you assign to an end
        /// user. Do not include personally identifiable or otherwise sensitive data in this value.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
