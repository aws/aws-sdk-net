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
    /// A user or group assigned to a Kiro subscription tier or to the credit pool.
    /// </summary>
    public partial class AssignmentSummary
    {
        /// <summary>
        /// Gets and sets the property CreatedAt. The date and time when the assignment was created.
        /// Absent for credit pool assignments and for subscriptions that have no recorded creation
        /// time.
        /// </summary>
        public DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Checks to see if the CreatedAt property is set.
        /// </summary>
        internal bool IsSetCreatedAt() => this.CreatedAt.HasValue;

        /// <summary>
        /// Gets and sets the property ExpiresAt. The date and time when the subscription ends.
        /// Present only for a cancelled subscription, which is removed after this time. Absent
        /// for active subscriptions and for credit pool assignments.
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Checks to see if the ExpiresAt property is set.
        /// </summary>
        internal bool IsSetExpiresAt() => this.ExpiresAt.HasValue;

        /// <summary>
        /// Gets and sets the property PrincipalId. The ID of the user or group.
        /// </summary>
        [AWSProperty(Required = true, Min = 1, Max = 256)]
        public string PrincipalId { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalId property is set.
        /// </summary>
        internal bool IsSetPrincipalId() => this.PrincipalId != null;

        /// <summary>
        /// Gets and sets the property PrincipalType. Whether `principalId` is a user or a group.
        /// </summary>
        [AWSProperty(Required = true)]
        public PrincipalType PrincipalType { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalType property is set.
        /// </summary>
        internal bool IsSetPrincipalType() => this.PrincipalType != null;

        /// <summary>
        /// Gets and sets the property ScheduledChangeAt. The date and time when the scheduled
        /// tier change takes effect. Present only together with `scheduledSubscriptionType`,
        /// so absent for credit pool assignments.
        /// </summary>
        public DateTime? ScheduledChangeAt { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledChangeAt property is set.
        /// </summary>
        internal bool IsSetScheduledChangeAt() => this.ScheduledChangeAt.HasValue;

        /// <summary>
        /// Gets and sets the property ScheduledSubscriptionType. The subscription tier the user
        /// or group is scheduled to change to, at `scheduledChangeAt`. Absent when no change
        /// is scheduled, when the new tier is not a Kiro subscription tier, and for credit pool
        /// assignments.
        /// </summary>
        public SubscriptionType ScheduledSubscriptionType { get; set; }

        /// <summary>
        /// Checks to see if the ScheduledSubscriptionType property is set.
        /// </summary>
        internal bool IsSetScheduledSubscriptionType() => this.ScheduledSubscriptionType != null;

        /// <summary>
        /// Gets and sets the property SubscriptionType. The subscription tier the user or group
        /// is assigned to, or `CREDIT_POOL`.
        /// </summary>
        [AWSProperty(Required = true)]
        public SubscriptionType SubscriptionType { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionType property is set.
        /// </summary>
        internal bool IsSetSubscriptionType() => this.SubscriptionType != null;
    }
}
