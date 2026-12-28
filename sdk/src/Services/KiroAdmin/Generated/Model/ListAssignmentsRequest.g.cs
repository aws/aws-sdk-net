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
    /// Container for the parameters to the ListAssignments operation. Lists the users and
    /// groups subscribed to a Kiro tier, or the users and groups in your account's credit
    /// pool. Set `assignmentCategory` to `SUBSCRIPTION` to list subscribed users and groups
    /// across all Kiro tiers. Set it to `CREDIT_POOL` to list the users and groups in the
    /// credit pool. The results are the assignments you created with CreateAssignment. A
    /// group is listed once, not expanded into its members.
    /// </summary>
    public partial class ListAssignmentsRequest : AmazonKiroAdminRequest
    {
        /// <summary>
        /// Gets and sets the property AssignmentCategory. Which assignments to list: subscriptions
        /// to a Kiro tier, or credit pool assignments.
        /// </summary>
        [AWSProperty(Required = true)]
        public AssignmentCategory AssignmentCategory { get; set; }

        /// <summary>
        /// Checks to see if the AssignmentCategory property is set.
        /// </summary>
        internal bool IsSetAssignmentCategory() => this.AssignmentCategory != null;

        /// <summary>
        /// Gets and sets the property MaxResults. The maximum number of results to return in
        /// one response. The response can contain fewer results even when more are available;
        /// use `nextToken` to get them.
        /// </summary>
        [AWSProperty(Min = 1, Max = 100)]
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
    }
}
