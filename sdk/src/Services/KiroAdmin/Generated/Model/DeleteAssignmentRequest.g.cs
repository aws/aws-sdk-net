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
    /// Container for the parameters to the DeleteAssignment operation. Unsubscribes a user
    /// or group from Kiro, or removes them from the credit pool when `subscriptionType` is
    /// `CREDIT_POOL`. Use `deletionMode` to choose whether access ends now or at the end
    /// of the billing period.
    /// </summary>
    public partial class DeleteAssignmentRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property DeletionMode. When access ends. - `IMMEDIATE` - Access
        /// ends now. Billing continues to the end of the billing period. - `END_OF_PERIOD` -
        /// Access and billing both end at the end of the billing period.
        /// </summary>
        public DeletionMode DeletionMode { get; set; }

        /// <summary>
        /// Checks to see if the DeletionMode property is set.
        /// </summary>
        internal bool IsSetDeletionMode() => this.DeletionMode != null;

        /// <summary>
        /// Gets and sets the property DeletionScope. The scope of the request. The default is
        /// `PRINCIPAL`. - `PRINCIPAL` - Deletes the assignment for `principalId`. - `RECONCILE_STALE`
        /// - Removes the IAM Identity Center application assignments of users and groups in the
        /// profile that no longer have a Kiro subscription. Don't specify `principalId` or `principalType`.
        /// </summary>
        public DeletionScope DeletionScope { get; set; }

        /// <summary>
        /// Checks to see if the DeletionScope property is set.
        /// </summary>
        internal bool IsSetDeletionScope() => this.DeletionScope != null;

        /// <summary>
        /// Gets and sets the property PrincipalId. The ID of the user or group. Required unless
        /// `deletionScope` is `RECONCILE_STALE`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string PrincipalId { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalId property is set.
        /// </summary>
        internal bool IsSetPrincipalId() => this.PrincipalId != null;

        /// <summary>
        /// Gets and sets the property PrincipalType. Whether `principalId` is a user or a group.
        /// Required unless `deletionScope` is `RECONCILE_STALE`.
        /// </summary>
        public PrincipalType PrincipalType { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalType property is set.
        /// </summary>
        internal bool IsSetPrincipalType() => this.PrincipalType != null;

        /// <summary>
        /// Gets and sets the property SubscriptionType. The subscription type of the assignment
        /// to delete. Use `CREDIT_POOL` to remove the user or group from the credit pool.
        /// </summary>
        public SubscriptionType SubscriptionType { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionType property is set.
        /// </summary>
        internal bool IsSetSubscriptionType() => this.SubscriptionType != null;
    }
}
