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
    /// Container for the parameters to the CancelSubscription operation. Cancels a user's
    /// subscription at the end of the current billing period.
    /// </summary>
    public partial class CancelSubscriptionRequest : AmazonAppMonetizationRequest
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
        /// Gets and sets the property EffectiveAt. The subscription's current effective time,
        /// as returned by GetSubscription, used as an optimistic-concurrency check. If GetSubscription
        /// returns a pending change, pass `pendingChange.effectiveAt`; otherwise pass `subscription.effectiveAt`.
        /// This value does not choose when the cancellation takes effect: a new cancellation
        /// takes effect at the end of the current billing period, returned as `cancellationEffectiveAt`.
        /// If the subscription's effective time has changed since you read it (for example, because
        /// another plan change was made), the value no longer matches and the request fails with
        /// ConflictException; call GetSubscription again and retry with the new value. If the
        /// subscription is already cancelled or a cancellation is already scheduled, the request
        /// returns its current state and does not compare this value.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EffectiveAt { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveAt property is set.
        /// </summary>
        internal bool IsSetEffectiveAt() => this.EffectiveAt.HasValue;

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
