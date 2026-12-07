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
    /// Container for the parameters to the GetMetricUsage operation. Returns a user's raw
    /// per-metric usage over a caller-supplied window. Usage is aggregated by event time
    /// with each metric's aggregation function: summed or counted, or the largest value for
    /// a MAX metric, in the environment the scope selects (the live app or its sandbox).
    /// It returns usage only: it does not resolve the user's plan, apply quota, or attribute
    /// usage to a plan. Combine it with GetSubscriptionHistory to compute charges for each
    /// plan the user was on, or compare it against a plan's allowance to make an entitlement
    /// decision. Usage is read at hour resolution: startedAt is floored to its hour and endedAt
    /// is rounded up to the next hour boundary, so the window read can be wider than the
    /// requested one. Paginated over the app's metric set: one page of per-metric usage per
    /// call, continued with nextToken. The window is fixed across a pagination sequence.
    /// </summary>
    public partial class GetMetricUsageRequest : AmazonAppMonetizationRequest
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
        /// Gets and sets the property EndedAt. Exclusive end of the reporting window. Must be
        /// after startedAt; the window may span at most 744 hours (31 days, the longest monthly
        /// billing period). Must not be in the future beyond a small clock-skew allowance.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EndedAt { get; set; }

        /// <summary>
        /// Checks to see if the EndedAt property is set.
        /// </summary>
        internal bool IsSetEndedAt() => this.EndedAt.HasValue;

        /// <summary>
        /// Gets and sets the property MaxResults. Maximum number of per-metric usage entries
        /// to return in this page (1-25, default 25).
        /// </summary>
        [AWSProperty(Min = 1, Max = 25)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Checks to see if the MaxResults property is set.
        /// </summary>
        internal bool IsSetMaxResults() => this.MaxResults.HasValue;

        /// <summary>
        /// Gets and sets the property NextToken. Opaque continuation token from a prior response.
        /// The window (startedAt/endedAt) must be unchanged across a pagination sequence.
        /// </summary>
        public string NextToken { get; set; }

        /// <summary>
        /// Checks to see if the NextToken property is set.
        /// </summary>
        internal bool IsSetNextToken() => this.NextToken != null;

        /// <summary>
        /// Gets and sets the property Scope. Required. The environment: live or sandbox. sandbox
        /// reads the app's isolated test environment. Usage is kept separately per environment.
        /// </summary>
        [AWSProperty(Required = true)]
        public RequestScope Scope { get; set; }

        /// <summary>
        /// Checks to see if the Scope property is set.
        /// </summary>
        internal bool IsSetScope() => this.Scope != null;

        /// <summary>
        /// Gets and sets the property StartedAt. Inclusive start of the reporting window (half-open
        /// [startedAt, endedAt)).
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Checks to see if the StartedAt property is set.
        /// </summary>
        internal bool IsSetStartedAt() => this.StartedAt.HasValue;

        /// <summary>
        /// Gets and sets the property UserId. The end user whose usage is read. Do not include
        /// personally identifiable or otherwise sensitive data in this value.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
