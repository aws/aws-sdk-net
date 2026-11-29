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
    /// A summary of a user's subscription to a plan for an app, read from the user's latest
    /// subscription record. While a change is scheduled, planId, effectiveAt and billingCycle
    /// describe the scheduled change. Call GetSubscription for the subscription in effect.
    /// </summary>
    public partial class SubscriptionSummary
    {
        /// <summary>
        /// Gets and sets the property AppId. The ID of the app that the subscription belongs
        /// to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 64)]
        public string AppId { get; set; }

        /// <summary>
        /// Checks to see if the AppId property is set.
        /// </summary>
        internal bool IsSetAppId() => this.AppId != null;

        /// <summary>
        /// Gets and sets the property BillingAnchorDate. The fixed reference instant the recurring
        /// billing cycle is measured from. It is set when the subscription first takes effect
        /// and stays fixed as periods roll forward, so it is normally an older date than the
        /// current period — not the start of the current period. The resolved current-period
        /// end (`currentPeriodEndsAt`) is available on GetSubscription for a single user; this
        /// summary carries only the anchor.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? BillingAnchorDate { get; set; }

        /// <summary>
        /// Checks to see if the BillingAnchorDate property is set.
        /// </summary>
        internal bool IsSetBillingAnchorDate() => this.BillingAnchorDate.HasValue;

        /// <summary>
        /// Gets and sets the property BillingCycle. The billing cycle of the subscription, such
        /// as monthly or annual.
        /// </summary>
        public BillingCycle BillingCycle { get; set; }

        /// <summary>
        /// Checks to see if the BillingCycle property is set.
        /// </summary>
        internal bool IsSetBillingCycle() => this.BillingCycle != null;

        /// <summary>
        /// Gets and sets the property EffectiveAt. The time when the subscription took effect.
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EffectiveAt { get; set; }

        /// <summary>
        /// Checks to see if the EffectiveAt property is set.
        /// </summary>
        internal bool IsSetEffectiveAt() => this.EffectiveAt.HasValue;

        /// <summary>
        /// Gets and sets the property PlanId. The ID of the plan on the user's latest subscription
        /// record. If a plan change is scheduled, this is the plan the subscription moves to;
        /// if a cancellation is scheduled or has taken effect, it is absent. Call GetSubscription
        /// for the plan in effect.
        /// </summary>
        [AWSProperty(Min = 1, Max = 64)]
        public string PlanId { get; set; }

        /// <summary>
        /// Checks to see if the PlanId property is set.
        /// </summary>
        internal bool IsSetPlanId() => this.PlanId != null;

        /// <summary>
        /// Gets and sets the property UserId. The opaque end-user identifier that the subscription
        /// belongs to.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 128)]
        public string UserId { get; set; }

        /// <summary>
        /// Checks to see if the UserId property is set.
        /// </summary>
        internal bool IsSetUserId() => this.UserId != null;
    }
}
