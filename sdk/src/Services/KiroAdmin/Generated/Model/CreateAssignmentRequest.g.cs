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
    /// Container for the parameters to the CreateAssignment operation. Subscribes a user
    /// or group to a Kiro subscription tier, or adds a user or group to your account's credit
    /// pool. To subscribe a user or group, set `subscriptionType` to a Kiro tier. To add
    /// a user or group to the credit pool, set `subscriptionType` to `CREDIT_POOL`. To create
    /// the credit pool, set `assignmentType` to `CREATE_POOL` and `subscriptionType` to `CREDIT_POOL`,
    /// and omit `principalId` and `principalType`.
    /// </summary>
    public partial class CreateAssignmentRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property AssignmentType. The type of request. The default is `ASSIGN_PRINCIPAL`.
        /// - `ASSIGN_PRINCIPAL` - Subscribes a user or group, or adds them to the credit pool.
        /// - `CREATE_POOL` - Creates the credit pool. Use with `subscriptionType` set to `CREDIT_POOL`,
        /// and don't specify a user or group.
        /// </summary>
        public AssignmentType AssignmentType { get; set; }

        /// <summary>
        /// Checks to see if the AssignmentType property is set.
        /// </summary>
        internal bool IsSetAssignmentType() => this.AssignmentType != null;

        /// <summary>
        /// Gets and sets the property PrincipalId. The ID of the user or group. Required unless
        /// `assignmentType` is `CREATE_POOL`.
        /// </summary>
        [AWSProperty(Min = 1, Max = 256)]
        public string PrincipalId { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalId property is set.
        /// </summary>
        internal bool IsSetPrincipalId() => this.PrincipalId != null;

        /// <summary>
        /// Gets and sets the property PrincipalType. Whether `principalId` is a user or a group.
        /// Required unless `assignmentType` is `CREATE_POOL`.
        /// </summary>
        public PrincipalType PrincipalType { get; set; }

        /// <summary>
        /// Checks to see if the PrincipalType property is set.
        /// </summary>
        internal bool IsSetPrincipalType() => this.PrincipalType != null;

        /// <summary>
        /// Gets and sets the property SubscriptionType. The Kiro subscription tier to assign,
        /// or `CREDIT_POOL` to add the user or group to the credit pool.
        /// </summary>
        public SubscriptionType SubscriptionType { get; set; }

        /// <summary>
        /// Checks to see if the SubscriptionType property is set.
        /// </summary>
        internal bool IsSetSubscriptionType() => this.SubscriptionType != null;
    }
}
