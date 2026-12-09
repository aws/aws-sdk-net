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

namespace Amazon.SecurityIR.Model
{
    /// <summary>
    /// Container for the parameters to the GetFindingMetrics operation. Returns finding-lifecycle
    /// metrics for a membership over a specified date range. This read-only operation provides
    /// aggregate counts that describe how security findings progressed through the finding
    /// lifecycle, from ingestion through triage, investigation, and escalation, including
    /// false-positive, true-positive, and in-progress counts. The metrics are scoped to a
    /// single membership and to a day-aligned UTC date range.
    /// </summary>
    public partial class GetFindingMetricsRequest : AmazonSecurityIRRequest
    {
        /// <summary>
        /// Gets and sets the property EndDate. 
        /// <para>
        /// The end of the date range to retrieve metrics for. This value is the end of a day-aligned
        /// UTC window and is inclusive.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Checks to see if the EndDate property is set.
        /// </summary>
        internal bool IsSetEndDate() => this.EndDate.HasValue;

        /// <summary>
        /// Gets and sets the property MembershipId. 
        /// <para>
        /// The unique identifier of the membership to retrieve finding-lifecycle metrics for.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true, Min = 12, Max = 34)]
        public string MembershipId { get; set; }

        /// <summary>
        /// Checks to see if the MembershipId property is set.
        /// </summary>
        internal bool IsSetMembershipId() => this.MembershipId != null;

        /// <summary>
        /// Gets and sets the property StartDate. 
        /// <para>
        /// The start of the date range to retrieve metrics for. This value is the beginning of
        /// a day-aligned UTC window and is inclusive.
        /// </para>
        /// </summary>
        [AWSProperty(Required = true)]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Checks to see if the StartDate property is set.
        /// </summary>
        internal bool IsSetStartDate() => this.StartDate.HasValue;
    }
}
